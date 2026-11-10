# FICHE - Projet INSPIRANT (fiche courte, page 1 seulement)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | Poundcake |
| **URL du projet** | https://github.com/Laurnh/poundcake |
| **URL 2 du projet** | Site de l'application : http://www.poundcake.fun |
| **Auteure** | Lauren Holzbauer, projet de 3 semaines chez Insight Data Science (juin 2018), licence MIT |
| **Sources de données** | Google Images : recherches « flat bench press machine », « hyperextension bench », « leg press 45 degree », « plyometric box », « power rack », plus des photos d'intérieurs de gym (code de récupération et d'augmentation dans le dossier `data_augmentation/` du dépôt) |

**Illustrer le projet** : *(coller ici une capture du site ou d'une image simulée : un appareil détouré incrusté sur une photo d'intérieur de gym)*

### Résumer le projet

Poundcake aide les débutantes en musculation : on prend en photo un appareil dans la salle, l'application dit de quel appareil il s'agit (banc de développé couché, banc à lombaires, presse à cuisses, boîte de pliométrie, cage à squat) et propose des vidéos pour bien l'utiliser. Le problème de départ : Google Images donne surtout des appareils sur **fond blanc**, alors que l'utilisatrice prendra sa photo dans une vraie salle.

La solution est une **augmentation de données par incrustation** : chaque appareil sur fond blanc est collé sur plusieurs photos d'intérieurs de gym, ce qui crée beaucoup d'images « réalistes » simulées. Un CNN de 3 couches convolutives (Keras / TensorFlow) est entraîné sur ces images simulées, testé sur des images simulées mises de côté, puis validé sur une centaine de **vraies** photos prises en salle. L'application Web est faite avec Flask, HTML / JavaScript, et hébergée sur AWS.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Moyen : CNN simple comme en classe, la difficulté est dans la construction du jeu de données |
| **Temps de la réalisation** | 3 semaines (indiqué par l'auteure), application Web comprise |
| **Temps d'entraînement** | Moins d'une heure : petit CNN de 3 couches sur 5 classes |
