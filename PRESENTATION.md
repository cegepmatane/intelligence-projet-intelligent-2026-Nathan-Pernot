# Préparation de la présentation - Siège Évolutif

Aide-mémoire pour la démo du **jeudi 17 décembre (12 h 30 à 15 h 15)**. La note porte sur l'IA, pas sur le jeu : ce document résume ce qu'il faut savoir expliquer et défendre. Tous les chiffres viennent des fiches 2, 3 et 4 (`document/`).

---

## 1. Le projet en 30 secondes

> Siège Évolutif est un tower defense fait de zéro dans Unity en C#. Les attaquants sont l'IA : chaque vague est une **génération d'un algorithme génétique** codé à la main. Chaque attaquant porte un **génome** (sa répartition de budget entre vie, vitesse, armure et résistance, plus sa route). Ceux qui vont le plus loin dans la défense se reproduisent, et la vague suivante s'adapte à la stratégie du joueur.

- **Catégorie** : comportement intelligent, voie **univers de simulation** (pas de banque de données : chaque vague produit ses propres données).
- **Technos** : Unity 6.3 (6000.3.27f1), C#, Physics2D (Box2D), Python (pandas / matplotlib) pour l'analyse des CSV.
- **Aucune bibliothèque d'IA** : sélection, croisement et mutation sont codés dans `Evolution.cs` (97 lignes).

---

## 2. Architecture

### Ce qui compte pour l'IA (à connaître par cœur)

| Fichier | Rôle dans l'IA |
|---|---|
| `Genome.cs` | **L'individu.** 4 gènes réels `budget[4]` (vie, vitesse, armure, résistance), somme = 1, + `route` ∈ {0, 1, 2} + `fitness`. `Aleatoire()` et `Normaliser()`. |
| `Evolution.cs` | **L'algorithme génétique.** `NouvelleGeneration()` : tri, élitisme, tournoi, croisement, mutation. |
| `Fitness.cs` | **La fonction objectif** : `progression + 1 × arrivé + 0,5 × dégâtsBase / 200`. |
| `ReglagesAttaquant.cs` | **Génotype → phénotype.** `Convertir()` transforme les gènes en vie, vitesse, armure, résistance. |
| `GestionnaireDeVagues.cs` | **L'évaluation.** Une vague = une génération : fait apparaître les 20 attaquants, attend la fin, calcule la fitness, écrit le CSV, demande la génération suivante. |
| `JournalCsv.cs` | **Les données.** Une ligne par attaquant (21 colonnes) et une ligne par génération (16 colonnes). |
| `Jeu.cs` | Chef d'orchestre : graine, mode, défense, options en ligne de commande (`-entrainement`, `-aleatoire`, `-champion`, `-changerDefense`...). |

### L'univers (l'« environnement » de l'IA)

| Fichier | Rôle |
|---|---|
| `Carte.cs` | Grille 24 × 14, 3 routes fixes : Centre 23 cases, Sud 31, Nord 39. |
| `Attaquant.cs` | Suit les points de passage de sa route, subit les tours, note ses mesures (`ResultatAttaquant`). |
| `Tour.cs`, `ReglagesTour.cs` | 3 tours. Arbalète : 8 dégâts × 2,5 tirs/s. Canon : 30 dégâts, zone, perce 70 % de l'armure. Givre : ralentit de 65 %. Une tour vise l'attaquant **le plus avancé**. |
| `Defenses.cs` | 6 défenses préparées pour l'entraînement : `arbaletes`, `canons`, `givre`, `mixte`, `centre`, `forte`. |
| `BaseJoueur.cs`, `Formes.cs` | Base du joueur, formes générées par code. |

### Le flux d'une génération

```
Random.InitState(graine)
        │
        ▼
20 génomes au hasard ──► VAGUE (Unity, pas fixe 0,02 s)
        ▲                  apparition mélangée (Fisher-Yates)
        │                  tours tirent, attaquants avancent
        │                        │
        │                        ▼
        │                fitness de chaque attaquant ──► CSV
        │                        │
        │                        ▼
        └──── Evolution.NouvelleGeneration()
               tri ► élitisme 2 ► tournoi k=3 ► croisement 0,8 ► mutation 0,15
```

Analyse hors du jeu : `analyse/pression_selection.py` (étape 2), `analyse/courbes_apprentissage.py` (étape 3), `analyse/tests_etape4.py` (étape 4). Données brutes dans `resultats/`.

