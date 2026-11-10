# FICHE - Projet INSPIRANT (fiche courte, page 1 seulement)

## RÉSUMÉ

| | |
|---|---|
| **Nom du projet** | Personal AI Trainer With Automatic Exercise Recognition and Counting |
| **URL du projet** | https://github.com/RiccardoRiccio/Fitness-AI-Trainer-With-Automatic-Exercise-Recognition-and-Counting |
| **URL 2 du projet** | Article : https://arxiv.org/abs/2411.11548 (*Real-Time Fitness Exercise Classification and Counting from Video Frames*, Riccardo Riccio, novembre 2024) |
| **URL 3 du projet** | Démo vidéo : https://www.youtube.com/watch?v=GPmDPB1bSmc |
| **Sources de données** | Kaggle : https://www.kaggle.com/datasets/riccardoriccio/real-time-exercise-recognition-dataset · Hugging Face : https://huggingface.co/datasets/RickyRiccio/Real_Time_Exercise_Recognition_Dataset (vidéos Kaggle réelles + avatars synthétiques InfiniteRep + vidéos trouvées en ligne) |

**Illustrer le projet** : *(coller ici une capture de la démo YouTube : le squelette MediaPipe dessiné sur la personne, l'exercice reconnu et le compteur de répétitions)*

### Résumer le projet

Une application Web (Streamlit) qui reconnaît en temps réel, avec la webcam ou une vidéo, l'exercice fait par l'utilisateur parmi 4 (squat, pompe, développé épaules, curl biceps), puis compte les répétitions. Elle ne donne pas l'image directement au réseau : MediaPipe, un modèle de pose déjà entraîné, extrait d'abord les points du corps (épaules, coudes, hanches, genoux…). Le programme calcule ensuite des angles entre les articulations, et un réseau **BiLSTM** (LSTM bidirectionnel) classe une séquence de 30 images de ces mesures.

Le modèle atteint plus de 99 % d'exactitude sur le test, et 95 % et 90 % sur deux jeux externes. Le comptage se fait avec des seuils d'angles (bras plié / bras tendu, etc.) une fois l'exercice reconnu. Un chatbot (GPT-3.5 via LangChain) répond aussi aux questions de mise en forme.

### Caractériser le projet (estimés)

| | |
|---|---|
| **Niveau de difficulté** | Élevé : deux modèles enchaînés (pose puis BiLSTM), données séquentielles, application temps réel |
| **Temps de la réalisation** | Plusieurs mois (projet de mémoire de maîtrise avec article) |
| **Temps d'entraînement** | Court, de l'ordre de quelques minutes : le BiLSTM apprend sur des vecteurs de mesures, pas sur des images |
