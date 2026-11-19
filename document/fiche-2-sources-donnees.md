# FICHE 2 - Sources des données & Univers de simulation

**Projet** : Siège Évolutif, un tower defense où les attaquants évoluent (Unity 6.3, C#)
**Voie** : univers de simulation (algorithme génétique), univers fait de zéro

![L'univers à l'étape 2 : 3 routes, 8 tours (défense « mixte »), attaquants colorés selon leur gène dominant](../images/univers-etape2.png)

*Capture du jeu, entraînement accéléré, génération 2. Jaune = arbalète, gris foncé = canon, bleu pâle = givre. Les attaquants sont colorés selon leur gène le plus fort (rouge vie, vert vitesse, gris armure, bleu résistance), avec une barre de vie. À droite : le panneau « meilleur attaquant » et la moyenne des gènes de la vague.*

---

## 1) Sources disponibles

Pour un algorithme génétique, les « données » sont les composants de l'univers : le moteur, la physique, les éléments graphiques et les algorithmes qui génèrent les attaquants.

### A) Sources des projets inspirants

| Projet inspirant | Nom source (et auteur) | Licence | URL(s) |
|---|---|---|---|
| Evo-Strike | Jeu complet Unity / C# : scènes, préfabriqués, code de l'algorithme génétique (Thomas Fisher, Swansea University) | Aucune licence dans le dépôt : tous droits réservés par défaut. Je peux lire le code pour comprendre, pas le copier. | https://github.com/ThomasFisherSE/Evo-Strike |
| Smooth Jazz Tower Defence | Jeu Python / pyglet, code et images faits pendant PyWeek #13 (Brian McKenna et l'équipe « gradlassians ») | Non précisée sur la page PyWeek | https://pyweek.org/e/gradlassians · https://brianmckenna.org/blog/pyweek_13 |
| A NEAT Approach to Wave Generation | Tower defense Unity 2020.2 + UnitySharpNeat (portage Unity de SharpNEAT) (Daniel Hind et Carlo Harvey, Birmingham City University) | Article en accès libre ; le jeu n'est pas publié. SharpNEAT : MIT. | https://www.open-access.bcu.ac.uk/13568/1/A_NEAT_Approach_to_Wave_Generation_in_Tower_Defense_Games___IMET.pdf · https://github.com/colgreen/sharpneat |

### B) Recherche Internet

| Type de banque | Nom source (et auteur) | Licence | URL(s) |
|---|---|---|---|
| LIBRAIRIE GRAPHIQUE / MOTEUR PHYSIQUE | **Unity 6.3 LTS** (6000.3.27f1), moteur et éditeur (Unity Technologies) | Unity Personal (gratuit sous un seuil de revenus) | https://unity.com/releases/editor/archive |
| LIBRAIRIE GRAPHIQUE / MOTEUR PHYSIQUE | **Physics2D d'Unity**, basée sur **Box2D** (Erin Catto) : colliders, requêtes de zone | Box2D : MIT | https://docs.unity3d.com/Manual/2d-physics/2d-physics.html · https://github.com/erincatto/box2d |
| LIBRAIRIE GRAPHIQUE / MOTEUR PHYSIQUE | **Tilemap d'Unity** (module `com.unity.modules.tilemap`) : la grille de la carte | Inclus dans Unity | https://docs.unity3d.com/Manual/tilemaps/tilemaps-landing.html |
| LIBRAIRIE GRAPHIQUE / MOTEUR PHYSIQUE | **Unity ML-Agents** (Unity Technologies) : apprentissage par renforcement dans Unity. Pas utilisé (je fais un algorithme génétique à la main), mais c'est l'autre voie pour le défenseur automatique. | Apache 2.0 | https://github.com/Unity-Technologies/ml-agents |
| WEB | **GeneticSharp** (Diego Giacomelli) : librairie C# d'algorithmes génétiques, compatible Unity. Pas utilisée : l'énoncé me fait coder l'algorithme moi-même ; elle sert à vérifier mes opérateurs. | MIT | https://github.com/giacomelli/GeneticSharp |
| WEB | **SharpNEAT** (Colin Green) : neuroévolution en C#, utilisée par le projet NEAT ci-dessus | MIT | https://github.com/colgreen/sharpneat |
| UNIVERS / JEU EXISTANT | **evotd** (jsnell) : tower defense JavaScript avec une IA évolutive (le code de l'univers est lisible) | MIT | https://github.com/jsnell/evotd |
| UNIVERS / JEU EXISTANT | **genetic-zombie** (psosnicki) : simulation Unity / C#, des agents qui évoluent pour trouver un chemin | MIT | https://github.com/psosnicki/genetic-zombie |
| ASSETS / GÉNÉRATEUR PROCÉDURAL | **Tower Defense (top-down)** (Kenney) : 300 fichiers d'images 2D (tuiles de terrain, tours, unités). Pour l'apparence à la fin de la session. | CC0 (domaine public) | https://kenney.nl/assets/tower-defense-top-down |

**Choix** : l'univers est fait **de zéro** avec seulement Unity (moteur, Physics2D, Tilemap). Les images sont générées par code (un carré et un disque blancs, teintés) : à cette étape, je priorise ce qui compte pour l'évolution. Le pack Kenney (CC0) pourra remplacer les formes à la fin sans changer le code de l'évolution.

---

## 2) Jeu de données

### A) Composition de votre jeu de données

Il n'y a pas de banque de données : **chaque vague produit ses données**. Une vague = une génération de 20 attaquants ; chaque attaquant donne une ligne de mesures (CSV) et une fitness.

**Éléments produits par un processus aléatoire**

| Élément | Où dans le code | Fonction |
|---|---|---|
| Population de départ : chaque gène tiré dans [0, 1], puis le budget normalisé (somme = 1) ; la route tirée parmi {0, 1, 2} | `Genome.Aleatoire` | `Random.value`, `Random.Range(0, nbRoutes)` |
| Ordre d'apparition des attaquants dans la vague (mélange de Fisher-Yates) | `GestionnaireDeVagues.Vague` | `Random.Range(0, i + 1)` |
| Intervalle entre deux apparitions : 0,5 s + [0 ; 0,3] s | `GestionnaireDeVagues.Vague` | `Random.Range(0f, 0.3f)` |
| Dégâts de chaque tir : ± 10 % | `Tour.Toucher` | `Random.Range(0.9f, 1.1f)` |
| *(Étape 3)* Sélection par tournoi, croisement uniforme, mutation gaussienne (Box-Muller), changement de route | `Evolution` (à venir) | `Random.value`, `Random.Range` |

Ce qui **n'est pas** aléatoire : la carte (3 routes fixes), les réglages des tours et des attaquants (fichiers `.asset`), et les défenses préparées pour l'entraînement.

**Fonction aléatoire et algorithme** : `UnityEngine.Random`, un générateur **pseudo-aléatoire** de type **Xorshift128** (Marsaglia). Les nombres ont l'air aléatoires mais sont entièrement déterminés par la graine. Je fixe la graine au départ avec `Random.InitState(graine)` (option `-graine` en ligne de commande, affichée dans le jeu et écrite dans le nom du CSV).

**Vérifié** : deux entraînements avec `-graine 42` donnent des fichiers CSV **identiques octet pour octet** (`cmp`). Pour y arriver, tout se passe au pas fixe de la physique (`FixedUpdate`, `WaitForFixedUpdate`) : le résultat ne dépend pas des images par seconde ni de l'accélération du temps (`Time.timeScale` à ×3 ou ×50 donne la même partie). En mode jeu, le joueur ajoute son propre hasard (le moment où il clique), donc une partie jouée ne se rejoue pas à l'identique.

**Critique du concept d'univers et de la pression sélective**

La pression de sélection vient de 3 éléments : les **tours** (3 types qui contrent chacun un profil), les **routes** (3 longueurs : centre 23 cases, sud 31, nord 39) et l'**or** du joueur (il ne peut pas tout couvrir). Pour la **mesurer avant d'avoir l'algorithme génétique**, j'ai lancé 30 vagues de 20 attaquants **tirés au hasard** (600 attaquants) contre chacune des 5 défenses préparées, puis comparé les gènes des attaquants qui survivent à ceux qui meurent (`analyse/pression_selection.py`). Au hasard, chaque gène vaut 0,25 en moyenne ; un gène plus haut chez les survivants est un gène que l'univers favorise.

*Première version* (armure en pourcentage : `armure = 60 % × g_armure`) : l'armure **n'était jamais favorisée**, même contre les arbalètes (0,25 chez les survivants contre 0,26 chez les morts). Le calcul l'explique : avec `vie = 40 + 160 × g_vie`, mettre une part de budget en vie ajoute environ 2 fois plus de « vie effective » que la mettre en armure. Le jeu promettait « les arbalètes poussent vers l'armure » et l'univers ne le faisait pas.

*Correction* : une **armure fixe**, comme dans la plupart des tower defense : chaque coup perd `10 × g_armure` points de dégâts (minimum 15 % du coup). Elle bloque les petits coups rapides (arbalète : 8 dégâts) mais presque rien contre le canon (30 dégâts, perce 70 % de l'armure).

Résultat avec l'armure fixe (`resultats/etape2-armure-fixe`, graine 7) :

| Défense (8 tours) | Arrivés à la base | Gènes des arrivés (vie / vit / arm / rés) | Gènes des tués | Routes du top 20 % (N / C / S) |
|---|---|---|---|---|
| arbalètes | 59 % | 0,26 / 0,25 / **0,28** / 0,21 | 0,23 / 0,27 / 0,23 / 0,28 | 0,16 / 0,24 / **0,60** |
| canons | 12 % | **0,30 / 0,30** / 0,22 / 0,18 | 0,25 / 0,23 / 0,26 / 0,26 | 0,21 / 0,33 / 0,47 |
| givre (4 givres + 4 arbalètes) | 91 % | 0,25 / 0,24 / 0,25 / 0,25 | 0,20 / 0,21 / 0,21 / 0,37 | 0,11 / 0,49 / 0,40 |
| mixte | 53 % | 0,27 / 0,27 / 0,24 / 0,22 | 0,22 / 0,23 / 0,25 / 0,30 | 0,18 / 0,41 / 0,41 |
| centre (tout sur la route du centre) | 10 % | 0,29 / 0,28 / 0,24 / 0,19 | 0,25 / 0,24 / 0,25 / 0,27 | 0,11 / **0,00** / **0,89** |

Ce que ça montre :

- **Ce qui marche** : les contres existent. Contre les arbalètes, les survivants ont plus d'armure ; contre les canons, ils misent sur la vie et la vitesse et laissent tomber l'armure. La **route** est la pression la plus forte : quand le centre est bloqué, aucun des meilleurs attaquants ne le prend (0 %), ils passent au sud.
- **Pièges que je vois** :
  1. **La résistance n'est jamais favorisée.** Le givre fait trop peu de dégâts : avec la défense « givre », 91 % des attaquants arrivent, donc il n'y a presque pas de sélection. À corriger à l'étape Test (givre plus fort ou qui rend la cible plus fragile).
  2. **La fitness favorise la vie.** Parmi les attaquants qui arrivent, le terme `0,5 × dégâts à la base` vaut la vie restante, donc les plus gros gagnent. Le top 20 % a toujours plus de vie (0,28 à 0,37) que les survivants. Si c'est trop fort, l'évolution convergera vers « tout en vie » quelle que soit la défense.
  3. **La route sud domine** dans mes défenses réparties (elle a moins de tours). L'évolution risque d'apprendre « toujours le sud » plutôt que de s'adapter aux types de tours : c'est un défaut de mes défenses préparées, pas seulement du jeu.
  4. **Cible mobile en mode jeu** : si le joueur change de tours à chaque vague, la fitness d'un même génome change. C'est voulu (le jeu doit s'adapter), mais ça rendra les courbes de fitness bruitées ; l'entraînement accéléré, avec une défense fixe, sert à mesurer l'algorithme sans ce bruit.
  5. **Le budget fixe** (somme des gènes = 1) empêche le « tout au maximum » et force des compromis : c'est la contrainte qui rend l'adaptation intéressante.

### B) Constituez votre vrai jeu de données !

Les données sont **créées** par l'univers : le jeu tourne (avec ou sans joueur) et écrit 2 fichiers CSV par partie.

**LIEN DONNÉES ou UNIVERS** : [https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main/SiegeEvolutif](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main/SiegeEvolutif) (projet Unity) · Mesures de l'étape 2 : [resultats/](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main/resultats)

Pour produire des données sans ouvrir l'éditeur (version Linux compilée) :

```bash
./SiegeEvolutif.x86_64 -batchmode -nographics -entrainement -graine 7 -generations 30 -defense arbaletes -vitesse 50
python3 analyse/pression_selection.py SiegeEvolutif/Build/Linux/Resultats
```

---

## Préparation des données (univers)

### Interactions de l'univers

| Interaction | Traitement | Éléments de librairie |
|---|---|---|
| L'attaquant suit sa route | Déplacement point par point vers la liste des coins de sa route ; la distance parcourue est cumulée à chaque pas | `Vector2.MoveTowards`, `Rigidbody2D.MovePosition` (corps `Kinematic`), `FixedUpdate` |
| Une tour détecte les attaquants à portée | Requête de zone circulaire dans la physique 2D, puis choix de la cible **la plus avancée** sur sa route | `Physics2D.OverlapCircle` avec `ContactFilter2D.noFilter` et un tableau réutilisé (version sans allocation de `OverlapCircleAll`), `CircleCollider2D` sur l'attaquant |
| Le canon touche une zone | 2e requête circulaire (rayon 1 case) autour du point d'impact | `Physics2D.OverlapCircle` |
| Dégâts et armure | `dégâts = max(15 % × brut, brut − armure × (1 − percement))` | `Mathf.Max` |
| Ralentissement et résistance | `ralenti = 0,65 × (1 − résistance)` pendant 2 s ; le plus fort ralentissement en cours s'applique | `Mathf.Min`, `Time.time` |
| Arrivée à la base | L'attaquant atteint le dernier point de sa route : la base perd sa vie restante | Test sur l'indice du point de passage (plus fiable qu'un `OnTriggerEnter2D` quand le temps est accéléré) |
| Construction | La case visée doit être sur la carte, hors route, libre, et le joueur doit avoir l'or | `Camera.ScreenToWorldPoint`, `HashSet<Vector2Int>` des cases de route, `Dictionary<Vector2Int, Tour>` |

### A) Annotations, features, mesures

Pas d'annotations (pas d'apprentissage supervisé). Chaque attaquant **mesure** sa vague, et la fitness est calculée à partir de ces mesures :

| Mesure | Description |
|---|---|
| `distance`, `progression` | Cases parcourues, et part de sa route (0 à 1) |
| `atteint_base` | 1 s'il atteint la base |
| `degats_base` | Vie restante à l'arrivée (= dégâts à la base) |
| `temps_survie` | Secondes de jeu entre l'apparition et la fin |
| `degats_arbalete`, `degats_canon`, `degats_givre` | Dégâts reçus de chaque type de tour, après armure : montre **quelle tour** tue quel profil |
| `temps_ralenti` | Secondes passées ralenti |
| `fitness` | `progression + 1 (s'il atteint la base) + 0,5 × degats_base / 200` (de 0 à 2,5) |

Paramètres physiques de l'univers (dans les fichiers `.asset`) :

| Tour | Coût | Portée | Cadence | Dégâts | Spécial |
|---|---|---|---|---|---|
| Arbalète | 50 | 2,5 cases | 2,5 tirs/s | 8 | une cible |
| Canon | 90 | 2,2 cases | 0,6 tir/s | 30 | zone de 1 case, perce 70 % de l'armure |
| Givre | 70 | 2,0 cases | 1 impulsion/s | 2 | touche tout à portée, ralentit de 65 % pendant 2 s |

**Exemple de mesure** (une ligne de `attaquants_*.csv`, défense « mixte ») :

```
generation,id,g_vie,g_vitesse,g_armure,g_resistance,route,vie,vitesse,armure,resistance,distance,progression,atteint_base,degats_base,temps_survie,degats_arbalete,degats_canon,degats_givre,temps_ralenti,fitness
1,0,0.2236,0.308,0.3171,0.1513,1,75.7741,1.924,3.1709,0.1059,23.0385,1,1,30.2641,15.48,13.9545,30.062,1.4934,6.04,2.0757
1,2,0.4003,0.4704,0.0069,0.1224,2,104.0415,2.4112,0.0692,0.0857,20.8813,0.6736,0,0,8.68,47.0685,56.9731,0,0,0.6736
```

Lecture : l'attaquant 0 a réparti son budget assez également (armure 3,2 points), a pris la route du centre et l'a parcourue au complet (23 cases) en 15,5 s, dont 6 s ralenti. Il a reçu 14 dégâts d'arbalète, 30 de canon et 1,5 de givre, et il est arrivé avec 30,3 points de vie : fitness = 1 + 1 + 0,5 × 30,3 / 200 = **2,076**. L'attaquant 2 avait plus de vie (104) mais presque pas d'armure : il a pris 47 dégâts d'arbalète et 57 de canon et il est mort aux deux tiers de la route sud : fitness **0,674**.

### B) Format informatique & structure de données

| Structure | Type | Rôle |
|---|---|---|
| `Genome` | classe C# `[Serializable]` : `float[4] budget`, `int route`, `float fitness` | Le génome d'un attaquant |
| `Caracteristiques` | `struct` : vie, vitesse, armure, résistance | Le génome converti en valeurs de jeu |
| `ResultatAttaquant` | classe : génome + caractéristiques + mesures | Une ligne du CSV |
| Population | `List<Genome>` (20) | Une génération |
| Routes | `Vector2[][]` (3 routes × leurs coins), `float[]` longueurs | Points de passage |
| Cases | `HashSet<Vector2Int>` (route), `Dictionary<Vector2Int, Tour>` (tours) | Carte en grille 24 × 14 (`Tilemap`) |
| Réglages | `ScriptableObject` → fichiers `.asset` (YAML Unity) : `Attaquant.asset`, `TourArbalete.asset`, `TourCanon.asset`, `TourGivre.asset` | Équilibrer sans toucher au code |
| Défenses préparées | `Defenses.Placement[]` (type de tour + case) | 5 défenses pour l'entraînement |
| Résultats | 2 fichiers CSV par partie (séparateur `,`, point décimal, `CultureInfo.InvariantCulture`) : `attaquants_*.csv` (21 colonnes, 1 ligne par attaquant) et `generations_*.csv` (16 colonnes, 1 ligne par vague) | Données pour les graphiques et la fiche Test |
| Couleurs | `Color` RGBA (0 à 1) ; gène dominant → rouge / vert / gris / bleu | Visualisation |

**Exemple** : un génome dans la structure, puis converti :

```csharp
var g = new Genome { budget = new[] { 0.10f, 0.55f, 0.05f, 0.30f }, route = 2 };
Caracteristiques c = reglages.Convertir(g);
// c.vie = 40 + 160 × 0,10 = 56 ; c.vitesse = 1 + 3 × 0,55 = 2,65 cases/s
// c.armure = 10 × 0,05 = 0,5 point ; c.resistance = 0,7 × 0,30 = 0,21
// → un coureur fragile, un peu résistant au givre, qui prend la route sud.
```

### C) Format mathématique, taille

- **Génome** : vecteur **g ∈ ℝ⁴**, gᵢ ≥ 0, Σ gᵢ = 1 (un point du simplexe), plus **route ∈ {0, 1, 2}**. La normalisation `gᵢ ← gᵢ / Σ g` est faite après chaque tirage (et, à l'étape 3, après chaque croisement et mutation).
- **Conversion** (transformation affine par gène) : `vie = 40 + 160 g₁`, `vitesse = 1 + 3 g₂` (cases/s), `armure = 10 g₃` (points), `résistance = 0,7 g₄`.
- **Population** : matrice **20 × 4** de gènes réels + vecteur **20** de routes, par génération.
- **Mesures** : matrice **20 × 21** par génération (`attaquants_*.csv`) ; un entraînement de 200 générations = 4 000 lignes. Résumé : **1 × 16** par génération (`generations_*.csv`).
- **Fitness** : f ∈ [0 ; 2,5].
- **Librairies** : `System.Linq` (`Max`, `Average`, `OrderByDescending`) pour les statistiques ; `System.IO` (`File.AppendAllText`) pour le CSV ; Python standard (`csv`, `statistics`) pour l'analyse. Pas de reshape : les données sont déjà en tableau.

**Exemple** (une ligne de `generations_*.csv`) :

```
generation,fitness_max,fitness_moyenne,fitness_min,taux_arrivee,degats_base_total,moy_g_vie,moy_g_vitesse,moy_g_armure,moy_g_resistance,part_route0,part_route1,part_route2,nb_arbaletes,nb_canons,nb_givres
1,2.154,1.2294,0.4275,0.45,318.6883,0.2003,0.2402,0.2983,0.2611,0.3,0.35,0.35,3,3,2
```

### Augmentation de données

Ne s'applique pas : il n'y a pas d'images ni d'exemples à multiplier. Le rôle équivalent sera joué par la **mutation** (étape 3), et la quantité de données se règle par le nombre de générations (l'entraînement accéléré à ×50 fait une génération en environ 1 seconde sans affichage).

---

## Finalisation

État de l'univers (sans IA, prêt pour un premier entraînement) :

- [x] Projet Unity 6.3 versionné, `.gitignore` Unity
- [x] Carte 24 × 14 en `Tilemap`, 3 routes (23, 31 et 39 cases)
- [x] 3 tours (arbalète, canon, givre) avec réglages en `.asset`
- [x] Attaquants qui lisent leur génome (vie, vitesse, armure, résistance, route), colorés selon le gène dominant
- [x] Mode jeu : or, construction / vente, vagues, vitesse du temps, défenses préparées (touche P)
- [x] Mode entraînement accéléré : défense fixe, base invincible, ligne de commande, sans affichage
- [x] Mesures et fitness par attaquant, 2 CSV par partie, graine reproductible (vérifiée)
- [x] Panneau « meilleur attaquant », gènes moyens, petit graphique de fitness
- [ ] Étape 3 : `Evolution` (tournoi, croisement, mutation) à brancher sur `GestionnaireDeVagues.ProchainePopulation` (aujourd'hui : population au hasard)

**LIEN CODE & SCRIPTS** : [https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main) · Code du jeu : [SiegeEvolutif/Assets/Scripts/](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main/SiegeEvolutif/Assets/Scripts) · Analyse : [analyse/pression_selection.py](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/blob/main/analyse/pression_selection.py) · Mesures : [resultats/](https://github.com/cegepmatane/intelligence-projet-intelligent-2026-Nathan-Pernot/tree/main/resultats)
