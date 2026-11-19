"""Mesures de l'étape 4 (bibliothèque standard seulement).

1. Sensibilité (progression de la fitness) : pour chaque essai AG (une graine),
   fitness moyenne, fitness max et taux d'arrivée à la génération 1, au milieu et
   à la fin (moyenne sur 10 générations autour de ces points, car une vague est
   bruitée), comparés au témoin au hasard.
2. Robustesse : pour chaque CSV « champion-* » (un génome fixe rejoué),
   taux d'arrivée et fitness moyenne par scénario.
3. Matrice situation / résultat : arrivés et tués par scénario.

Usage : python3 analyse/tests_etape4.py resultats/etape4 images/etape4-mesures.svg
"""
import csv
import glob
import os
import re
import sys


def lire(fichier):
    with open(fichier, newline="", encoding="utf-8") as f:
        return [{k: float(v) for k, v in l.items()} for l in csv.DictReader(f)]


def moyenne(lignes, cle):
    return sum(l[cle] for l in lignes) / len(lignes) if lignes else float("nan")


def fenetre(lignes, centre, demi=5):
    """Générations [centre - demi, centre + demi[ (bornées)."""
    debut = max(0, centre - demi)
    return lignes[debut: debut + 2 * demi]


def nom_essai(fichier):
    m = re.match(r"generations_(.+)_graine(\d+)_", os.path.basename(fichier))
    return m.group(1), int(m.group(2))