---

## 3. Plan de la présentation (ordre imposé par l'énoncé)

### 1) Les données

- Pas de banque de données : en simulation, **les données sont produites par l'univers**. Une vague = 20 lignes de CSV (gènes, distance, arrivé, dégâts reçus par type de tour, temps ralenti, fitness).
- **Taille** : 200 générations × 20 attaquants = **4 000 attaquants par entraînement**. Étape 3 : 5 défenses × 2 (AG et hasard). Étape 4 : 3 graines × 2, plus les tests du champion.
- **Ce qui est aléatoire** : population de départ, ordre d'apparition, délai entre apparitions, ± 10 % de dégâts par tir, opérateurs génétiques. Tout passe par `UnityEngine.Random` (Xorshift128) avec une **graine** : même graine = CSV identique octet par octet, même à une vitesse ×10 ou ×50.
- **Transformation importante** (étape 2) : mesure de la **pression de sélection** avant d'avoir l'AG, avec 600 attaquants au hasard par défense. L'armure en pourcentage n'était jamais favorisée, donc je l'ai changée en **armure fixe** (points retirés à chaque coup). Après correction, les survivants contre les arbalètes ont plus d'armure (0,28 contre 0,23 chez les tués).

### 2) L'entraînement (montrer le code, puis lancer)

- Ouvrir `Evolution.cs` et suivre `NouvelleGeneration()` de haut en bas (voir section 4).
- Lancer un entraînement court sans fenêtre :
  ```bash
  SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -batchmode -nographics -entrainement \
      -graine 7 -generations 30 -defense centre -vitesse 50
  ```
- Montrer une courbe déjà produite : `images/etape3/courbes-centre.png` (AG contre hasard).

### 3) Le résultat de l'apprentissage (la démo)

```bash
SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -entrainement -graine 15 -defense arbaletes \
    -changerDefense 8 centre -generations 20 -vitesse 4
```

Ce qu'on voit et ce qu'il faut dire :
1. **Vagues 1 à 8, contre les arbalètes** : la population apprend vite, environ **95 %** arrivent à la base.
2. **Génération 8 : la défense passe à « centre »** (3 tours gardent la sortie). L'arrivée tombe à environ **10 %** : la stratégie apprise ne marche plus.
3. **Vers la vague 13** : l'AG s'est adapté, environ **90 %** arrivent, **par le Sud**. C'est exactement la promesse du jeu : la vague s'adapte à la stratégie du joueur.

Pendant la démo, montrer le panneau de droite : les gènes du meilleur attaquant, la moyenne de la vague, la part des routes, la courbe de fitness en direct. Couleurs : rouge = vie, vert = vitesse, gris = armure, bleu = résistance.

Graine 15 retenue parmi 40 graines testées pour avoir une démo lisible. Si on te le demande, dis-le franchement : c'est un choix pour la démo, pas un résultat moyen. Les résultats moyens sont en section 5.

### 4) Une difficulté et une amélioration

Prendre **une** des difficultés de la section 6. Le meilleur choix est la **convergence vers « tout en vie »**, car elle a été corrigée (défense « forte ») et mesurée. En deuxième choix : la **fitness bruitée** (essai avec P = 40).

### 5) Résumé

But : des attaquants qui s'adaptent à la défense du joueur. Catégorie : comportement intelligent en univers de simulation. Technos : Unity, C#, AG codé à la main, Python pour l'analyse. Résultat clé : sur « forte », le hasard n'arrive jamais (0 %) ; l'AG arrive à 14 % en moyenne et fait 2,2 fois mieux que le hasard en fitness.

---

## 4. Les choix d'IA et pourquoi (le cœur de l'évaluation)

### Pourquoi un algorithme génétique ?

- **Pas de données étiquetées** : on ne sait pas d'avance quel est le bon attaquant. On sait seulement mesurer à quel point il réussit. C'est le cas typique de l'optimisation par évolution.
- **La fitness n'est pas dérivable** : elle sort d'une simulation physique (tirs, zones, ralentissements). Pas de gradient possible, donc pas de descente de gradient.
- **Le génome est petit** (4 réels + 1 entier) : un AG le parcourt très bien avec 20 individus.
- **Le cycle du jeu colle à l'algorithme** : une vague = une génération. Le joueur voit l'évolution.
- **Résultat interprétable** : on peut lire le génome champion (« 68 % vie, route Nord ») et l'expliquer. Un réseau de neurones ne le permettrait pas.

