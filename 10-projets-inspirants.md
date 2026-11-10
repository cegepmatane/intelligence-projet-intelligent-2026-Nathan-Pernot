# 10 projets inspirants : des ennemis qui évoluent dans un jeu

Recherche large (entonnoir) autour de mon idée : un tower defense fait de zéro dans Unity, où les vagues d'attaquants évoluent avec un algorithme génétique pour contrer les défenses du joueur.
J'ai cherché sur GitHub, itch.io, PyWeek, Google Scholar et des sites de développeurs. J'ai gardé des projets où un algorithme évolutif sert **dans un jeu** : ennemis qui évoluent, vagues générées, ou IA qui apprend à jouer.

| # | Projet | Liens | Univers | Ce qui évolue | Technique |
|---|--------|-------|---------|---------------|-----------|
| 1 | **Evo-Strike** (Thomas Fisher, projet de fin d'études, Swansea University, 2021) | [page](https://thomasfisherse.github.io/2021-01-20-EvoGame) · [GitHub](https://github.com/ThomasFisherSE/Evo-Strike) · [téléchargement](https://github.com/ThomasFisherSE/Evo-Strike/releases/tag/v1.0.0) | Space shooter Unity / C# | Les vaisseaux ennemis : vitesse, esquive, cadence de tir. Chaque vague = une génération | Algorithme génétique fait main : 8 gènes réels, 5 fonctions de fitness au choix, croisement par moyenne, mutation ±10 % |
| 2 | **Smooth Jazz Tower Defence** (Brian McKenna et 4 coéquipiers, PyWeek #13, 2011) | [article](https://brianmckenna.org/blog/pyweek_13) · [PyWeek](https://pyweek.org/e/gradlassians) · [vidéo](https://www.youtube.com/watch?v=UcnVr_XKv3M) | Tower defense en Python (pyglet), thème « Mutate! » | Les créatures : les meilleures sont croisées entre elles, avec un peu de mutation. 3 spécialités : vie, armure, vitesse | Algorithme génétique |
| 3 | **A NEAT Approach to Wave Generation in Tower Defense Games** (Daniel Hind et Carlo Harvey, Birmingham City University) | [article PDF](https://www.open-access.bcu.ac.uk/13568/1/A_NEAT_Approach_to_Wave_Generation_in_Tower_Defense_Games___IMET.pdf) | Tower defense Unity 2020.2 | Un réseau de neurones « directeur de vagues » qui choisit les ennemis selon les tours du joueur | Neuroévolution NEAT (UnitySharpNeat), ~5 000 générations, test A/B avec 22 joueurs |
| 4 | **evotd** (jsnell) | [GitHub](https://github.com/jsnell/evotd) | Tower defense en JavaScript (navigateur) | L'IA qui joue au tower defense | Algorithme génétique, licence MIT |
| 5 | **Tower_defense_ai** (code-ash-IIT) | [GitHub](https://github.com/code-ash-IIT/Tower_defense_ai) | Tower defense en Python, mode manuel et mode IA | Le placement des tours (l'IA joue le défenseur) | Algorithme génétique codé de zéro, annoncé au niveau d'un humain |
| 6 | **pyTowerr** (Sphincz) | [GitHub](https://github.com/Sphincz/pyTowerr) | Tower defense 2D en Python fait pour l'IA | Le joueur IA | Algorithmes génétiques et apprentissage par renforcement, licence MIT |
| 7 | **Automated Evaluation for AI Controllers in Tower Defense Game Using Genetic Algorithm** (Tan et al., Universiti Malaysia Sabah, 2013) | [article PDF](https://eprints.ums.edu.my/id/eprint/12262/1/Automated_Evaluation_for_AI_Controllers_in_Tower_Defense_Game_Using_Genetic_Algorithm.pdf) | Tower defense de recherche | Les poids de réseaux de neurones (feed-forward et Elman) qui contrôlent le jeu | Algorithme génétique qui ajuste les poids |
| 8 | **genetic-zombie** (psosnicki) | [GitHub](https://github.com/psosnicki/genetic-zombie) | Simulation Unity / C# | Des zombies qui apprennent à éviter les obstacles et trouver le chemin vers une cible | Algorithme génétique simple, licence MIT |
| 9 | **Genetic Algorithm in Unity3D** (Sebastian Schuchmann) | [GitHub](https://github.com/Sebastian-Schuchmann/Genetic-Algorithm-in-Unity3D) | Unity / C# | Des cubes qui apprennent à atteindre un but | Algorithme génétique générique (sélection, croisement, mutation à adapter selon le type de gène) |
| 10 | **AI-shooter** (mrs714) | [GitHub](https://github.com/mrs714/AI-shooter) | Unity 2022.1 / C# | Un agent qui apprend à esquiver des ennemis et viser des projectiles | Réseau de neurones entraîné par un algorithme génétique fait main |
| 11 | **Supporting Game Design with Evolutionary Algorithms** (Game Developer) | [article](https://gamedeveloper.com/design/supporting-game-design-with-evolutionary-algorithms) | Article de conception de jeu | Le contenu et l'équilibrage du jeu | Algorithmes évolutifs comme outil pour le concepteur |

## Ce que je retiens de la recherche

Trois façons de mettre un algorithme évolutif dans un jeu :

- **Les ennemis évoluent contre le joueur** (projets 1, 2, 3) : chaque vague est une génération et la fitness vient de ce que les ennemis ont réussi contre le joueur. C'est mon idée.
- **L'IA apprend à jouer** (projets 4, 5, 6, 7, 10) : l'algorithme évolue un joueur artificiel. Utile pour moi aussi : un défenseur automatique peut servir à entraîner mes vagues sans que je joue à chaque génération.
- **Exemples Unity simples** (projets 8, 9) : bons pour voir comment écrire la population, la sélection, le croisement et la mutation en C#.

## Les 3 projets sélectionnés

1. **Evo-Strike** : **fiche longue**. Le plus proche de mon projet sur le plan technique : Unity, C#, ennemis dont les statistiques évoluent d'une vague à l'autre, et le code est public, donc je peux lire exactement comment le génome, la fitness, le croisement et la mutation sont codés.
2. **Smooth Jazz Tower Defence** : fiche courte. C'est un tower defense où les créatures évoluent, donc exactement mon genre de jeu. Les 3 spécialités (vie, armure, vitesse) contre 3 types de tours me donnent une base pour équilibrer mon jeu.
3. **A NEAT Approach to Wave Generation** : fiche courte. Un tower defense Unity avec une approche plus poussée (neuroévolution) et une vraie évaluation avec des joueurs. Il montre aussi les pièges : des milliers de générations et une fitness difficile à définir.
