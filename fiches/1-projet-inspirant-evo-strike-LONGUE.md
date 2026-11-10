# FICHE - Projet INSPIRANT (fiche longue)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | Evo-Strike |
| **URL du projet** | https://thomasfisherse.github.io/2021-01-20-EvoGame |
| **URL 2 du projet** | Code source : https://github.com/ThomasFisherSE/Evo-Strike |
| **URL 3 du projet** | Version jouable (Windows) : https://github.com/ThomasFisherSE/Evo-Strike/releases/tag/v1.0.0 |
| **Auteur** | Thomas Fisher, projet de fin d'études en informatique, Swansea University (page publiée le 20 janvier 2021) |
| **Sources de données** | Aucune banque de données : l'univers est le jeu lui-même. Les « données » sont produites pendant la partie (temps de vie, précision des tirs, survie de chaque ennemi) et écrites dans `statistics.txt` à chaque génération. |

**Illustrer le projet** : *(coller ici la capture « Most Powerful Enemy » de la page du projet : le panneau qui affiche, après chaque vague, les statistiques de l'ennemi le plus fort ; et une capture de jeu)*

### Résumer le projet

Evo-Strike est un jeu de tir spatial à défilement vertical fait dans Unity en C#. Le joueur pilote un vaisseau, détruit des astéroïdes, ramasse des bonus et affronte des vagues de vaisseaux ennemis. Le code ne rend jamais les ennemis plus forts directement : chaque vague est une **génération** d'un algorithme génétique. Chaque ennemi porte un génome (vitesse, esquive, cadence de tir), et à la fin de la vague, on calcule sa fitness à partir de ce qu'il a réussi contre le joueur (temps de vie, précision).

La vague suivante est produite en croisant les meilleurs ennemis de la vague précédente, puis en mutant un peu leurs gènes. Résultat annoncé par l'auteur : les ennemis s'améliorent seuls au fil des vagues, et le jeu devient plus difficile **en s'adaptant à la façon de jouer** de la personne. Après chaque vague, un panneau montre l'« ennemi le plus puissant » avec ses gènes et ses résultats.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Moyen : jeu Unity complet (menus, options, sons, pool d'objets) mais algorithme génétique simple, sans librairie d'IA |
| **Temps de la réalisation** | Une session universitaire (projet de fin d'études), dont quelques semaines pour la partie génétique |
| **Temps d'entraînement** | Aucun entraînement à l'avance : l'évolution se fait **pendant la partie**, une génération par vague (environ une minute de jeu par génération) |

---

## DONNÉES

### Source des données

C'est un projet d'algorithme génétique, donc pas de banque de données. Ce qui guide l'évolution :

- **Fonction aléatoire** : `UnityEngine.Random` (`Random.Range` et `Random.value`). C'est un générateur **pseudo-aléatoire** (algorithme Xorshift128 dans Unity), initialisé par Unity au lancement : deux parties ne donnent pas la même évolution, et on ne peut pas rejouer une partie à l'identique sans fixer la graine (`Random.InitState`), ce que le projet ne fait pas.
- **Population de départ** : chaque gène est tiré au hasard entre deux bornes (voir Préparation).
- **Éléments de l'environnement qui guident l'évolution** : le joueur (ses tirs et ses déplacements), les astéroïdes, la largeur de l'écran. Le joueur est la vraie « pression de sélection » : un ennemi qui esquive bien survit plus longtemps contre ce joueur-là.
- **Mesures recueillies par ennemi** : temps de vie (secondes), a survécu à la vague ou non, précision des tirs (tirs touchés / tirs), nombre de tirs touchés. Écrites dans `statistics.txt` (« Generation n », « Highest Fitness »).

### Est-ce qu'il y a du Data augmentation ?

Non, ça ne s'applique pas : il n'y a pas d'images ni d'exemples à multiplier. Le rôle équivalent est joué par la **mutation**, qui crée de nouvelles variantes à chaque génération.

### Préparation

**FORMAT informatique** : chaque ennemi est un `GameObject` Unity (préfabriqué `enemyShipPrefab`) avec 3 composants qui lisent les gènes : `Mover` (vitesse), `DodgeAI` (esquive) et `WeaponController` (tir). Le génome est stocké dans une classe C# `Individual` (champs `float`), et la population dans des `List<Individual>` (`livingPopulation`, `prevPopulation`).

**FORMAT mathématique (encodage du génome)** : un vecteur de **8 nombres réels**, chacun gardé entre des bornes :

| Gène | Rôle | Bornes |
|---|---|---|
| `speed` | vitesse verticale (négative = descend vers le joueur) | −6 à −2 |
| `dodge` | amplitude maximale d'une esquive | 0 à 10 |
| `minDodgeTime`, `maxDodgeTime` | durée d'une esquive | 0,1 à 2 s |
| `minDodgeWait`, `maxDodgeWait` | attente entre deux esquives | 0,1 à 3 s |
| `minFireRate`, `maxFireRate` | délai entre deux tirs | 1,5 à 4 s |

Les gènes vont par paires (min, max) : le jeu tire ensuite au hasard une valeur dans cet intervalle à chaque esquive ou à chaque tir. L'ennemi n'est donc pas une machine fixe : le génome décrit une **plage de comportements**.

**FORMAT d'intelligence** : pas d'annotations. La « réponse » utilisée par l'algorithme est la fitness, un nombre réel calculé à la fin de la vague. Il n'y a pas de fichier d'annotations ; le fichier de sortie le plus proche est `statistics.txt`, régénéré à chaque partie.

---

## ALGORITHME

### Langages, librairies et run-time utilisés

- **Langage** : C#, autant pour le jeu que pour l'algorithme (pas de Python, pas de librairie d'IA).
- **Moteur** : Unity 2017.1.2f1.
- **Librairies** : `UnityEngine` (Random, physique, coroutines `IEnumerator`), `UnityEngine.UI` (panneau de l'ennemi le plus fort), `System.IO` (`StreamWriter` pour les statistiques), `System.Linq`. Code de flocking (Boids) importé pour certains mouvements.
- **Run-time** : jeu compilé pour Windows (bureau), clavier-souris ou manette Xbox. L'algorithme tourne dans la boucle du jeu, en temps réel, pendant que le joueur joue.
- **Documentation** : générée avec Doxygen (dossier `docs/latex` du dépôt).

### Algorithme utilisé et type

- **Algorithme génétique** à codage réel, une génération par vague.
- **Sélection élitiste** : le meilleur ennemi de la vague (`fittestIndividual`) est le premier parent de **tous** les couples ; le 2e parent est pris à tour de rôle dans la vague précédente.
- **Croisement arithmétique** : chaque gène de l'enfant = moyenne des gènes des deux parents (`(x + y) / 2`), puis on le garde sous la borne maximale.
- **Mutation** : chaque gène est retiré au hasard entre −10 % et +10 % de sa valeur (`MUTATION_MULT = 0.1`), sur tous les enfants.

### Structure et paramètres

- **Fichiers clés** : `EvolutionController.cs` (population, générations, sélection, croisement, statistiques), `Individual.cs` (génome, bornes, mutation, fonctions de fitness), `GameController.cs` (vagues).
- **5 fonctions de fitness**, choisies dans le menu Options du jeu :
  1. temps de vie ;
  2. survie à la vague (0 ou 1) ;
  3. précision des tirs ;
  4. nombre de tirs touchés ;
  5. **précision × temps de vie** (fonction par défaut) : récompense un ennemi qui vit longtemps **et** qui touche le joueur.
- **Une génération** : la vague finit → calcul des fitness → l'ennemi le plus fort est affiché → les enfants sont créés 2 par 2 (croisement puis mutation) jusqu'à remplir la population → ils apparaissent en haut de l'écran.
- **Taille de population, taux de croisement et taux de mutation** : variables publiques (`populationSize`, `crossoverRate`, `mutationRate`) réglées dans l'inspecteur Unity ; leurs valeurs ne sont pas publiées dans le texte du projet.

---

## RÉSULTATS

### Explications

- **Résultat annoncé** : les ennemis deviennent meilleurs vague après vague, et le jeu devient plus difficile alors qu'aucune ligne de code n'augmente leurs statistiques directement. L'auteur ne publie pas de courbe de fitness ni de chiffres : la preuve est le panneau « Most Powerful Enemy » et le fichier `statistics.txt` (meilleure fitness par génération).
- **Ce que j'ai trouvé en lisant le code** (utile pour éviter les mêmes erreurs) :
  - `mutationRate` est déclaré mais **jamais utilisé** : tous les gènes de tous les enfants mutent à chaque génération.
  - Dans `Crossover`, quand on ne croise pas, le code fait `babyF = father`. En C#, ça change seulement la variable locale, pas l'enfant de l'appelant : l'enfant garde alors les **gènes aléatoires** reçus à sa création. Une partie de la population repart donc de zéro à chaque vague, ce qui freine la convergence (mais garde de la diversité).
  - La condition est aussi inversée : on croise quand le nombre aléatoire est **plus grand** que `crossoverRate`, donc ce paramètre est en fait la probabilité de **ne pas** croiser.
  - Le même meilleur ennemi est parent de tous les enfants : la population risque de converger très vite vers un seul profil (perte de diversité, minimum local).
- **Ce que je retiens pour mon projet** : une génération par vague fonctionne et se voit bien en démo ; un panneau qui montre le meilleur génome est très parlant ; mais il faut des taux réellement appliqués, une sélection moins élitiste (tournoi) et une courbe de fitness par génération pour prouver l'évolution.

### Résultats (illustrations)

*(coller ici la capture « Most Powerful Enemy (Wave n) » de la page du projet, qui montre vitesse, cadence de tir, esquive, temps de vie, précision et tirs touchés de l'ennemi le plus fort ; si possible une capture de deux vagues éloignées pour comparer)*
