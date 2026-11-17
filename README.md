# Siège Évolutif : un tower defense où les attaquants évoluent (Projet Intelligent)

Projet de fin de session du cours Intelligence artificielle (420-565-MT), Cégep de Matane.
Énoncé : https://intelligence.projet.autos/projet-intelligent/

Tower defense 2D fait de zéro dans Unity en C#. Chaque vague d'attaquants est une génération d'un algorithme génétique : les attaquants qui vont le plus loin dans les défenses du joueur se reproduisent, et la vague suivante s'adapte à sa stratégie.

![Boucle prévue](images/siege-evolutif-boucle.png)

## 💡 Étape 1 : Inspiration (10 %)

- [x] **10 projets inspirants** (1 point) : [10-projets-inspirants.md](10-projets-inspirants.md)
- [x] **3 fiches Projet Inspirant** (3 points)
  - Fiche longue : [Evo-Strike](fiches/1-projet-inspirant-evo-strike-LONGUE.md) · Google Doc : 🔴 LIEN
  - Fiche courte : [Smooth Jazz Tower Defence](fiches/2-projet-inspirant-smooth-jazz-td-courte.md) · Google Doc : 🔴 LIEN
  - Fiche courte : [A NEAT Approach to Wave Generation](fiches/3-projet-inspirant-neat-wave-generation-courte.md) · Google Doc : 🔴 LIEN
- [x] **Fiche Formulation de projet** (6 points) : [formulation-du-projet.md](fiches/formulation-du-projet.md) · Google Doc : 🔴 LIEN

## 📦 Étape 2 : Données (10 %)

- [x] **Fiche 2 - Sources des données & Univers de simulation** : [fiche-2-sources-donnees.md](fiches/fiche-2-sources-donnees.md) · Google Doc : 🔴 LIEN
- [x] **Univers sans IA** versionné dans [SiegeEvolutif/](SiegeEvolutif/) (Unity 6000.3.27f1) : carte 24 × 14, 3 routes, 3 tours, attaquants qui lisent un génome, mesures et fitness en CSV, graine reproductible
- [x] **Mesure de la pression de sélection** avec des populations au hasard : [analyse/pression_selection.py](analyse/pression_selection.py), données dans [resultats/](resultats/)

![L'univers à l'étape 2](images/univers-etape2.png)

### Lancer l'univers

- **Éditeur** : ouvrir `SiegeEvolutif/` dans Unity Hub (6000.3.27f1), scène `Assets/Scenes/Jeu.unity`, Play. Sur l'objet `Jeu` : mode (Jeu / Entraînement), graine, défense, vitesse.
- **Commandes en jeu** : 1 / 2 / 3 choisir la tour · clic gauche construire · clic droit vendre · Espace lancer la vague · A vagues automatiques · V vitesse · P défense préparée.
- **Compiler** (Linux) : menu *Siege Evolutif > Compiler Linux*, ou
  `Unity -batchmode -nographics -projectPath SiegeEvolutif -executeMethod ConstruireProjet.CompilerLinux`
- **Entraînement accéléré sans affichage** :
  ```bash
  SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -batchmode -nographics -entrainement -aleatoire \
      -graine 7 -generations 30 -defense arbaletes -vitesse 50
  python3 analyse/pression_selection.py SiegeEvolutif/Build/Linux/Resultats
  ```
  Défenses : `arbaletes`, `canons`, `givre`, `mixte`, `centre`. Les CSV sont écrits dans `Resultats/` à côté du projet ou de l'exécutable.

## 🎓 Étape 3 : Apprentissage (10 %)

- [x] **Fiche 3 - Apprentissage** : [fiche-3-apprentissage.md](fiches/fiche-3-apprentissage.md) · import pour la page web : [fiche-3-apprentissage.json](fiches/fiche-3-apprentissage.json)
- [x] **Algorithme génétique en C#**, codé à la main : [Evolution.cs](SiegeEvolutif/Assets/Scripts/Evolution.cs) (élitisme 2, tournoi k = 3, croisement uniforme 0,8, mutation gaussienne Box-Muller 0,15 / σ 0,1, route 5 %), branché sur les vagues
- [x] **Entraînements accélérés** : 200 générations × 5 défenses, comparées à un témoin au hasard (`-aleatoire`). Données dans [resultats/etape3-ag/](resultats/etape3-ag/), courbes avec [analyse/courbes_apprentissage.py](analyse/courbes_apprentissage.py)

![Courbes d'apprentissage contre la défense « centre »](images/etape3/courbes-centre.png)

```bash
SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -batchmode -nographics -entrainement \
    -graine 7 -generations 200 -defense centre -vitesse 50      # AG
#   ajouter -aleatoire pour le témoin sans IA
python3 analyse/courbes_apprentissage.py SiegeEvolutif/Build/Linux/Resultats images/etape3
```

## 🧪 Étape 4 : Test et démo (10 %)

- [ ] Fiche Test : fitness par génération, convergence, pièges
- [ ] Démo en classe
