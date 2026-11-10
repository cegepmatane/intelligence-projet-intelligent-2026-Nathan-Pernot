# FICHE - Formulation de mon projet

## RÉSUMÉ

### Nom du projet

**GymVision : reconnaître l'exercice de musculation sur une photo**

### Résumer le projet

Dans une salle d'entraînement, une même personne enchaîne plusieurs exercices, et les applications de suivi (comme celle que je développe à côté, GymApp) demandent de tout noter à la main. Mon projet est de classer automatiquement une photo (ou une image de vidéo) selon l'exercice qui est fait : squat, soulevé de terre, développé couché, traction, pompe ou curl biceps. C'est une **classification d'images en 6 classes** avec un **réseau neuronal convolutif (CNN)**, dans la continuité du labo Chihuahua ou Muffin, mais avec plus de classes, plus de données et des exercices qui se ressemblent (le soulevé de terre et le squat partent tous les deux d'une position accroupie avec une barre).

Je vais comparer deux réseaux : un **CNN construit de zéro** en Keras (comme dans les labos) et un **CNN pré-entraîné** (MobileNetV2, transfert d'apprentissage), pour voir ce que le pré-entraînement apporte sur un jeu de quelques milliers d'images. Pour le test final, je vais prendre mes propres photos et vidéos à la salle, que le réseau n'aura jamais vues, et mesurer la sensibilité, la spécificité et la matrice de confusion par exercice. Si le temps le permet, une 2e étape ajoutera des classes plus difficiles (soulevé de terre roumain, développé incliné), comme les jeux à difficulté croissante du projet ReCAPP.

### Illustrer le projet

![Pipeline prévu de GymVision](../images/gymvision-pipeline.png)

---

*Section technique : mes intentions, qui peuvent changer.*

## DONNÉES

### Source des données

- **Jeu principal** : Kaggle *Workout/Exercise Images* (Hasyim Abdillah), licence CC BY-NC-SA 4.0 (usage non commercial, ce qui convient à un projet scolaire), 867 Mo : https://www.kaggle.com/datasets/hasyimabdillah/workoutexercises-images
  - 22 exercices, 500 à 900 images JPEG par exercice, en partie filmées par l'auteur, en partie tirées de YouTube et Google Images.
  - Je garde **6 classes** avec un script : `squat`, `deadlift`, `bench press`, `pull up`, `push up`, `barbell biceps curl`, soit environ 3 500 à 4 000 images avant augmentation.
- **Jeu vidéo associé** (même auteur) : https://www.kaggle.com/datasets/hasyimabdillah/workoutfitness-video. Il me servira à séparer entraînement / validation **par vidéo** : les images d'une même vidéo se ressemblent presque toutes, et les mettre des deux côtés gonflerait l'exactitude (le défaut que j'ai relevé dans le projet DebuggerCafe).
- **Mes propres échantillons** : des photos et de courtes vidéos prises à ma salle (moi et des amis qui acceptent), pour le jeu de test final seulement. Elles ne servent pas à l'entraînement : c'est la vraie mesure de généralisation.
- **Source de secours** : le miroir Hugging Face du même jeu (https://huggingface.co/datasets/averrous/workout), téléchargeable sans compte Kaggle.

### Préparation

| Étape | Format informatique | Format mathématique | Outil |
|---|---|---|---|
| Image d'origine | JPEG RGB, 480 × 360 (images de vidéo) ou taille variable (Web) | tableau 360 × 480 × 3, `uint8` 0 à 255 | `PIL.Image.open` |
| Sélection | 6 dossiers `<classe>/` | étiquette = indice du dossier (0 à 5) | script Python (`shutil`, `pathlib`) |
| Redimensionnement | 128 × 128 (CNN de zéro) ou 160 × 160 (MobileNetV2) | `(128, 128, 3)` | `tf.keras.utils.image_dataset_from_directory` |
| Normalisation | `float32` | ÷ 255 → [0, 1] (CNN de zéro) ; `preprocess_input` → [−1, 1] (MobileNetV2) | `layers.Rescaling`, `mobilenet_v2.preprocess_input` |
| Lot | `tf.data.Dataset` | `(32, 128, 128, 3)` et étiquettes `(32,)` | `.batch(32).prefetch()` |

**Augmentation des données** (ensemble d'entraînement seulement) : retournement horizontal (un squat vu de gauche ou de droite reste un squat), petite rotation (±10°), zoom (±15 %), luminosité et contraste (les salles sont souvent mal éclairées). **Pas** de retournement vertical : une personne à l'envers n'existe pas dans les vraies données. Objectif : au moins 1 000 images par classe après augmentation, donc 6 000 images et plus, générées par script et sauvegardées sur disque pour pouvoir les montrer.

**Annotations** : pas de boîtes ni de points, l'étiquette est le nom du dossier. Un fichier `etiquettes.csv` (chemin de l'image, classe, vidéo d'origine) servira à faire la séparation par vidéo.

## ALGORITHME INTELLIGENT

### Technologie d'entraînement

**Langages, librairies et run-time utilisés**

- **Entraînement** : Python 3, TensorFlow 2 / Keras 3, dans **Google Colab avec GPU T4** (mon portable n'a pas de GPU NVIDIA). Notebook public, lié dans le README.
- **Préparation** : NumPy, PIL, OpenCV (extraire les images des vidéos), `tf.keras.layers.Random*` pour l'augmentation.
- **Mesures et graphiques** : Matplotlib (courbes de perte et d'exactitude, cartes d'activation), scikit-learn (`confusion_matrix`, `classification_report` pour la sensibilité et la spécificité).
- **Utilisation (démo)** : Python avec Gradio dans Colab (envoyer une photo ou utiliser la webcam), OpenCV pour écrire la classe prédite sur une vidéo.
- **Versionnage** : GitHub (code, scripts de préparation, modèles `.keras` sauvegardés, fiches).

**Algorithme utilisé et type**

- **Réseau neuronal convolutif (CNN)**, apprentissage supervisé, classification multiclasse (6 classes, softmax).
- Rétropropagation du gradient avec l'optimiseur **Adam**, perte **entropie croisée catégorielle** (`sparse_categorical_crossentropy`).
- **Deux versions comparées** : (A) CNN construit de zéro ; (B) transfert d'apprentissage avec MobileNetV2 pré-entraîné sur ImageNet.

### Structure et paramètres

**Modèle A : CNN de zéro (entrée 128 × 128 × 3)**

```python
modele_a = models.Sequential([
    layers.Input(shape=(128, 128, 3)),
    layers.Rescaling(1 / 255),
    layers.Conv2D(32, (3, 3), activation="relu"),  layers.MaxPooling2D((2, 2)),
    layers.Conv2D(64, (3, 3), activation="relu"),  layers.MaxPooling2D((2, 2)),
    layers.Conv2D(128, (3, 3), activation="relu"), layers.MaxPooling2D((2, 2)),
    layers.GlobalAveragePooling2D(),
    layers.Dropout(0.3),
    layers.Dense(128, activation="relu"),
    layers.Dense(6, activation="softmax"),
])
```

**Modèle B : MobileNetV2 (entrée 160 × 160 × 3)**

- Base `MobileNetV2(include_top=False, weights="imagenet")` **gelée** au début, puis GlobalAveragePooling2D → Dropout(0.2) → Dense(6, softmax).
- 2e phase : dégeler les ~30 dernières couches et réentraîner avec un petit taux d'apprentissage (fine-tuning).

**Hyperparamètres prévus**

- Lots de 32 images, 20 à 30 époques avec `EarlyStopping` (patience 5, sur la perte de validation).
- Taux d'apprentissage : 0,001 (modèle A et tête du modèle B), 0,00001 pour le fine-tuning.
- Séparation : environ 70 % entraînement / 15 % validation / 15 % test, par vidéo d'origine ; mes photos de salle en test supplémentaire.
- Graine aléatoire fixe (`tf.keras.utils.set_random_seed`) pour pouvoir refaire les essais.

## VISUALISATION

### Technologies de visualisation

- **Graphiques d'apprentissage** (Matplotlib) : perte et exactitude, entraînement vs validation, côte à côte, pour les deux modèles.
- **Matrice de confusion** 6 × 6 (scikit-learn) : voir quels exercices se confondent (je m'attends à squat ↔ soulevé de terre, pompe ↔ développé couché à cause de la position des bras).
- **Cartes d'activation** de la 1re couche convolutive sur une de mes photos, comme dans le labo convolutif, pour voir ce que le réseau détecte (barre, bras, jambes).
- **Démo** : une petite interface Gradio où on envoie une photo et qui affiche l'exercice avec un graphique en barres des 6 probabilités, puis une vidéo de moi à la salle avec l'exercice prédit écrit sur chaque image.
- **Piste bonus (à confirmer selon le matériel)** : afficher l'exercice reconnu sur un petit écran LCD branché à un microcontrôleur (bonus AFFICHAGE).

### Exemple

*(coller ici la figure 1 de l'article DebuggerCafe : le GIF où le nom de l'exercice est écrit sur la vidéo, c'est le rendu que je vise pour la démo)*
