# FICHE 4 - Test

**Projet** : Siège Évolutif, un tower defense où les attaquants évoluent (Unity 6.3, C#)
**Voie** : univers de simulation, algorithme génétique codé à la main

Tous les chiffres viennent des CSV de `resultats/etape4/`. Ils sont recalculés par `python3 analyse/tests_etape4.py resultats/etape4 images/etape4-mesures.svg`.

**Changements de l'étape 4 pour pouvoir tester**

- Nouvelle défense **« forte »** : la défense « mixte » plus 5 tours aux **passages obligés**. L'entrée (x de 0 à 2) et la sortie (x de 21 à 23) sont communes aux 3 routes. À l'étape 3, l'AG gagnait trop facilement : 86 à 98 % d'arrivée, en mettant tout dans la vie. Avec « forte », une population au hasard n'arrive jamais : 0 % sur 600 attaquants.
- Option **`-champion vie,vitesse,armure,resistance,route`** : rejoue un génome fixe, 20 copies par vague, sans évolution. C'est le test du génome champion.
- Option **`-degatsTours 1.25`** : toutes les tours font 25 % de dégâts en plus (univers modifié).
- Options **`-population 40`** et **`-mutation 0.3`** : essais de réglage de l'AG.
- Option **`-captureGeneration 151`** : capture d'écran pendant une vague avancée.

---

## MESURES de QUALITÉ

### SENSIBILITÉ (progression du fitness en évolution)

**Le concept**

En classification, la sensibilité mesure la part des vrais positifs que le modèle détecte. Dans notre algorithme génétique, l'équivalent est la capacité de la population à **atteindre l'objectif** : traverser la défense et frapper la base. On regarde si la fitness et le taux d'arrivée montent de génération en génération, au-dessus d'une population tirée au hasard qui n'apprend rien.

**La formule**

Fitness d'un attaquant (`Fitness.cs`) :
```
fitness = progression + 1 × (atteint la base) + 0,5 × degatsBase / 200        (de 0 à 2,5)
```
- progression = distance parcourue / longueur de sa route (0 à 1)
- degatsBase = vie restante à l'arrivée (200 = vie maximale possible)

Mesures par génération : la fitness moyenne des 20 attaquants, la fitness max, et le taux d'arrivée (arrivés / 20). On fait la moyenne de 10 générations autour de chaque point, car une vague contient du hasard (± 10 % de dégâts, ordre d'apparition).

**Gain de fitness** = fitness moyenne à la fin / fitness moyenne à la génération 1.

**Résultats** : défense « forte », P = 20, 200 générations, 3 graines.

| Essai | Fitness moyenne (gén. 1 → gén. 95-104 → gén. 191-200) | Fitness max (mêmes générations) | Gain de fitness / taux d'arrivée |
|---|---|---|---|
| 1er essai (graine 7) | 0.254 → 0.707 → 0.812 | 0.543 → 1.946 → 1.984 | × 3.2 / 0 % → 12 % |
| 2ème essai (graine 11) | 0.375 → 0.797 → 0.842 | 0.883 → 1.977 → 1.960 | × 2.2 / 0 % → 14 % |
| 3ème essai (graine 23) | 0.294 → 0.869 → 0.862 | 0.565 → 2.091 → 2.144 | × 2.9 / 0 % → 16 % |
| Total - Moyenne | 0.308 → 0.791 → 0.839 | 0.664 → 2.005 → 2.029 | × 2.7 / 0 % → 14 % |

Témoin au hasard, mêmes graines, générations 191-200 : fitness moyenne 0.352, 0.385 et 0.396 (moyenne 0.378), et 0 à 2 % d'arrivée. L'AG fait donc **2,2 fois mieux que le hasard** à la fin. La génération 1 est identique pour l'AG et le hasard, car même graine veut dire même population de départ.

Ce qui a été appris (moyenne des générations 191-200). La population part d'un budget égal (environ 0,25 partout) et arrive à **deux solutions différentes** selon la graine :

