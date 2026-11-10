# FICHE - Projet INSPIRANT (fiche longue)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | Workout Recognition using CNN and Deep Learning |
| **URL du projet** | https://debuggercafe.com/workout-recognition-using-cnn/ |
| **URL 2 du projet** | Code source : section « Download Code » au bas de l'article (zip avec `src/`, poids entraînés et images de test) |
| **Auteur** | Sovit Ranjan Rath (DebuggerCafe), publié le 19 juin 2023 |
| **Sources de données** | Kaggle *Workout/Exercise Images* (Hasyim Abdillah) : https://www.kaggle.com/datasets/hasyimabdillah/workoutexercises-images |

**Illustrer le projet** : *(coller ici la figure 1 de l'article : le GIF où le nom de l'exercice s'affiche sur la vidéo, et la figure 2 : grille d'images du jeu de données)*

### Résumer le projet

Le projet entraîne un réseau convolutif à reconnaître, à partir d'une seule photo, lequel de 22 exercices de musculation une personne est en train de faire (squat, soulevé de terre, développé couché, traction, pompe, curl, etc.). L'auteur part d'un ResNet50 déjà entraîné sur ImageNet, remplace sa dernière couche par une couche de 22 sorties, puis réentraîne tout le réseau sur environ 12 500 photos d'exercices.

