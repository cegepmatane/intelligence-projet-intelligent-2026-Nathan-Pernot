# FICHES 0 - Projets INSPIRANTS

- **Étudiant(e) :** Nathan Pernot
- **Dépôt GitHub :** https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot

## Les 10 URLs de ma recherche d'inspiration (1 point)

1. **Evo-Strike** : https://thomasfisherse.github.io/2021-01-20-EvoGame
2. **Smooth Jazz Tower Defence** : https://brianmckenna.org/blog/pyweek_13
3. **A NEAT Approach to Wave Generation in Tower Defense Games** : https://www.open-access.bcu.ac.uk/13568/1/A_NEAT_Approach_to_Wave_Generation_in_Tower_Defense_Games___IMET.pdf
4. **evotd** : https://github.com/jsnell/evotd
5. **Tower_defense_ai** : https://github.com/code-ash-IIT/Tower_defense_ai
6. **pyTowerr** : https://github.com/Sphincz/pyTowerr
7. **Automated Evaluation for AI Controllers in Tower Defense Game Using Genetic Algorithm** : https://eprints.ums.edu.my/id/eprint/12262/1/Automated_Evaluation_for_AI_Controllers_in_Tower_Defense_Game_Using_Genetic_Algorithm.pdf
8. **genetic-zombie** : https://github.com/psosnicki/genetic-zombie
9. **Genetic Algorithm in Unity3D** : https://github.com/Sebastian-Schuchmann/Genetic-Algorithm-in-Unity3D
10. **AI-shooter** : https://github.com/mrs714/AI-shooter

---

## Projet inspirant 1 : Evo-Strike (Fiche courte (0,5 point))

### RÉSUMÉ
- **Nom du projet :** Evo-Strike
- **URLs du projet :**
  - https://thomasfisherse.github.io/2021-01-20-EvoGame
  - https://thomasfisherse.github.io/2021-01-20-EvoGame
  - https://github.com/ThomasFisherSE/Evo-Strike/releases/tag/v1.0.0
- **Sources de données ou Univers virtuels :** Aucune banque de données : l'univers est le jeu lui-même. Les « données » sont produites pendant la partie (temps de vie, précision des tirs, survie de chaque ennemi) et écrites dans statistics.txt à chaque génération.

