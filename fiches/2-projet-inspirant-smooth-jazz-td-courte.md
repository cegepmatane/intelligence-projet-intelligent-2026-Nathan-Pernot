# FICHE - Projet INSPIRANT (fiche courte, page 1 seulement)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | Smooth Jazz Tower Defence |
| **URL du projet** | https://brianmckenna.org/blog/pyweek_13 |
| **URL 2 du projet** | Page PyWeek et téléchargements : https://pyweek.org/e/gradlassians |
| **URL 3 du projet** | Vidéo : https://www.youtube.com/watch?v=UcnVr_XKv3M |
| **Auteurs** | Brian McKenna et 4 autres développeurs diplômés d'Atlassian (équipe « gradlassians »), PyWeek #13, septembre 2011 |
| **Sources de données** | Aucune banque de données : les créatures et leurs gènes sont générés par le jeu. Le thème imposé du concours était « Mutate! ». |

**Illustrer le projet** : *(coller ici une capture de la vidéo YouTube : la carte, les tours à droite et les créatures colorées selon leur spécialité)*

### Résumer le projet

Un tower defense écrit en une semaine pour le concours PyWeek, avec la librairie Python pyglet. Le joueur place des tours sur des cases rouges de la carte pour arrêter des vagues de créatures. La différence avec un tower defense classique : les créatures **évoluent**. Un algorithme génétique choisit les meilleures créatures de la vague, les « reproduit » entre elles et ajoute un peu de mutation pour former la vague suivante.

Créatures et tours sont codées par couleur selon 3 spécialités : **rouge = vie**, **bleu = armure**, **vert = vitesse**. Les tours de chaque couleur sont fortes contre une spécialité, donc si le joueur mise trop sur un type de tour, les créatures évoluent vers la spécialité qui y résiste. C'est l'idée de mon projet en version très courte : le jeu « apprend » la stratégie du joueur et la contre.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Facile à moyen : petit jeu 2D, algorithme génétique simple sur 3 caractéristiques |
| **Temps de la réalisation** | 1 semaine (durée du concours PyWeek), à 5 personnes |
| **Temps d'entraînement** | Aucun à l'avance : l'évolution se fait pendant la partie, une génération par vague |