**Pourquoi pas l'apprentissage par renforcement (ML-Agents) ?** Les attaquants ne prennent aucune décision en cours de route : toute leur stratégie est fixée à l'apparition. Le RL sert à apprendre une suite de décisions avec une récompense à chaque pas, ce qui n'existe pas ici. Il demanderait aussi beaucoup plus de calcul.

**Pourquoi pas NEAT (projet inspirant n° 3) ?** NEAT fait évoluer un réseau de neurones qui lit des capteurs. Nos attaquants n'ont pas de capteurs. Un réseau ajouterait de la complexité sans rien apporter à un problème de 5 paramètres.

### La représentation du génome

- **Budget normalisé (somme = 1)** : sans cette contrainte, l'AG mettrait tous les gènes au maximum. Le budget force un **compromis** : plus de vie veut dire moins de vitesse. Mathématiquement, le génome est un point du simplexe Δ³.
- **La route dans le génome** : le choix de chemin fait partie de la stratégie, et c'est ce que l'AG apprend le plus vite.
- **Génotype séparé du phénotype** : `ReglagesAttaquant.Convertir()` transforme les gènes en caractéristiques. On peut équilibrer le jeu (fichiers `.asset`) sans toucher à l'AG.
  - vie = 40 + 160 × g_vie (40 à 200)
  - vitesse = 1 + 3 × g_vitesse (1 à 4 cases/s)
  - armure = 10 × g_armure points retirés par coup (minimum 15 % du coup)
  - résistance = 0,7 × g_résistance (part du ralentissement bloquée)

### La fonction de fitness

```
fitness = progression + 1 × (atteint la base) + 0,5 × dégâtsBase / 200        (0 à 2,5)
```

| Terme | Pourquoi |
|---|---|
| `progression` (0 à 1) | Donne un signal **même aux attaquants qui meurent** : un attaquant mort à 80 % vaut mieux qu'un mort à 10 %. Sans ce terme, au début presque tout le monde aurait 0 et l'AG serait aveugle. Divisé par la longueur de la route pour ne pas favoriser les longues routes. |
| `+1` si arrivé | Un **saut** qui récompense le vrai objectif : franchir la défense. Un arrivé (≥ 2) bat toujours un mort (≤ 1). |
| `0,5 × dégâts / 200` | Départage les arrivés : arriver en bonne santé fait plus mal à la base. Poids faible (0,5 au plus) pour rester secondaire. |

Effet de bord à connaître : c'est ce dernier terme qui a poussé vers « tout en vie » contre les défenses faibles (section 6).

### Les opérateurs et leurs réglages

