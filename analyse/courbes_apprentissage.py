"""Courbes d'apprentissage de l'étape 3 (bibliothèque standard seulement).

Pour chaque défense, compare l'algorithme génétique (generations_ag-*.csv) au
témoin sans IA (generations_aleatoire-*.csv) :
  - affiche un tableau : début (générations 1-10) contre fin (20 dernières) ;
  - écrit un graphique SVG par défense : fitness moyenne AG / aléatoire,
    fitness max AG, et les gènes moyens de l'AG.

Usage : python3 analyse/courbes_apprentissage.py resultats/etape3-ag images/etape3
"""
import csv
import glob
import os
import sys

DEFENSES = ["arbaletes", "canons", "givre", "mixte", "centre"]
GENES = [("moy_g_vie", "vie", "#e03333"), ("moy_g_vitesse", "vitesse", "#3cb043"),
         ("moy_g_armure", "armure", "#888888"), ("moy_g_resistance", "résistance", "#4070ff")]
ROUTES = ["Nord", "Centre", "Sud"]


def lire(dossier, prefixe, defense):
    fichiers = sorted(glob.glob(os.path.join(dossier, f"generations_{prefixe}-{defense}_*.csv")))
    if not fichiers:
        return None
    with open(fichiers[-1], newline="", encoding="utf-8") as f:
        return [{k: float(v) for k, v in ligne.items()} for ligne in csv.DictReader(f)]


def moyenne(lignes, cle):
    return sum(l[cle] for l in lignes) / len(lignes) if lignes else float("nan")


def lisser(valeurs, fenetre=5):
    sortie = []
    for i in range(len(valeurs)):
        bloc = valeurs[max(0, i - fenetre + 1): i + 1]
        sortie.append(sum(bloc) / len(bloc))
    return sortie


def polyligne(valeurs, x0, y0, largeur, hauteur, vmax, couleur, epaisseur=2, pointilles=False):
    n = len(valeurs)
    pts = " ".join(f"{x0 + largeur * i / max(1, n - 1):.1f},{y0 + hauteur - hauteur * v / vmax:.1f}"
                   for i, v in enumerate(valeurs))
    tirets = ' stroke-dasharray="6 4"' if pointilles else ""
    return (f'<polyline points="{pts}" fill="none" stroke="{couleur}" '
            f'stroke-width="{epaisseur}"{tirets}/>')


def cadre(x0, y0, largeur, hauteur, vmax, graduations, titre, n):
    s = [f'<text x="{x0}" y="{y0 - 10}" font-size="14" font-weight="bold">{titre}</text>']
    for v in graduations:
        y = y0 + hauteur - hauteur * v / vmax
        s.append(f'<line x1="{x0}" y1="{y:.1f}" x2="{x0 + largeur}" y2="{y:.1f}" stroke="#ddd"/>')
        s.append(f'<text x="{x0 - 6}" y="{y + 4:.1f}" font-size="11" text-anchor="end">{v:g}</text>')
    for g in range(0, n + 1, 50):
        x = x0 + largeur * max(0, g - 1) / max(1, n - 1)
        s.append(f'<text x="{x:.1f}" y="{y0 + hauteur + 16}" font-size="11" '
                 f'text-anchor="middle">{max(1, g)}</text>')
    s.append(f'<rect x="{x0}" y="{y0}" width="{largeur}" height="{hauteur}" fill="none" stroke="#999"/>')
    return s


def legende(x, y, elements):
    s = []
    for i, (nom, couleur, pointilles) in enumerate(elements):
        yy = y + i * 16
        tirets = ' stroke-dasharray="6 4"' if pointilles else ""
        s.append(f'<line x1="{x}" y1="{yy}" x2="{x + 24}" y2="{yy}" stroke="{couleur}" '
                 f'stroke-width="2"{tirets}/>')
        s.append(f'<text x="{x + 30}" y="{yy + 4}" font-size="11">{nom}</text>')
    return s


def svg(defense, ag, alea, chemin):
    n = len(ag)
    L, H = 560, 200
    s = ['<svg xmlns="http://www.w3.org/2000/svg" width="800" height="560" '
         'font-family="sans-serif">', '<rect width="100%" height="100%" fill="white"/>']
    s += cadre(60, 40, L, H, 2.5, [0, 0.5, 1, 1.5, 2, 2.5],
               f"Défense « {defense} » : fitness (moyenne glissante sur 5 générations)", n)
    s.append(polyligne(lisser([l["fitness_max"] for l in ag]), 60, 40, L, H, 2.5, "#9ccc65", 2))
    s.append(polyligne(lisser([l["fitness_moyenne"] for l in ag]), 60, 40, L, H, 2.5, "#2e7d32", 2.5))
    if alea:
        s.append(polyligne(lisser([l["fitness_moyenne"] for l in alea]), 60, 40, L, H, 2.5,
                           "#c62828", 2, pointilles=True))
    s += legende(635, 60, [("AG : fitness max", "#9ccc65", False),
                           ("AG : fitness moyenne", "#2e7d32", False),
                           ("Hasard : fitness moyenne", "#c62828", True)])

    s += cadre(60, 310, L, H, 1, [0, 0.25, 0.5, 0.75, 1], "AG : gènes moyens de la population", n)
    for cle, nom, couleur in GENES:
        s.append(polyligne(lisser([l[cle] for l in ag]), 60, 310, L, H, 1, couleur))
    s += legende(635, 330, [(nom, couleur, False) for _, nom, couleur in GENES])
    s.append(f'<text x="340" y="550" font-size="12" text-anchor="middle">génération</text>')
    s.append("</svg>")
    with open(chemin, "w", encoding="utf-8") as f:
        f.write("\n".join(s))


def main():
    dossier = sys.argv[1] if len(sys.argv) > 1 else "resultats/etape3-ag"
    sortie = sys.argv[2] if len(sys.argv) > 2 else None
    if sortie:
        os.makedirs(sortie, exist_ok=True)

    print(f"{'défense':10} | {'fit. moy. AG':>17} | {'fit. moy. hasard':>16} | {'arrivée AG':>15} | "
          f"{'arr. hasard':>11} | gènes moyens AG fin (vie/vit/arm/rés) | routes AG fin (N/C/S)")
    for d in DEFENSES:
        ag, alea = lire(dossier, "ag", d), lire(dossier, "aleatoire", d)
        if not ag:
            continue
        debut, fin = ag[:10], ag[-20:]
        fin_alea = alea[-20:] if alea else []
        genes = "/".join(f"{moyenne(fin, c):.2f}" for c, _, _ in GENES)
        routes = "/".join(f"{moyenne(fin, f'part_route{i}'):.2f}" for i in range(3))
        print(f"{d:10} | {moyenne(debut, 'fitness_moyenne'):.2f} -> {moyenne(fin, 'fitness_moyenne'):.2f}"
              f"{'':6} | {moyenne(fin_alea, 'fitness_moyenne'):16.2f} | "
              f"{moyenne(debut, 'taux_arrivee'):4.0%} -> {moyenne(fin, 'taux_arrivee'):4.0%}"
              f"{'':3} | {moyenne(fin_alea, 'taux_arrivee'):11.0%} | {genes:37} | {routes}")
        if sortie:
            svg(d, ag, alea, os.path.join(sortie, f"courbes-{d}.svg"))


if __name__ == "__main__":
    main()