def sensibilite(dossier):
    print("== Sensibilité : progression de la fitness (moyenne sur 10 générations) ==")
    print(f"{'essai':28} | {'gén.':>5} | {'fit. moy.':>9} | {'fit. max':>8} | {'arrivée':>7}")
    for f in sorted(glob.glob(os.path.join(dossier, "generations_*.csv"))):
        nom, graine = nom_essai(f)
        if nom.startswith("champion"):
            continue
        g = lire(f)
        n = len(g)
        for etiquette, lignes in (("1", g[:1]), ("1-10", g[:10]), (str(n // 2), fenetre(g, n // 2)),
                                  (f"{n - 9}-{n}", g[-10:])):
            print(f"{nom + ' graine ' + str(graine):28} | {etiquette:>5} | "
                  f"{moyenne(lignes, 'fitness_moyenne'):9.3f} | {moyenne(lignes, 'fitness_max'):8.3f} | "
                  f"{moyenne(lignes, 'taux_arrivee'):7.0%}")
        print("-" * 70)


SCENARIOS = ["forte", "forte-degats1.25", "mixte", "centre", "canons", "arbaletes", "givre"]
TOURS = ["degats_arbalete", "degats_canon", "degats_givre"]


def robustesse(dossier):
    """dossier/robustesse/<groupe>/attaquants_*-<scénario>_graine*.csv"""
    groupes = sorted(os.listdir(os.path.join(dossier, "robustesse")))
    res = {}
    for gr in groupes:
        for f in glob.glob(os.path.join(dossier, "robustesse", gr, "attaquants_*.csv")):
            scen = re.match(r"attaquants_[a-z]+-(.+)_graine", os.path.basename(f)).group(1)
            res[(gr, scen)] = lire(f)

    print("\n== Robustesse : taux d'arrivée (fitness moyenne) sur 10 vagues, graine 2026 ==")
    print(f"{'scénario':18} | " + " | ".join(f"{g:>20}" for g in groupes))
    for scen in SCENARIOS:
        cases = []
        for gr in groupes:
            a = res.get((gr, scen))
            cases.append(f"{sum(l['atteint_base'] for l in a) / len(a):5.0%} ({moyenne(a, 'fitness'):.2f})" if a else "-")
        print(f"{scen:18} | " + " | ".join(f"{c:>20}" for c in cases))

    for gr in groupes:
        print(f"\n== Matrice situation / résultat : {gr} ==")
        print(f"{'scénario':18} | {'arrivés':>7} | {'tués':>5} | {'progr. des tués':>15} | dégâts reçus moy. (arb/can/giv)")
        for scen in SCENARIOS:
            a = res.get((gr, scen))
            if not a:
                continue
            tues = [l for l in a if l["atteint_base"] == 0]
            deg = "/".join(f"{moyenne(a, t):.0f}" for t in TOURS)
            print(f"{scen:18} | {len(a) - len(tues):7} | {len(tues):5} | {moyenne(tues, 'progression'):15.2f} | {deg}")


def lisser(v, n=10):
    return [sum(v[max(0, i - n + 1): i + 1]) / len(v[max(0, i - n + 1): i + 1]) for i in range(len(v))]


def graphique(dossier, chemin):
    """Deux panneaux : fitness moyenne sur « forte » ; taux d'arrivée par scénario."""
    s = ['<svg xmlns="http://www.w3.org/2000/svg" width="900" height="640" font-family="sans-serif" '
         'font-size="12">', '<rect width="100%" height="100%" fill="white"/>']
    x0, y0, L, H, vmax = 60, 40, 600, 220, 1.2
    s.append(f'<text x="{x0}" y="28" font-size="15" font-weight="bold">Défense « forte » : fitness '
             f'moyenne de la population (moyenne glissante sur 10 générations)</text>')
    for v in (0, 0.2, 0.4, 0.6, 0.8, 1.0, 1.2):
        y = y0 + H - H * v / vmax
        s.append(f'<line x1="{x0}" y1="{y:.1f}" x2="{x0 + L}" y2="{y:.1f}" stroke="#e5e5e5"/>')
        s.append(f'<text x="{x0 - 6}" y="{y + 4:.1f}" text-anchor="end">{v:g}</text>')
    for g in (1, 50, 100, 150, 200):
        s.append(f'<text x="{x0 + L * (g - 1) / 199:.1f}" y="{y0 + H + 16}" text-anchor="middle">{g}</text>')
    s.append(f'<text x="{x0 + L / 2}" y="{y0 + H + 32}" text-anchor="middle">génération</text>')
    s.append(f'<rect x="{x0}" y="{y0}" width="{L}" height="{H}" fill="none" stroke="#999"/>')
    series = [("ag-forte", 7, "#1b5e20", ""), ("ag-forte", 11, "#43a047", ""), ("ag-forte", 23, "#81c784", ""),
              ("ag-forte-p40", 7, "#6a1b9a", ""), ("aleatoire-forte", 7, "#c62828", "6 4"),
              ("aleatoire-forte", 11, "#e57373", "6 4"), ("aleatoire-forte", 23, "#ef9a9a", "6 4")]
    for i, (nom, graine, couleur, tirets) in enumerate(series):
        f = glob.glob(os.path.join(dossier, f"generations_{nom}_graine{graine}_*.csv"))
        if not f:
            continue
        v = lisser([l["fitness_moyenne"] for l in lire(f[0])])
        pts = " ".join(f"{x0 + L * j / (len(v) - 1):.1f},{y0 + H - H * min(x, vmax) / vmax:.1f}"
                       for j, x in enumerate(v))
        d = f' stroke-dasharray="{tirets}"' if tirets else ""
        s.append(f'<polyline points="{pts}" fill="none" stroke="{couleur}" stroke-width="2"{d}/>')
        etiquette = {"ag-forte": "AG", "ag-forte-p40": "AG P = 40", "aleatoire-forte": "hasard"}[nom]
        yy = y0 + 10 + i * 17
        s.append(f'<line x1="{x0 + L + 15}" y1="{yy}" x2="{x0 + L + 40}" y2="{yy}" stroke="{couleur}" '
                 f'stroke-width="2"{d}/>')
        s.append(f'<text x="{x0 + L + 46}" y="{yy + 4}">{etiquette}, graine {graine}</text>')

    # Panneau 2 : robustesse
    groupes = [("champion-ag", "champion AG (0.68/0.17/0.15/0.01, Nord)", "#2e7d32"),
               ("tout-en-vie", "« tout en vie » de l'étape 3 (1/0/0/0, Sud)", "#f9a825"),
               ("hasard", "population au hasard", "#c62828")]
    y1, H2 = 370, 200
    s.append(f'<text x="{x0}" y="{y1 - 22}" font-size="15" font-weight="bold">Robustesse : taux '
             f'd\'arrivée sur 10 vagues (200 attaquants), nouvelle graine 2026</text>')
    for v in (0, 25, 50, 75, 100):
        y = y1 + H2 - H2 * v / 100
        s.append(f'<line x1="{x0}" y1="{y:.1f}" x2="{x0 + 760}" y2="{y:.1f}" stroke="#e5e5e5"/>')
        s.append(f'<text x="{x0 - 6}" y="{y + 4:.1f}" text-anchor="end">{v} %</text>')
    largeur = 760 / len(SCENARIOS)
    for i, scen in enumerate(SCENARIOS):
        for k, (gr, _, couleur) in enumerate(groupes):
            f = glob.glob(os.path.join(dossier, "robustesse", gr, f"attaquants_*-{scen}_graine*.csv"))
            if not f:
                continue
            a = lire(f[0])
            taux = sum(l["atteint_base"] for l in a) / len(a)
            x = x0 + i * largeur + 14 + k * 26
            s.append(f'<rect x="{x:.1f}" y="{y1 + H2 - H2 * taux:.1f}" width="24" height="{H2 * taux:.1f}" '
                     f'fill="{couleur}"/>')
            s.append(f'<text x="{x + 12:.1f}" y="{y1 + H2 - H2 * taux - 3:.1f}" font-size="9" '
                     f'text-anchor="middle">{taux:.0%}</text>')
        nom = scen.replace("forte-degats1.25", "forte, tours ×1,25")
        s.append(f'<text x="{x0 + i * largeur + largeur / 2:.1f}" y="{y1 + H2 + 16}" '
                 f'text-anchor="middle">{nom}</text>')
    for k, (_, etiquette, couleur) in enumerate(groupes):
        s.append(f'<rect x="{x0 + k * 270}" y="{y1 + H2 + 34}" width="12" height="12" fill="{couleur}"/>')
        s.append(f'<text x="{x0 + k * 270 + 17}" y="{y1 + H2 + 44}">{etiquette}</text>')
    s.append("</svg>")
    with open(chemin, "w", encoding="utf-8") as f:
        f.write("\n".join(s))


def main():
    dossier = sys.argv[1] if len(sys.argv) > 1 else "resultats/etape4"
    sensibilite(dossier)
    robustesse(dossier)
    if len(sys.argv) > 2:
        graphique(dossier, sys.argv[2])


if __name__ == "__main__":
    main()
