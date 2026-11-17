"""Mesure la pression de sélection de l'univers à partir des CSV du jeu.

Avec des populations tirées au hasard (étape 2, sans évolution), on compare
les gènes des attaquants qui atteignent la base à ceux qui sont tués, et les
gènes des 20 % meilleurs (fitness) : si un gène y est plus haut que 0,25
(sa moyenne au hasard), l'univers le favorise et l'évolution devrait le pousser.

Utilisation : python3 analyse/pression_selection.py resultats/etape2-armure-fixe
Seulement la bibliothèque standard de Python.
"""
import csv
import glob
import os
import statistics as st
import sys

GENES = ("g_vie", "g_vitesse", "g_armure", "g_resistance")


def moyennes(lignes):
    if not lignes:
        return "   -    -    -    -"
    return " ".join(f"{st.mean(float(r[g]) for r in lignes):.2f}" for g in GENES)


def main(dossier):
    print(f"{'défense':10} {'n':>4} arrivée | gènes des arrivés  | gènes des tués     | "
          f"gènes du top 20 %  | routes du top N/C/S")
    print(f"{'':10} {'':>4} {'':7} | vie  vit  arm  rés | vie  vit  arm  rés | vie  vit  arm  rés |")
    for f in sorted(glob.glob(os.path.join(dossier, "attaquants_*.csv"))):
        lignes = list(csv.DictReader(open(f, encoding="utf-8")))
        arrives = [r for r in lignes if r["atteint_base"] == "1"]
        tues = [r for r in lignes if r["atteint_base"] == "0"]
        top = sorted(lignes, key=lambda r: -float(r["fitness"]))[: len(lignes) // 5]
        routes = " ".join(f"{sum(r['route'] == str(k) for r in top) / len(top):.2f}" for k in range(3))
        nom = os.path.basename(f).split("_")[1].replace("entrainement-", "").replace("aleatoire-", "")
        print(f"{nom:10} {len(lignes):4} {len(arrives) / len(lignes):7.0%} | {moyennes(arrives)} | "
              f"{moyennes(tues)} | {moyennes(top)} | {routes}")


if __name__ == "__main__":
    main(sys.argv[1] if len(sys.argv) > 1 else "SiegeEvolutif/Resultats")
