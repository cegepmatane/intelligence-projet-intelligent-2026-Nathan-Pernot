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
- [ ] Validation de la prof

## 📦 Étape 2 : Données (10 %)

- [x] **Fiche 2 - Sources des données & Univers de simulation** : [fiche-2-sources-donnees.md](fiches/fiche-2-sources-donnees.md) · Google Doc : 🔴 LIEN
- [x] **Univers sans IA** versionné dans [SiegeEvolutif/](SiegeEvolutif/) (Unity 6000.3.27f1) : carte 24 × 14, 3 routes, 3 tours, attaquants qui lisent un génome, mesures et fitness en CSV, graine reproductible
- [x] **Mesure de la pression de sélection** avec des populations au hasard : [analyse/pression_selection.py](analyse/pression_selection.py), données dans [resultats/](resultats/)
- [ ] Validation de la prof

![L'univers à l'étape 2](images/univers-etape2.png)

### Lancer l'univers

- **Éditeur** : ouvrir `SiegeEvolutif/` dans Unity Hub (6000.3.27f1), scène `Assets/Scenes/Jeu.unity`, Play. Sur l'objet `Jeu` : mode (Jeu / Entraînement), graine, défense, vitesse.
- **Commandes en jeu** : 1 / 2 / 3 choisir la tour · clic gauche construire · clic droit vendre · Espace lancer la vague · A vagues automatiques · V vitesse · P défense préparée.
- **Compiler** (Linux) : menu *Siege Evolutif > Compiler Linux*, ou
  `Unity -batchmode -nographics -projectPath SiegeEvolutif -executeMethod ConstruireProjet.CompilerLinux`
- **Entraînement accéléré sans affichage** :
  ```bash
  SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -batchmode -nographics -entrainement \
      -graine 7 -generations 30 -defense arbaletes -vitesse 50
  python3 analyse/pression_selection.py SiegeEvolutif/Build/Linux/Resultats
  ```
  Défenses : `arbaletes`, `canons`, `givre`, `mixte`, `centre`. Les CSV sont écrits dans `Resultats/` à côté du projet ou de l'exécutable.

## 🎓 Étape 3 : Apprentissage (10 %)

- [ ] Fiche Apprentissage
- [ ] Algorithme génétique en C# : population, fitness, tournoi, croisement, mutation, export CSV

## 🧪 Étape 4 : Test et démo (10 %)

- [ ] Fiche Test : fitness par génération, convergence, pièges
- [ ] Démo en classe