| Graine | Vie / vitesse / armure / résistance | Route |
|---|---|---|
| 7 | 0.35 / 0.54 / 0.09 / 0.03 | Sud (95 %) |
| 11 | 0.44 / 0.42 / 0.07 / 0.07 | Sud (94 %) |
| 23 | 0.69 / 0.14 / 0.14 / 0.03 | Nord (92 %) |

- Sur la route Sud (moyenne), il faut de la vitesse pour traverser les passages obligés.
- Sur la route Nord (longue, avec peu de tours au milieu), il faut plus de vie et d'armure.

Ce sont deux optimums locaux de qualité proche.

### SPÉCIFICITÉ (robustesse sur univers modifié)

**Le concept**

La spécificité mesure la capacité à ne pas se tromper, c'est-à-dire éviter les fausses alarmes. Pour un algorithme génétique, on teste si le **génome champion** a appris une vraie stratégie, ou s'il a seulement « mémorisé » sa défense d'entraînement. On le rejoue dans des conditions qu'il n'a jamais vues : nouvelle graine, tours plus fortes, autres défenses.

**La formule**
```
Robustesse = attaquants arrivés (succès) / attaquants envoyés          (VN / (VN + FP))
```
- VN = attaquant qui franchit la défense et arrive à la base
- FP = attaquant tué en route (erreur)

**Choix du champion (validation)** : les 12 meilleurs génomes des 20 dernières générations (3 graines) ont été rejoués 10 vagues chacun sur une graine de validation (99). Le meilleur fait 30 % d'arrivée : **0.681 vie / 0.166 vitesse / 0.146 armure / 0.007 résistance, route Nord**. Les 11 autres font entre 18 et 25 %. Leur meilleure fitness pendant l'entraînement (plus de 2,0) était donc en partie de la chance.

**Résultats** : 10 vagues de 20 copies (200 attaquants) par essai, graine 2026 (jamais vue).

| Essai - scénario | VN : arrivés | FP : tués | Robustesse |
|---|---|---|---|
| 1er essai : « forte », nouvelle graine | 50 | 150 | 25 % (validation : 30 %) |
| 2ème essai : « forte », tours × 1,25 | 8 | 192 | 4 % |
| 3ème essai : défense « centre » (jamais vue) | 25 | 175 | 12 % |
| Total - Moyenne | 83 | 517 | 14 % |

Pour comparer, sur les mêmes scénarios :

