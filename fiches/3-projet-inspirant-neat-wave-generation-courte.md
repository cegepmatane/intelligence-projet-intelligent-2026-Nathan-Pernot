# FICHE - Projet INSPIRANT (fiche courte, page 1 seulement)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | A NEAT Approach to Wave Generation in Tower Defense Games |
| **URL du projet** | Article : https://www.open-access.bcu.ac.uk/13568/1/A_NEAT_Approach_to_Wave_Generation_in_Tower_Defense_Games___IMET.pdf |
| **Auteurs** | Daniel Hind et Carlo Harvey, DMTLab, Birmingham City University |
| **Librairie** | UnitySharpNeat (implémentation de NEAT pour Unity) |
| **Sources de données** | Aucune banque de données : le réseau s'entraîne dans le jeu, contre des dispositions de tours préparées par les auteurs. L'évaluation finale utilise un questionnaire de joueurs (Game Experience Questionnaire, GEQ). |

**Illustrer le projet** : *(coller ici la figure 2 de l'article : cinq agents NEAT qui s'entraînent en même temps dans Unity, chacun contre sa copie du niveau)*

### Résumer le projet

Les auteurs ont fait un tower defense dans Unity 2020.2 et remplacé les vagues écrites à la main par un **directeur de vagues** : un réseau de neurones qui regarde l'état du jeu (les tours du joueur, leur type de dégâts, leur position sur les chemins) et choisit quels ennemis envoyer pour mettre ces défenses en difficulté. Le réseau n'est pas entraîné par rétropropagation : il est **évolué** avec NEAT, un algorithme génétique qui fait évoluer à la fois les poids et la structure (neurones et connexions) du réseau. La fitness est basée sur le chemin moyen parcouru par les ennemis avant de mourir. Après environ 5 000 générations, le réseau donnait des vagues qui contraient les défenses (par exemple, envoyer des ennemis résistants au type de dégâts d'un couloir).

Ils ont ensuite comparé ces vagues générées à des vagues faites par un humain, avec un test A/B à l'aveugle sur 22 joueurs (11 par groupe). Résultat : pas de différence nette dans l'expérience rapportée par les joueurs, donc les vagues de l'IA étaient aussi bonnes que celles d'un concepteur, mais l'effet sur l'engagement n'est pas prouvé. Le projet montre aussi le coût : des milliers de générations et une fitness difficile à bien définir.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Élevé : neuroévolution NEAT, entraînement parallèle dans Unity, étude avec des joueurs |
| **Temps de la réalisation** | Plusieurs mois (projet de recherche universitaire avec article) |
| **Temps d'entraînement** | Long : environ 5 500 générations, avec 5 agents entraînés en parallèle dans la même scène Unity (probablement plusieurs heures) |
