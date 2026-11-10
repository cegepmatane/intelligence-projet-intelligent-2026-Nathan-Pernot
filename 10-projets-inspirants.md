# 10 projets inspirants : reconnaissance d'exercices de musculation

Recherche large (entonnoir) autour de mon idée : reconnaître automatiquement l'exercice de musculation fait sur une photo.
J'ai cherché sur GitHub, Kaggle, Hugging Face, arXiv et des blogues techniques. J'ai gardé des projets qui classent soit des **exercices**, soit des **appareils de gym**, avec des approches différentes (CNN sur images, pose + réseau récurrent, zéro-shot).

| # | Projet | Liens | Données | Technique | Résultat annoncé |
|---|--------|-------|---------|-----------|------------------|
| 1 | **Workout Recognition using CNN** (Sovit Ranjan Rath, DebuggerCafe, 2023) | [article](https://debuggercafe.com/workout-recognition-using-cnn/) | Kaggle *Workout/Exercise Images* : ~13 900 images, 22 exercices | CNN ResNet50 pré-entraîné ImageNet, réentraîné au complet (PyTorch) | 98,8 % en validation après 10 époques |
| 2 | **Fitness AI Trainer with Automatic Exercise Recognition and Counting** (Riccardo Riccio, 2024) | [GitHub](https://github.com/RiccardoRiccio/Fitness-AI-Trainer-With-Automatic-Exercise-Recognition-and-Counting) · [article arXiv](https://arxiv.org/abs/2411.11548) · [démo YouTube](https://www.youtube.com/watch?v=GPmDPB1bSmc) | Vidéos Kaggle + InfiniteRep (avatars synthétiques) + vidéos web | MediaPipe (pose) → BiLSTM sur séquences de 30 images | > 99 % en test, 4 exercices |
| 3 | **Poundcake** (Lauren Holzbauer, Insight Data Science, 2018) | [GitHub](https://github.com/Laurnh/poundcake) · [site](http://www.poundcake.fun) | Google Images (5 appareils) incrustés sur des photos d'intérieurs de gym | CNN 3 couches convolutives, Keras / TensorFlow | Testé sur images simulées, validé sur ~100 vraies photos |
| 4 | **Exercise Recognition AI** (Chris Prasanna, 2022) | [GitHub](https://github.com/chrisprasanna/Exercise_Recognition_AI) | Ses propres vidéos webcam (collecte guidée, 50 séquences par exercice) | MediaPipe BlazePose → LSTM et LSTM avec attention (Keras) | 97,8 % (LSTM) et 100 % (attention) en validation, 3 exercices (curl, press, squat) |
| 5 | **Gym Equipment Classifier** (Siddharth Khincha) | [GitHub](https://github.com/siddharthkhincha/Gym-Equipment-Classifier) | 1 472 images récupérées sur le Web, vérifiées à la main, 6 appareils | ResNet50 initialisé avec les poids ImageNet + augmentation | 89 % en test |
| 6 | **GymLens** (projet de fin d'études Bangkit) | [GitHub](https://github.com/GymLens/Machine-Learning) · [données Kaggle](https://www.kaggle.com/datasets/rifqilukmansyah381/gym-equipment-image) | Kaggle *Gym Equipment Image*, nettoyé et complété par web scraping, 12 appareils | CNN maison (64-64-128 kernels 3×3) et transfert d'apprentissage DenseNet121, `ImageDataGenerator` | Modèle intégré dans une application mobile |
| 7 | **CLIP Exercise Recognition** (Eric Ortiz) | [GitHub](https://github.com/ortizeg/clip-exercise-recognition) | Aucune donnée d'entraînement : étiquettes en texte (« a person repeating a squat ») | Zéro-shot avec le modèle CLIP d'OpenAI | Démo Streamlit, pas de mesure chiffrée |
| 8 | **WorkoutTracker** (Calimiro) | [GitHub](https://github.com/calimiro-ai/WorkoutTracker) | Vidéos annotées à la main (début de chaque répétition), 4 exercices + « aucun exercice » | MediaPipe → réseau convolutif temporel (TCN) 8 couches + attention, perte focale | Classification + comptage des répétitions |
| 9 | **MediaPipe Pose Classification** (Google) | [guide](https://chuoling.github.io/mediapipe/solutions/pose_classification.html) | Quelques centaines de photos par position (haut / bas de la pompe, du squat) | k plus proches voisins (k-NN) sur les 33 points du corps normalisés | Comptage des pompes et des squats |
| 10 | **exercise-detection** (Siddhant Uniyal, Hugging Face) | [modèle](https://huggingface.co/siddhantuniyal/exercise-detection) | Images trouvées automatiquement avec HuggingPics (recherche d'images par mot-clé) | Vision Transformer (ViT) réentraîné | Curl, pompes, développé épaules, squat |
| 11 | **RepDetect** (Shilupa) | [GitHub](https://github.com/Shilupa/RepDetect) | Caméra du téléphone en direct | MediaPipe Pose via ML Kit dans une application Android | Comptage de répétitions |

## Ce que je retiens de la recherche

Deux grandes familles :

- **Image → CNN → classe** (projets 1, 3, 5, 6, 10) : on donne directement la photo au réseau. C'est ce qu'on a fait dans les labos (MNIST, Chihuahua ou Muffin).
- **Vidéo → points du corps (pose) → réseau récurrent** (projets 2, 4, 8, 9, 11) : un premier modèle déjà entraîné (MediaPipe) transforme l'image en 33 points (x, y, z), puis un 2e réseau apprend sur ces points dans le temps. Plus précis pour compter les répétitions, mais le réseau que j'entraînerais ne verrait jamais l'image.

## Les 3 projets sélectionnés

1. **Workout Recognition using CNN (DebuggerCafe)** : **fiche longue**. C'est le plus proche de mon projet sur le plan technique : même type de données (photos d'exercices), même jeu Kaggle que je compte utiliser, et un CNN de classification d'images.
2. **Fitness AI Trainer (Riccio)** : fiche courte. L'autre approche (pose + BiLSTM), avec un article scientifique. Utile pour comparer et pour une suite possible du projet (compter les répétitions).
3. **Poundcake** : fiche courte. CNN de 3 couches en Keras, donc proche de ce qu'on a codé en classe, avec une idée d'augmentation de données intéressante (incruster l'appareil sur des fonds de gym) quand on manque de vraies photos.