| Opérateur | Réglage | Pourquoi ce choix |
|---|---|---|
| Population | P = 20 | Une vague de 20 attaquants reste lisible à l'écran et une génération dure peu. Testé à P = 40 : meilleur (voir section 6). |
| Élitisme | 2 | Les 2 meilleurs passent tels quels : la meilleure solution ne se perd jamais. Seulement 2 pour ne pas figer la population. |
| Sélection | Tournoi, k = 3, avec remise | Simple, pas besoin de normaliser la fitness (contrairement à la roulette). k règle la pression : avec k = 3 sur 20, le meilleur gagne environ 14 % des tournois, ce qui laisse une chance aux autres. |
| Croisement | Uniforme, probabilité 0,8 | Chaque gène vient d'un parent à 50/50. Les gènes n'ont pas d'ordre logique, donc un croisement à un point n'aurait pas de sens. Puis renormalisation (la somme n'est plus 1). 20 % des enfants sont des copies du père. |
| Mutation | Gaussienne, 15 % par gène, σ = 0,1 | Petits pas autour du parent : exploration locale. Bruit tiré par **Box-Muller** (codé à la main). Puis coupe à 0 et renormalisation. |
| Mutation de route | 5 % | Change toujours vers une **autre** route. Garde de l'exploration sur le choix du chemin. |

### Les choix qui garantissent une mesure honnête

- **Témoin au hasard** (`-aleatoire`) : même graine, même univers, mais une population tirée au hasard à chaque vague. Sans témoin, on ne peut pas prouver que l'AG apprend.
- **Déterminisme** : graine fixée et tout au pas fixe de la physique. Les résultats sont reproductibles, et accélérer le temps ne change rien.
- **Contre la « triche »** : budget normalisé, gènes négatifs coupés à 0, déplacement par points de passage (impossible de traverser un mur), progression bornée à 1.
- **Base invincible en entraînement** : chaque génération est jugée contre la même défense, donc l'environnement ne change pas pendant l'apprentissage.
- **Validation séparée** : le champion a été choisi sur une graine de validation (99) et testé sur une graine jamais vue (2026), comme un découpage entraînement / validation / test.

---

## 5. Les chiffres à retenir

**Étape 3, graine 7, 200 générations, fitness moyenne (AG en fin d'entraînement contre hasard)**

| Défense | AG | Hasard | Arrivée AG / hasard |
|---|---|---|---|
| centre | 2,03 | 0,85 | 91 % / 9 % |
| canons | 2,01 | 0,70 | 86 % / 12 % |
| mixte | 2,14 | 1,28 | 93 % / 48 % |

Contre « centre », l'AG abandonne la route du centre pour le Sud et garde un mélange vie + vitesse (0,57 / 0,41).

**Étape 4, défense « forte », 3 graines (sensibilité)**

- Hasard : **0 %** d'arrivée (0 sur 600).
- AG : fitness moyenne 0,31 → 0,84 (× 2,7), arrivée 0 % → **14 %** en moyenne (12, 14 et 16 % selon la graine).
- Fin d'entraînement : AG 0,84 contre hasard 0,38, soit **2,2 fois mieux**.
- Deux solutions différentes selon la graine : **Sud + vitesse** (graines 7 et 11) ou **Nord + vie et armure** (graine 23). Ce sont deux optimums locaux de qualité proche.

**Étape 4, robustesse du champion** (0,681 vie / 0,166 vitesse / 0,146 armure / 0,007 résistance, route Nord)

| Scénario (graine 2026, jamais vue) | Arrivée |
|---|---|
| forte | 25 % (validation : 30 %) |
| forte, tours × 1,25 | 4 % |
| centre (jamais vue) | 12 % (un génome « tout en vie » : 88 %) |

Lecture : robuste à une nouvelle graine, mais **spécialisé** sur sa défense d'entraînement. C'est du surapprentissage.

---

## 6. Difficultés et améliorations

| Difficulté | Ce qu'on a observé | Cause | Ce qui a été fait ou proposé |
|---|---|---|---|
| **Convergence vers « tout en vie »** | Étape 3 : 97 % de vie contre 4 défenses sur 5, après 20 générations | Défenses trop faibles (86 à 98 % d'arrivée) : la fitness ne départageait plus que par la vie restante | **Fait** : défense « forte » (passages obligés). La population garde un vrai compromis entre les gènes. |
| **Plateau, fitness bruitée** | Sur « forte », plafond à environ 0,8 dès la génération 40 | Chaque génome n'est évalué qu'**une fois**, mais une vague contient du hasard. Un élite peut avoir eu de la chance (2,1 une fois, 0,9 en moyenne). | **Testé** : P = 40 donne 0,97 et 19 % (contre 0,81 et 12 %). Mutation 0,3 n'aide pas (0,78). **Proposé** : évaluer sur 2 ou 3 vagues, réévaluer les élites. |
| **Surapprentissage** | Champion de « forte » : 25 % sur « forte », 12 % sur « centre » | Une seule défense fixe = une seule « donnée » d'entraînement | **Proposé** : rotation des défenses pendant l'entraînement, fitness mesurée sur plusieurs défenses. |
| **Sécurité du nombre** | Un attaquant arrive sans recevoir un seul coup | Une tour vise le plus avancé : ceux de derrière sont protégés. La fitness dépend des autres génomes de la vague. | **Proposé** : ciblage moins prévisible, ou fitness qui tient compte de l'effet de groupe. |
| **Armure inutile** (étape 2) | Armure en % jamais favorisée | Mettre du budget en vie donnait environ 2 fois plus de « vie effective » | **Fait** : armure fixe. Mesurée ensuite avec la pression de sélection. |

**Prochaine étape d'IA** : la **co-évolution**, avec un second AG qui place les tours contre les attaquants.

---

## 7. Questions probables et réponses courtes

**Qu'est-ce qui apprend, exactement ?**
La population. Aucun attaquant n'apprend pendant sa vie. Ce sont les gènes qui changent d'une génération à l'autre. À la fin, le génome champion est fixe.

**Qu'est-ce qui varie et qu'est-ce qui est fixe ?**
Les gènes varient. La conversion génome → attaquant, la formule de fitness, la carte et les tours restent fixes.

**Comment prouves-tu que l'IA apprend vraiment ?**
Par le témoin au hasard, dans le même univers avec la même graine. Sur « forte », le hasard fait 0 % d'arrivée et l'AG 14 %. La génération 1 est identique pour les deux, donc l'écart vient seulement de la sélection.

**Pourquoi le tournoi et pas la roulette ?**
La roulette dépend de l'échelle de la fitness : si tout le monde est proche de 2, tout le monde a presque la même chance. Le tournoi ne dépend que du classement, et k règle la pression directement.

**Pourquoi renormaliser après le croisement ?**
Les gènes viennent de deux parents différents, donc leur somme n'est plus 1. Sans renormalisation, un enfant pourrait avoir plus de budget que ses parents.

**Pourquoi la mutation gaussienne ?**
Elle fait surtout de petits changements et parfois de grands. C'est adapté à des gènes réels. Box-Muller transforme deux nombres uniformes en un nombre de loi normale.

**Pourquoi l'élitisme ?**
Sans élitisme, le meilleur génome peut disparaître par malchance au tournoi ou à la mutation. La meilleure fitness pourrait redescendre.

**Pourquoi seulement 20 individus ?**
C'est la taille d'une vague jouable et lisible. C'est aussi une limite mesurée : P = 40 fait mieux. Dans le jeu, on garderait 20 pour la lisibilité.

**Pourquoi la fitness max est-elle plus haute que le taux d'arrivée ne le laisse croire ?**
La fitness max est celle du meilleur attaquant d'une seule vague, et une vague contient du hasard. Rejoué 10 fois, ce même génome fait moins. C'est pour ça que le champion a été choisi sur une graine de validation.

**Ton IA « triche »-t-elle ?**
Non. Le budget est borné, le déplacement suit les points de passage, tout est au pas fixe. Par contre, elle **exploite** les faiblesses de l'univers (sécurité du nombre, défense sans tours sur une route). Ce n'est pas un bug : c'est ce qu'un AG fait.

**Où sont les « données » de ton projet ?**
Elles sont générées par la simulation : les CSV dans `resultats/`, une ligne par attaquant et une par génération.

**Qu'est-ce que la sensibilité et la spécificité dans ton cas ?**
Sensibilité : la capacité de la population à atteindre l'objectif, mesurée par la progression de la fitness et du taux d'arrivée par rapport au hasard. Spécificité : la robustesse du champion dans un univers qu'il n'a jamais vu (nouvelle graine, tours plus fortes, autre défense).

---

## 8. Vocabulaire

| Terme | Dans le projet |
|---|---|
| Individu / génome | Un attaquant : 4 gènes de budget + 1 route |
| Gène | Une part du budget (vie, vitesse, armure, résistance) ou la route |
| Population | Les 20 attaquants d'une vague |
| Génération | Une vague |
| Fitness | Score de 0 à 2,5 (`Fitness.cs`) |
| Phénotype | Les caractéristiques en jeu (vie 75,8, vitesse 1,92...) issues des gènes |
| Pression de sélection | À quel point l'univers favorise certains gènes (mesurée à l'étape 2) |
| Élitisme | Garder les meilleurs sans modification |
| Convergence prématurée | La population se ressemble trop tôt et reste dans un optimum local |
| Optimum local | Une bonne solution qui n'est pas forcément la meilleure (Sud + vitesse ou Nord + vie) |
| Surapprentissage | Le champion est bon sur sa défense d'entraînement, mauvais ailleurs |
| Témoin | Population au hasard, sans évolution (`-aleatoire`) |
| Graine | Le nombre qui fixe tous les tirages aléatoires |

---

## 9. Avant de passer

- [ ] Le build Linux se lance et la commande de démo fonctionne sur la machine de la présentation.
- [ ] Les images `images/etape3/courbes-centre.png` et `images/etape4-mesures.png` sont prêtes à montrer.
- [ ] `Evolution.cs` est ouvert dans l'éditeur.
- [ ] **Plan B** si la démo plante : montrer les courbes et la capture `images/etape4-generation151.png`, puis lire les chiffres de la section 5.
- [ ] Après la démo : cocher « Démo en classe » dans le `README.md`.