| Scénario | Champion AG (forte) | « Tout en vie » (champion de l'étape 3) | Population au hasard |
|---|---|---|---|
| forte | **25 %** | 0 % | 0 % |
| forte, tours × 1,25 | **4 %** | 0 % | 0 % |
| centre | 12 % | **88 %** | 8 % |
| canons | 74 % | **88 %** | 12 % |
| mixte / arbalètes / givre | 95 / 95 / 100 % | 95 / 95 / 100 % | 46 / 56 / 91 % |

**Lecture** : le champion est robuste à une nouvelle graine, avec 25 % contre 30 % en validation. Il fait mieux que le hasard partout (de peu contre « centre » : 12 % contre 8 %). Mais il est **spécialisé** : il a appris à contourner « forte » par la longue route Nord, avec 149 de vie au lieu de 200. Contre « centre », dont 3 tours gardent la sortie commune aux 3 routes, cette stratégie échoue (12 %). Il y meurt à 93 % du parcours en moyenne, alors que le génome « tout en vie » de l'étape 3 passe (88 %). C'est du surapprentissage à la défense d'entraînement.

### MATRICE DE CONFUSION (matrice Situation / Résultat)

Lignes = situations (défenses rencontrées) ; colonnes = résultat du champion AG, sur 200 attaquants par ligne (graine 2026).

| Situation \ Résultat | Arrivé à la base (succès) | Tué (échec) | Progression moyenne des tués | Dégâts reçus moyens (arbalète / canon / givre) |
|---|---|---|---|---|
| forte (entraînement) | 50 | 150 | 0.60 | 41 / 93 / 4 |
| forte, tours × 1,25 | 8 | 192 | 0.50 | 42 / 100 / 5 |
| mixte | 190 | 10 | 0.61 | 13 / 43 / 4 |
| centre | 25 | 175 | 0.93 | 21 / 126 / 0 |
| canons | 149 | 51 | 0.65 | 0 / 114 / 0 |
| arbalètes | 190 | 10 | 0.65 | 41 / 0 / 0 |
| givre | 200 | 0 | - | 26 / 0 / 6 |

**Bonne ou mauvaise matrice ?** Elle est bonne contre les défenses sans gros dégâts (arbalètes, givre, mixte) : 95 à 100 % de succès. Elle est mauvaise contre les défenses à **canons** : forte, forte × 1,25 et centre. Les erreurs se concentrent toutes là où les canons font la majorité des dégâts (93 à 126 dégâts reçus en moyenne, sur environ 149 de vie).

**Cause probable**

1. Le canon fait de gros coups (30) avec un percement de 70 % : l'armure du champion (1,5 point) ne sert presque à rien contre lui. Seule la vie compte.
2. Le champion a échangé de la vie (149 au lieu de 200) contre de la vitesse, pour traverser vite les passages obligés de « forte ». Contre « centre », 3 tours gardent la sortie commune à toutes les routes. Il y meurt à 93 % du parcours, faute de vie.
3. Il a été entraîné contre **une seule** défense. Il n'a jamais vu de situation où la vie compte plus que la vitesse.

---

## ÉLÉMENTS VISUELS

**1. La population en action** (génération 151, défense « forte », entraînement accéléré) :

![Génération 151 contre la défense « forte »](../images/etape4-generation151.png)

*Les attaquants sont colorés selon leur gène dominant : rouge vie, vert vitesse. Les traits montrent les tirs des tours. À droite : les gènes du meilleur attaquant, la moyenne de la vague, les routes et la courbe de fitness, tracée en direct par le jeu (IMGUI).*

**2. Courbes de fitness et robustesse** (générées par `analyse/tests_etape4.py`) :

![Fitness moyenne sur « forte » (AG contre hasard) et robustesse du champion](../images/etape4-mesures.png)

*Le jeu trace aussi la fitness max et moyenne en direct dans son panneau. Les courbes de l'étape 3 (5 défenses) sont dans `images/etape3/`.*

---

## AMÉLIORATION

### PIÈGES

**Piège 1 - Convergence prématurée vers « tout en vie » (minimum local)**
- **Observé** à l'étape 3 : contre 4 défenses sur 5, la population finit à 97 % de vie après 20 générations. La diversité disparaît (P = 20, tournoi k = 3, élitisme 2).
- **Cause** : les défenses étaient trop faibles (86 à 98 % d'arrivée). La fitness ne départageait donc les attaquants que par le terme 0,5 × dégâts à la base, c'est-à-dire leur vie restante.
- **Solution apportée** : la défense « forte » rend la survie difficile. La population garde alors un vrai compromis entre les gènes : vie + vitesse (graines 7 et 11), ou vie + armure (graine 23).

**Piège 2 - Plateau et fitness bruitée (non-convergence)**
- **Observé** sur « forte » : la fitness moyenne monte jusqu'à environ 0,8 vers la génération 40, puis plafonne et oscille. La graine 7 redescend à 0,6 vers la génération 120.
- **Cause** : chaque génome n'est évalué qu'**une seule fois**, et une vague contient du hasard. Un génome peut faire 2,1 une fois, puis 0,9 en moyenne sur 10 vagues : c'est ce qu'a montré la validation des 12 candidats. L'élitisme garde donc parfois des génomes chanceux.
- **Essais** : graine 7, moyenne des générations 191-200 :

  | Réglage | Fitness moyenne | Arrivée |
  |---|---|---|
  | P = 20, mutation 0,15 (référence) | 0.81 | 12 % |
  | **P = 40** | **0.97** | **19 %** |
  | mutation 0,3 | 0.78 | 9 % |

  Une plus grande population aide. Plus de mutation n'aide pas, car elle ajoute encore du bruit.
- **Solutions possibles** : évaluer chaque génome sur 2 ou 3 vagues et garder la moyenne, ou réévaluer les élites à chaque génération au lieu de garder leur ancienne fitness.

**Piège 3 - Surapprentissage à la défense d'entraînement (biais des données d'apprentissage)**
- **Observé** : le champion de « forte » fait 25 % sur « forte », mais seulement 12 % sur « centre », contre 88 % pour un génome « tout en vie ».
- **Cause** : toute l'évolution se fait contre une seule défense fixe, qui est la seule « donnée » de l'entraînement.
- **Solutions possibles** :
  - entraîner contre une défense qui change, avec une rotation des 6 défenses préparées, ou en mode jeu où le joueur déplace ses tours ;
  - mesurer la fitness sur plusieurs défenses.

**Piège 4 - Biais de l'environnement : la sécurité du nombre**
- **Observé** à l'étape 3, contre « arbalètes » : un attaquant arrive sans avoir reçu un seul coup.
- **Cause** : une tour vise toujours l'attaquant le plus avancé. Quand toute la vague prend la même route, les attaquants de derrière sont protégés par ceux de devant. La fitness d'un génome dépend donc aussi des autres génomes de sa vague. C'est pourquoi un champion rejoué en 20 copies identiques ne fait pas toujours le même score qu'au milieu d'une population variée.
- **Solution possible** : un ciblage moins prévisible des tours (au hasard parmi les cibles à portée, ou la plus proche), ou une fitness qui tient compte de cet effet de groupe.

---

## APPRÉCIATION

**Êtes-vous satisfait de l'apprentissage de votre IA ?**

Oui, en partie. L'algorithme génétique apprend vraiment.
- **Ce qui marche** :
  - contre une défense où le hasard n'arrive jamais (0 %), il trouve en 30 à 40 générations un compromis entre les gènes qui passe 12 à 19 % du temps, sur 3 graines différentes ;
  - il fait mieux que le hasard dans tous les scénarios testés ;
  - tout est reproductible : même graine, même CSV ;
  - le comportement appris s'explique : soit la route Sud avec beaucoup de vitesse, soit la longue route Nord avec plus de vie et d'armure.
- **Les limites** :
  - le plafond est bas, car la fitness est bruitée et la population petite ;
  - le champion est spécialisé sur sa défense d'entraînement et perd beaucoup face à une défense différente ;
  - l'armure et la résistance restent peu utilisées, car les canons percent l'armure et le givre ralentit peu.

**Quelle serait la prochaine étape ?**
- **Étape d'IA** :
  1. évaluer chaque génome sur plusieurs vagues pour réduire le bruit ;
  2. entraîner contre des défenses qui changent, en rotation ou placées par un joueur, pour obtenir des attaquants généralistes ;
  3. faire évoluer aussi la défense (co-évolution) : un second AG place les tours contre les attaquants.
- **Étape d'accessibilité** : rendre le mode jeu jouable par un public non initié, avec un tutoriel, des info-bulles qui expliquent pourquoi la vague devient rouge (vie) ou verte (vitesse), et un panneau « ce que l'IA a appris ». Une version WebGL permettrait d'y jouer dans un navigateur.

---

## Reproduire les tests

```bash
B=SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64
# Sensibilité : AG et hasard sur « forte », 3 graines
for g in 7 11 23; do
  $B -batchmode -nographics -entrainement -defense forte -generations 200 -vitesse 50 -graine $g
  $B -batchmode -nographics -entrainement -defense forte -generations 200 -vitesse 50 -graine $g -aleatoire
done
# Robustesse du champion (graine jamais vue)
$B -batchmode -nographics -entrainement -graine 2026 -generations 10 -vitesse 50 \
   -defense centre -champion 0.681,0.166,0.146,0.007,0        # aussi : -defense forte -degatsTours 1.25
python3 analyse/tests_etape4.py resultats/etape4 images/etape4-mesures.svg
```