![Illustration du projet 1](https://thomasfisherse.github.io/assets/img/projects/evogame/Most%20Powerful.png)

#### Résumer le projet
Evo-Strike est un jeu de tir spatial à défilement vertical fait dans Unity en C#. Le joueur pilote un vaisseau, détruit des astéroïdes, ramasse des bonus et affronte des vagues de vaisseaux ennemis. Le code ne rend jamais les ennemis plus forts directement : chaque vague est une génération d'un algorithme génétique. Chaque ennemi porte un génome (vitesse, esquive, cadence de tir), et à la fin de la vague, on calcule sa fitness à partir de ce qu'il a réussi contre le joueur (temps de vie, précision).

La vague suivante est produite en croisant les meilleurs ennemis de la vague précédente, puis en mutant un peu leurs gènes. Résultat annoncé par l'auteur : les ennemis s'améliorent seuls au fil des vagues, et le jeu devient plus difficile en s'adaptant à la façon de jouer de la personne. Après chaque vague, un panneau montre l'« ennemi le plus puissant » avec ses gènes et ses résultats.

#### Caractériser le projet (estimés)
| Critère | Estimé |
| :--- | :--- |
| **Niveau de difficulté** | Moyen : jeu Unity complet (menus, options, sons, pool d'objets) mais algorithme génétique simple, sans librairie d'IA |
| **Temps de la réalisation** | Une session universitaire (projet de fin d'études), dont quelques semaines pour la partie génétique |
| **Temps d'entraînement** | Aucun entraînement à l'avance : l'évolution se fait pendant la partie, une génération par vague (environ une minute de jeu par génération) |

---

## Projet inspirant 2 : Smooth Jazz Tower Defence (Fiche courte (0,5 point))

### RÉSUMÉ
- **Nom du projet :** Smooth Jazz Tower Defence
- **URLs du projet :**
  - https://brianmckenna.org/blog/pyweek_13
  - https://pyweek.org/e/gradlassians
  - https://www.youtube.com/watch?v=UcnVr_XKv3M
- **Sources de données ou Univers virtuels :** Aucune banque de données : les créatures et leurs gènes sont générés par le jeu. Le thème imposé du concours était « Mutate! ».

#### Résumer le projet
Un tower defense écrit en une semaine pour le concours PyWeek, avec la librairie Python pyglet. Le joueur place des tours sur des cases rouges de la carte pour arrêter des vagues de créatures. La différence avec un tower defense classique : les créatures évoluent. Un algorithme génétique choisit les meilleures créatures de la vague, les « reproduit » entre elles et ajoute un peu de mutation pour former la vague suivante.

Créatures et tours sont codées par couleur selon 3 spécialités : rouge = vie, bleu = armure, vert = vitesse. Les tours de chaque couleur sont fortes contre une spécialité, donc si le joueur mise trop sur un type de tour, les créatures évoluent vers la spécialité qui y résiste. C'est l'idée de mon projet en version très courte : le jeu « apprend » la stratégie du joueur et la contre.

#### Caractériser le projet (estimés)
| Critère | Estimé |
| :--- | :--- |
| **Niveau de difficulté** | Facile à moyen : petit jeu 2D, algorithme génétique simple sur 3 caractéristiques |
| **Temps de la réalisation** | 1 semaine (durée du concours PyWeek), à 5 personnes |
| **Temps d'entraînement** | Aucun à l'avance : l'évolution se fait pendant la partie, une génération par vague |

---

## Projet inspirant 3 : A NEAT Approach to Wave Generation in Tower Defense Games (Fiche longue (2 points))

### RÉSUMÉ
- **Nom du projet :** A NEAT Approach to Wave Generation in Tower Defense Games
- **URLs du projet :**
  - https://www.open-access.bcu.ac.uk/13568/1/A_NEAT_Approach_to_Wave_Generation_in_Tower_Defense_Games___IMET.pdf
- **Sources de données ou Univers virtuels :** Aucune banque de données : le réseau s'entraîne dans le jeu, contre des dispositions de tours préparées par les auteurs. L'évaluation finale utilise un questionnaire de joueurs (Game Experience Questionnaire, GEQ).

#### Résumer le projet
Les auteurs ont fait un tower defense dans Unity 2020.2 et remplacé les vagues écrites à la main par un directeur de vagues : un réseau de neurones qui regarde l'état du jeu (les tours du joueur, leur type de dégâts, leur position sur les chemins) et choisit quels ennemis envoyer pour mettre ces défenses en difficulté. Le réseau n'est pas entraîné par rétropropagation : il est évolué avec NEAT, un algorithme génétique qui fait évoluer à la fois les poids et la structure (neurones et connexions) du réseau. La fitness est basée sur le chemin moyen parcouru par les ennemis avant de mourir. Après environ 5 000 générations, le réseau donnait des vagues qui contraient les défenses (par exemple, envoyer des ennemis résistants au type de dégâts d'un couloir).

Ils ont ensuite comparé ces vagues générées à des vagues faites par un humain, avec un test A/B à l'aveugle sur 22 joueurs (11 par groupe). Résultat : pas de différence nette dans l'expérience rapportée par les joueurs, donc les vagues de l'IA étaient aussi bonnes que celles d'un concepteur, mais l'effet sur l'engagement n'est pas prouvé. Le projet montre aussi le coût : des milliers de générations et une fitness difficile à bien définir.

#### Caractériser le projet (estimés)
| Critère | Estimé |
| :--- | :--- |
| **Niveau de difficulté** | Élevé : neuroévolution NEAT, entraînement parallèle dans Unity, étude avec des joueurs |
| **Temps de la réalisation** | Plusieurs mois (projet de recherche universitaire avec article) |
| **Temps d'entraînement** | Long : environ 5 500 générations, avec 5 agents entraînés en parallèle dans la même scène Unity (probablement plusieurs heures) |

### DONNÉES
#### Source des données
- **[LIENS] Sources de données et explications :**
  - Aucune banque de données. Les données sont produites par le jeu pendant l'entraînement.
- Univers : un tower defense fait dans Unity 2020.2.1f1 à partir du gabarit commercial Tower Defense Toolkit 4 (TDTK-4, de SongGameDev). Le NEAT vient de UnitySharpNeat, un portage Unity de SharpNEAT.
- Génération des situations : 10 couloirs (« lanes ») ont chacun une disposition de tours fixe, faite à la main.
  - Chaque tour qui fait des dégâts a son propre couloir, pour que le réseau apprenne ses forces et ses faiblesses.
  - Certains couloirs n'ont qu'un seul type de dégâts.
  - Les autres imitent de vraies défenses de joueurs.
- Entraînement : chaque agent passe par les 10 dispositions (10 essais), et sa fitness est la moyenne de ces essais.
  - Après environ 5 000 générations, la fitness plafonne entre 95 et 100.
  - Les dispositions sont alors rendues beaucoup plus difficiles, et le réseau s'entraîne encore 500 générations.
  - Le champion final a une fitness de 56,3 contre les dispositions difficiles.
- Data Augmentation : aucune. La seule variation vient du passage par plusieurs couloirs et de la difficulté augmentée après 5 000 générations. Aucun fichier ni aucune fonction n'est nommé.
- Classes de code nommées dans l'article :
  - AIWaveManager : donne les entrées aux agents, lit leurs sorties et renvoie le résultat de la vague.
  - NeatGameWaveGeneratorUnit : un agent NEAT. Il lit l'état du couloir, active son réseau et produit la vague.
  - SpawnManager : la classe de TDTK-4, modifiée pour pouvoir insérer des vagues pendant la partie.
- **[LIENS] Data augmentation :**
  Non, il n'y a pas de data augmentation. La seule variation vient des 10 couloirs aux dispositions de tours différentes, puis de dispositions plus difficiles après environ 5 000 générations. Aucun fichier ni aucune fonction d'augmentation n'est nommé dans l'article.
Le jeu n'a jamais été publié, donc il n'y a pas de lien vers son code. Seule la librairie est publique : https://github.com/flo-wolf/UnitySharpNEAT

#### Préparation
- **FORMAT Informatique :** - Il n'y a pas de fichiers d'échantillons (aucune image, aucun CSV, aucun son). L'état du jeu est lu directement en mémoire pendant la partie.
- La sortie d'un agent est un tableau de double dans [0, 1], une priorité par type d'ennemi.
- Les 6 ennemis sont décrits dans la Table I :
  - Transport : coût 1, vie 17, vitesse 1,5
  - Speeder : coût 3
  - Support : coût 5
  - Carrier : coût 7
  - Tank : coût 25, vie 650
  - Drone : coût 3, volant
- Les 6 tours sont décrites dans la Table II :
  - Machine Gun : coût 10
  - Zapper : coût 15
  - Laser : coût 20
  - Cannon : coût 25
  - Slow : coût 25
  - Support : coût 30
- L'article ne précise pas le format dans lequel le réseau est sauvegardé. (SharpNEAT utilise habituellement du XML, mais l'article ne le dit pas.)
- **FORMAT Mathématique (Reshape / encodage) :** - Entrée : un vecteur de 8 entiers (Fig. 3) : le nombre de tours de chaque type dans le niveau (Machine Gun, Zapper, Laser, Cannon, Slow, Support), plus Resource et Barricade, inutilisés. Une tour améliorée compte pour 2.
- Sortie : un vecteur de 6 réels double dans [0, 1], la priorité d'apparition de chaque type d'ennemi.
- Normalisation : l'article ne mentionne aucune normalisation des entrées.
- Décodage de la sortie en vague :
  a. Les points d'apparition de la vague sont répartis entre les types d'ennemis, en proportion de leur priorité.
  b. Les points qui restent vont au type suivant le plus prioritaire, jusqu'à ce que tout soit dépensé.
  c. Les ennemis apparaissent du plus cher au moins cher, avec 1 s entre chacun.
- Génome : c'est un génome NEAT. Il code les nœuds et les connexions, donc la topologie et les poids évoluent ensemble. Sa taille varie au fil de l'évolution, et la topologie finale est montrée dans la Fig. 3. Ce n'est pas un vecteur de taille fixe.
- **FORMAT d'Intelligence (annotations et lien) :** - Il n'y a pas d'annotations. L'apprentissage est guidé par une fonction de fitness (Algorithme 1).
R = Clamp( Σ PathCompletion(unité) / nb_unités_apparues , 0, 1 )   // 0 si aucune unité
F = Clamp( 100 × R , 0, 100 )
- La fitness est donc la progression moyenne des ennemis sur le chemin, de 0 à 100.
- L'article décrit 3 critères prévus au départ : récompense pour chaque point de dégâts, distance moyenne parcourue, et forte pénalité si la vague demande plus d'unités que de points d'apparition. La version finale ne garde que la progression moyenne : « fitness was entirely determined by the average path completion ».

### ALGORITHME
#### Langages, librairies et run-time utilisés
- ★ Entraînement : C# dans le moteur Unity 2020.2.1f1 ; l'évolution NEAT tourne dans la scène du jeu, avec 10 agents en parallèle (un par couloir).
- ★ Affichage / exécution : le même jeu Unity (C#), bâti sur le gabarit Tower Defense ToolKit 4 (TDTK-4, SongGameDev, Unity Asset Store) ; le réseau champion génère les vagues pendant la partie.
- ★ IA : SharpNEAT (Colin Green, C#) https://github.com/colgreen/sharpneat via UnitySharpNEAT https://github.com/flo-wolf/UnitySharpNEAT (MIT ; probablement ce portage : c'est celui pour Unity 2020 qui a la classe NeatSupervisor que l'article nomme). Pas de librairie de matrices : SharpNEAT calcule le réseau lui-même.
- ★ Graphiques et formats : rendu et interface de Unity / TDTK-4 ; configuration NEAT en XML (*.config.xml) et population sauvegardée en XML par UnitySharpNEAT. Pas de connectivité réseau. Étude : questionnaire GEQ et test t.
- ★ Run-time : éditeur Unity sur un PC (matériel non précisé), sans GPU ni Colab. Tests joueurs : jeu compilé, téléchargé et joué à la maison sans supervision (COVID-19).

#### Algorithme utilisé et type
- ★ NEAT (NeuroEvolution of Augmenting Topologies, Stanley et Miikkulainen 2002) : neuroévolution, un algorithme génétique qui fait évoluer à la fois les poids et la topologie d'un réseau de neurones régulier (pas convolutif).
- ★ Tâche : directeur de vagues (génération de contenu, ajustement dynamique de la difficulté) : d'après les tours du joueur, choisir quels ennemis faire apparaître dans la prochaine vague.
- ★ Code : le code du jeu n'est pas publié (classes nommées dans l'article : AIWaveManager, NeatGameWaveGeneratorUnit). Code de l'algorithme : https://github.com/flo-wolf/UnitySharpNEAT/blob/main/Assets/UnitySharpNEAT/Helper/Experiment.cs (NeatEvolutionAlgorithm de SharpNEAT).

#### Structure et paramètres
- ★ Entrée : 8 neurones (Fig. 3), nombre de tours de chaque type (Machine Gun, Zapper, Laser, Cannon, Slow, Support, + Resource et Barricade inutilisés). Génome : liste de nœuds + liste de connexions pondérées, de taille variable.
- ★ Couches cachées : aucune couche fixe ; NEAT ajoute neurones et connexions par mutation (topologie évoluée, Fig. 3). Sélection et croisement de SharpNEAT (défauts de la librairie) : spéciation k-means (10 espèces), élitisme 20 % par espèce, parents pris dans les 20 % meilleurs, enfants 50 % par mutation / 50 % par croisement.
- ★ Sortie : 6 neurones dans [0, 1] (sigmoïde, SteepenedSigmoid par défaut dans SharpNEAT) = priorité de Transport, Speeder, Support, Carrier, Tank, Drone. Fitness = 100 × progression moyenne des ennemis sur le chemin, moyennée sur 10 couloirs.
- ★ Hyperparamètres : 10 agents en parallèle, 10 essais par génome, environ 5 000 générations + 500 sur des défenses plus dures. Taille de population et taux de mutation non donnés dans l'article ; défauts de SharpNEAT : mutation des poids 98,8 %, ajout de neurone 0,5 %, ajout de connexion 5 %, retrait de connexion 0,4 % ; population 50 dans la config d'exemple de UnitySharpNEAT.

```
Le code du jeu n'est pas publié. Configuration de l'algorithme dans UnitySharpNEAT (https://github.com/flo-wolf/UnitySharpNEAT/blob/main/Assets/UnitySharpNEAT/Helper/Experiment.cs) :

_eaParams = new NeatEvolutionAlgorithmParameters();      // élitisme, sélection, croisement
_eaParams.SpecieCount = _specieCount;
_neatGenomeParams = new NeatGenomeParameters();          // taux de mutation
_neatGenomeParams.FeedforwardOnly = _activationScheme.AcyclicNetwork;
...
var speciation = new KMeansClusteringStrategy<NeatGenome>(new ManhattanDistanceMetric(1.0, 0.0, 10.0));
var ea = new NeatEvolutionAlgorithm<NeatGenome>(_eaParams, speciation, complexityRegulation);
new NeatGenomeFactory(InputCount, OutputCount, _neatGenomeParams);   // ici 8 entrées, 6 sorties

Fichier de config (exemple de UnitySharpNEAT, Resources/CarExperiment.config.xml) :
<PopulationSize>50</PopulationSize> <SpecieCount>10</SpecieCount>
<Activation><Scheme>Acyclic</Scheme></Activation>
<ComplexityRegulationStrategy>Absolute</ComplexityRegulationStrategy> <ComplexityThreshold>10</ComplexityThreshold>

Fitness de l'article (Algorithme 1) :
fMaxFitness = 100; fAvgComp = GetAveragePathCompletion(P, U);
F = Clamp(fMaxFitness * fAvgComp, 0, fMaxFitness);
```

### RÉSULTATS
#### Explications
Entraînement : après environ 5 000 générations, le réseau bat régulièrement les 10 couloirs (fitness de 95 à 100, plateau). Les défenses sont alors rendues beaucoup plus difficiles : 500 générations de plus, fitness à peu près stable. Le champion final a une fitness de 56,3 contre ces défenses difficiles. Sa topologie (Fig. 3) relie les 6 types de tours aux 6 ennemis ; il choisit surtout des Speeders et des Transports, très rarement des Tanks (Fig. 4).

Étude avec des joueurs : test A/B à l'aveugle, 22 joueurs (11 vagues de l'IA, 11 vagues faites à la main), questionnaire GEQ. Totaux IA / humain : compétence 149 / 120, immersion 152 / 115, flow 107 / 86, tension 18 / 33, défi 72 / 86, affect négatif 23 / 32, affect positif 179 / 167. Valeurs p de 0,06 à 0,41 : aucune différence significative.

Forces (selon les auteurs) : les vagues de l'IA ne se distinguent pas de vagues faites par un designer ; contenu sans fin ; utile pour équilibrer les unités (l'IA en délaissait certaines, ce qui a fait corriger leurs stats).
Limites : l'IA est jugée moins difficile que l'humain ; entraînement long ; il faut tout réentraîner si on ajoute des tours ou des ennemis ; vagues prévisibles (1 s entre ennemis, du plus cher au moins cher) ; échantillon trop petit pour conclure.