Après 10 époques, le modèle atteint 98,8 % d'exactitude en validation. Il est ensuite utilisé sur des images jamais vues et sur des vidéos, image par image, en écrivant la classe prédite sur chaque image. L'auteur montre aussi les erreurs : par exemple, un *lat pulldown* (tirage vertical) prédit comme *chest fly machine*, deux exercices qui se font assis dans une machine.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Moyen : pipeline classique de classification d'images, mais transfert d'apprentissage et PyTorch (pas vu en classe) |
| **Temps de la réalisation** | 2 à 3 jours (récupérer les données, écrire `datasets.py`, `model.py`, `train.py`, l'inférence image et vidéo) |
| **Temps d'entraînement** | Environ 20 à 30 minutes pour 10 époques sur une RTX 3080 (10 Go) |

---

## DONNÉES

### Source des données

- **Banque** : *Workout/Exercise Images*, Kaggle, créée par Hasyim Abdillah avec 3 collaborateurs. Licence **CC BY-NC-SA 4.0** (utilisation non commerciale, partage dans les mêmes conditions). Taille : 867 Mo.
- **Nombre d'échantillons** : environ 13 900 images réparties en 22 dossiers (un dossier par exercice), de 500 à 900 images par classe.
- **Méthode d'acquisition** (selon la description Kaggle) : une partie a été filmée par l'auteur et ses amis, le reste vient de YouTube et de Google Images. Les vidéos ont été découpées en images avec le filtre de scène de VLC. Les vidéos d'origine sont dans un 2e jeu : https://www.kaggle.com/datasets/hasyimabdillah/workoutfitness-video
- **Les 22 classes** : barbell biceps curl, bench press, chest fly machine, deadlift, decline bench press, hammer curl, hip thrust, incline bench press, lat pulldown, lateral raises, leg extension, leg raises, plank, pull up, push up, romanian deadlift, russian twist, shoulder press, squat, t bar row, tricep dips, tricep pushdown.
- **Séparation** : 12 468 images d'entraînement et 1 385 de validation (environ 90 % / 10 %). Comme beaucoup d'images sont des images successives d'une même vidéo, l'auteur mélange les données avant de séparer.

### Est-ce qu'il y a du Data augmentation ?

Oui, seulement sur l'ensemble d'entraînement, à la volée pendant l'entraînement (`torchvision.transforms` dans `datasets.py`) :

- retournement horizontal aléatoire (probabilité 0,5) : un squat vu de gauche reste un squat vu de droite ;
- rotation aléatoire jusqu'à 35°.

L'ensemble de validation n'est pas augmenté : seulement redimensionné, recadré et normalisé.

### Préparation

**FORMAT informatique** : fichiers JPEG (`.jpg`) en couleur RGB. Les images extraites des vidéos font 480 × 360 pixels, celles de Google Images gardent leur taille d'origine (variable). Elles sont rangées en dossiers `train/<classe>/` et lues par `torchvision.datasets.ImageFolder`.

**FORMAT mathématique** (reshape) :

| Étape | Format |
|---|---|
| Image lue (PIL) | 480 × 360 × 3, entiers 0 à 255 (taille variable pour les images Web) |
| `Resize` | 256 × 256 × 3 |
| `CenterCrop(224)` | 224 × 224 × 3 |
| `ToTensor` | tenseur `(3, 224, 224)`, `float32` entre 0 et 1 (PyTorch met le canal en premier) |
| `Normalize` | chaque canal : (x − moyenne) / écart-type avec les valeurs d'ImageNet, moyenne [0,485 ; 0,456 ; 0,406] et écart-type [0,229 ; 0,224 ; 0,225] |
| Lot (`DataLoader`) | tenseur `(64, 3, 224, 224)` |

La normalisation avec les valeurs d'ImageNet est obligatoire ici, parce que les poids pré-entraînés de ResNet50 ont appris sur des images normalisées de cette façon.

**FORMAT d'intelligence (annotations)** : pas de fichier d'annotation. L'étiquette est le **nom du dossier** : `ImageFolder` trie les 22 dossiers par ordre alphabétique et donne à chacun un entier de 0 à 21 (`barbell biceps curl` = 0, …, `tricep pushdown` = 21). La correspondance est copiée dans `class_names.py`. Pour l'entraînement, l'étiquette reste un simple entier (la fonction de perte d'entropie croisée de PyTorch fait elle-même l'équivalent du *one-hot*).

**[LIEN] fichier d'annotation** : aucun, la structure des dossiers sert d'annotation (voir l'onglet *Data Explorer* de la page Kaggle).

---

## ALGORITHME

### Langages, librairies et run-time utilisés

- **Langage** : Python, autant pour l'entraînement que pour l'utilisation (scripts `.py` lancés en ligne de commande, pas de notebook).
- **Librairie d'IA** : PyTorch 2.0 et torchvision (`models.resnet50`, `datasets.ImageFolder`, `transforms`).
- **Librairies d'affichage et de formats** : Matplotlib (courbes de perte et d'exactitude), OpenCV (lecture des vidéos et écriture du nom de la classe sur chaque image), PIL.
- **Run-time** : ordinateur local, GPU NVIDIA RTX 3080 10 Go, processeur Intel i7 10e génération, 32 Go de RAM.
- **Utilisation** : `inference.py` (dossier d'images) et `inference_video.py` (vidéo image par image) avec les poids sauvegardés.

### Algorithme utilisé et type

- **Réseau neuronal convolutif (CNN)**, architecture **ResNet50** (réseau résiduel de 50 couches, He et al., 2015).
- **Transfert d'apprentissage** : on part des poids appris sur ImageNet (1,2 million d'images, 1 000 classes), puis on fait un *fine-tuning* de **toutes** les couches (aucune couche gelée).
- **Apprentissage supervisé** par rétropropagation du gradient, classification multiclasse (22 classes, une seule bonne réponse par image).

### Structure et paramètres

- **Entrée** : 224 × 224 × 3.
- **ResNet50** : convolution 7 × 7 de 64 kernels (pas de 2) + MaxPooling 3 × 3 → 4 étages de blocs résiduels « bottleneck » (3, 4, 6 et 3 blocs ; chaque bloc fait 1 × 1 → 3 × 3 → 1 × 1 avec une connexion qui saute le bloc) → les images passent de 56 × 56 à 7 × 7 pendant que le nombre de cartes monte jusqu'à 2 048 → **GlobalAveragePooling** → vecteur de 2 048.
- **Tête modifiée** : la couche `fc` d'origine (2 048 → 1 000 classes ImageNet) est remplacée par `Linear(2048, 22)`, suivie d'un softmax pour obtenir les probabilités.
- **Paramètres** : 23 553 110, tous entraînables (23 508 032 pour ResNet50 sans sa tête + 2 048 × 22 + 22 = 45 078 pour la nouvelle couche).
- **Hyperparamètres** : 10 époques, lots de 64 images, taux d'apprentissage initial 0,001 divisé par 10 après la 7e époque (*scheduler*). L'optimiseur et la fonction de perte ne sont pas nommés dans l'article ; pour une classification multiclasse en PyTorch, c'est normalement l'entropie croisée (`CrossEntropyLoss`).
- **Sauvegarde** : le modèle est sauvegardé à chaque fois que la perte de validation atteint un nouveau minimum.

---

## RÉSULTATS

### Explications

| Mesure | Époque 1 | Époque 10 |
|---|---|---|
| Perte d'entraînement | 0,461 | 0,005 |
| Exactitude d'entraînement | 87,5 % | 99,9 % |
| Perte de validation | 0,274 | 0,068 |
| Exactitude de validation | 92,0 % | **98,8 %** |

- Dès la 1re époque, le modèle dépasse 90 % en validation : c'est l'effet du transfert d'apprentissage, les premières couches savent déjà détecter des contours, des textures et des formes humaines.
- Vers la 5e époque, la perte et l'exactitude de validation se dégradent un peu, puis la baisse du taux d'apprentissage après la 7e époque relance l'amélioration.
- **Erreurs observées** : sur 5 images jamais vues, le *lat pulldown* est prédit *chest fly machine*. Sur la vidéo de pompes, le modèle ne prédit jamais *plank*, alors que les deux positions se ressemblent beaucoup.
- **Mon regard critique** : beaucoup d'images sont des images voisines d'une même vidéo. Si la séparation entraînement / validation se fait après un simple mélange, des quasi-doublons se retrouvent des deux côtés, et le 98,8 % est probablement trop optimiste (fuite de données). L'article ne donne pas non plus de sensibilité, de spécificité ni de matrice de confusion par classe. Je veux corriger ces deux points dans mon projet : séparer par vidéo d'origine et calculer la matrice de confusion.

### Résultats (illustrations)

*(coller ici les figures 3 et 4 de l'article : courbes d'exactitude et de perte, entraînement vs validation, sur 10 époques ; puis la figure 5 : les prédictions sur les nouvelles images)*
