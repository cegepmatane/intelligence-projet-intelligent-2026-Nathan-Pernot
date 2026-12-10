# Siège Évolutif : un tower defense où les attaquants évoluent (Projet Intelligent)

Projet de fin de session du cours Intelligence artificielle (420-565-MT), Cégep de Matane.
Énoncé : https://intelligence.projet.autos/projet-intelligent/

Tower defense 2D fait de zéro dans Unity en C#. Chaque vague d'attaquants est une génération d'un algorithme génétique : les attaquants qui vont le plus loin dans les défenses du joueur se reproduisent, et la vague suivante s'adapte à sa stratégie.

![Boucle prévue](images/siege-evolutif-boucle.png)

## 💡 Étape 1 : Inspiration (10 %)

- [x] **10 projets inspirants** (1 point) : [10-projets-inspirants.md](10-projets-inspirants.md)
- [x] **Fiche 0 - 3 fiches Projet Inspirant** (3 points) : [fiche-0-projets-inspirants.md](document/fiche-0-projets-inspirants.md) · [PDF](document/fiche-0-projets-inspirants.pdf) · import pour la page web : [fiche-0-projets-inspirants.json](fiches/fiche-0-projets-inspirants.json)
  - Courtes : Evo-Strike, Smooth Jazz Tower Defence · Longue : A NEAT Approach to Wave Generation
- [x] **Fiche 1 - Formulation de projet** (6 points) : [fiche-1-formulation-mon-projet.md](document/fiche-1-formulation-mon-projet.md) · [PDF](document/fiche-1-formulation-mon-projet.pdf) · import pour la page web : [fiche-1-formulation-mon-projet.json](fiches/fiche-1-formulation-mon-projet.json)

## 📦 Étape 2 : Données (10 %)

- [x] **Fiche 2 - Sources des données & Univers de simulation** : [fiche-2-sources-donnees.md](document/fiche-2-sources-donnees.md) · import pour la page web : [fiche-2-sources-donnees.json](fiches/fiche-2-sources-donnees.json)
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
  Défenses : `arbaletes`, `canons`, `givre`, `mixte`, `centre`, `forte`. Les CSV sont écrits dans `Resultats/` à côté du projet ou de l'exécutable.

## 🎓 Étape 3 : Apprentissage (10 %)

- [x] **Fiche 3 - Apprentissage** : [fiche-3-apprentissage.md](document/fiche-3-apprentissage.md) · import pour la page web : [fiche-3-apprentissage.json](fiches/fiche-3-apprentissage.json)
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

- [x] **Fiche 4 - Test** : [fiche-4-test.md](document/fiche-4-test.md) · import pour la page web : [fiche-4-test.json](fiches/fiche-4-test.json)
- [x] **Sensibilité** : défense « forte » (passages obligés), 3 graines × 200 générations. Fitness moyenne de 0,31 à 0,84 (hasard : 0,38), taux d'arrivée de 0 % à 14 %
- [x] **Robustesse** du génome champion (`-champion`) : nouvelle graine, tours × 1,25 (`-degatsTours`), 6 défenses ; matrice situation / résultat
- [x] **Pièges** : convergence vers « tout en vie », plateau dû à la fitness bruitée (essais `-population 40`, `-mutation 0.3`), surapprentissage à la défense d'entraînement, sécurité du nombre
- [ ] Démo en classe : graine 15, retenue parmi 40 graines. 8 vagues contre les arbalètes, puis la défense « centre » (`-changerDefense`). Arrivée à la base : 95 %, puis 10 % au changement, puis 90 % à la vague 13 par le Sud.
  ```bash
  SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -entrainement -graine 15 -defense arbaletes -changerDefense 8 centre -generations 20 -vitesse 4
  ```

![Fitness sur « forte » et robustesse du champion](images/etape4-mesures.png)

```bash
python3 analyse/tests_etape4.py resultats/etape4 images/etape4-mesures.svg   # tableaux de la fiche 4
```
