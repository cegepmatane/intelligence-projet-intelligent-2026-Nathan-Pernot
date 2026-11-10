# FICHE - Formulation de mon projet

## RÉSUMÉ

### Nom du projet

**Siège Évolutif : un tower defense où les attaquants évoluent contre vos défenses** *(titre provisoire)*

### Résumer le projet

Je fais de zéro, dans Unity en C#, un tower defense 2D vu de dessus. Le joueur place des tours le long des chemins pour empêcher des vagues d'attaquants d'atteindre sa base. Dans un tower defense classique, les vagues sont écrites à l'avance et le joueur finit par trouver une stratégie qui marche à tous les coups. Ici, **chaque vague est une génération d'un algorithme génétique** : chaque attaquant a un génome (comment il répartit un budget entre vie, vitesse, armure et résistance, et quel chemin il prend), et ceux qui sont allés le plus loin dans les défenses du joueur se reproduisent pour former la vague suivante. Si le joueur ne construit que des tours rapides contre les unités fragiles, les attaquants évoluent vers l'armure ; s'il bloque un seul chemin, ils apprennent à passer par l'autre.

Le projet suit la voie **algorithme évolutif** de l'énoncé, avec un **univers de zéro** : je versionne le jeu depuis le premier commit et je priorise ce qui compte pour l'évolution (chemins, tours, attaquants, mesures), pas l'apparence. Il y aura deux modes : le **jeu**, où l'évolution se fait contre le joueur, une génération par vague ; et l'**entraînement accéléré**, où le jeu tourne seul (temps accéléré, défenses fixes préparées à l'avance) pour produire des centaines de générations et tracer la fitness, ce qui servira pour la fiche Test. C'est aussi mon projet pour apprendre le C#.

### Illustrer le projet

![Boucle prévue de Siège Évolutif](../images/siege-evolutif-boucle.png)

---

*Section technique : mes intentions, qui peuvent changer.*

## DONNÉES (univers de simulation)

### Source des données

Pas de banque de données : les données sont produites par le jeu, à chaque vague.

- **Ce qui est aléatoire** :
  - la population de départ (gènes tirés au hasard dans leurs bornes) ;
  - la sélection par tournoi (choix des individus qui s'affrontent) ;
  - le croisement (gène pris du parent A ou B) et la mutation (bruit ajouté à un gène) ;
  - un peu de variation dans le jeu (ordre d'apparition des attaquants, petite variation des dégâts).
- **Fonction aléatoire** : `UnityEngine.Random` (`Random.value`, `Random.Range`), un générateur **pseudo-aléatoire** (Xorshift128). Je fixe la graine avec `Random.InitState(graine)` pour pouvoir **refaire un entraînement à l'identique** et comparer des réglages. Pour la mutation gaussienne, je calcule le bruit avec la méthode de Box-Muller à partir de deux `Random.value`.
- **Éléments de l'univers qui guident l'évolution** (la pression de sélection) :
  - les **tours** : 3 types qui contrent chacun un profil (voir tableau) ;
  - les **chemins** : 2 ou 3 routes vers la base, de longueurs différentes ;
  - l'**or** du joueur : il ne peut pas tout construire, donc il laisse des faiblesses à exploiter.

| Tour | Effet | Forte contre | Faible contre |
|---|---|---|---|
| Arbalète | tir rapide, petits dégâts | attaquants rapides et fragiles | armure (les dégâts sont réduits) |
| Canon | tir lent, gros dégâts de zone | attaquants groupés, armure | attaquants rapides et espacés |
| Givre | ralentit, peu de dégâts | vitesse | résistance (le ralentissement est réduit) |

- **Critique de la pression de sélection** : si une tour est trop forte, tous les attaquants convergeront vers le même profil et le jeu deviendra répétitif ; si le joueur change souvent de stratégie, la fitness change d'une vague à l'autre (cible mobile). Le budget fixe empêche le « tout au maximum » et force des compromis.

### Préparation (univers)

**Format informatique et structures de données** :

- `Genome` : classe C# sérialisable, `float[] budget` (4 gènes) + `int route`.
- `Attaquant` : `MonoBehaviour` sur un préfabriqué 2D, qui lit son génome au départ (vie, vitesse, armure, résistance) et suit une liste de points de passage (`Transform[]`) de sa route.
- `Population` : `List<Genome>` ; `Evolution` : sélection, croisement, mutation ; `GestionnaireDeVagues` : fait apparaître les attaquants et attend la fin de la vague.
- Réglages des tours et des attaquants dans des `ScriptableObject` (fichiers `.asset`) pour équilibrer sans toucher au code.
- **Résultats** : un fichier `.csv` par entraînement (génération, fitness max, moyenne, min, gènes moyens), lisible dans un tableur.

**Format mathématique (encodage du génome)** :

- 4 gènes réels **g = (g_vie, g_vitesse, g_armure, g_résistance)**, normalisés pour que leur somme fasse 1 : c'est la part du budget mise dans chaque caractéristique. Exemple : (0,10 ; 0,55 ; 0,05 ; 0,30) = un attaquant rapide, fragile et résistant au givre.
- Conversion en caractéristiques de jeu : `vie = 40 + 160 × g_vie`, `vitesse = 1 + 3 × g_vitesse`, `armure = 60 % × g_armure`, `résistance = 70 % × g_résistance`.
- 1 gène entier **route ∈ {0, 1, 2}**.

**Interactions entre l'univers et les attaquants** : déplacement le long des points de passage (`Vector2.MoveTowards`) ; détection des attaquants à portée de chaque tour avec `Physics2D.OverlapCircleAll` ; dégâts réduits par l'armure ; ralentissement réduit par la résistance ; collision avec la base (`OnTriggerEnter2D`).

## ALGORITHME INTELLIGENT

### Technologie d'entraînement

**Langages, librairies et run-time utilisés**

- **Langage** : C# pour tout (jeu, algorithme génétique, mesures). Pas de Python.
- **Moteur** : Unity 6.3 LTS, projet 2D (URP 2D), Tilemap pour la carte.
- **Librairies** : seulement celles d'Unity et de .NET (`UnityEngine`, `System.Collections.Generic`, `System.IO` pour le CSV, `System.Linq` pour trier). L'algorithme génétique est **codé à la main**, sans librairie d'IA.
- **Run-time** : mon portable (Linux, Fedora), dans l'éditeur Unity. L'entraînement accéléré utilise `Time.timeScale` (×10 à ×20) sans le joueur ; la version jouable est compilée pour Linux et Windows.
- **Versionnage** : GitHub dès le début, avec le `.gitignore` Unity.

**Algorithme utilisé et type**

- **Algorithme génétique** à codage réel (budget) + un gène entier (route), une génération = une vague.
- **Sélection par tournoi** (k = 3) avec **élitisme** (les 2 meilleurs passent tels quels).
- **Croisement uniforme** : chaque gène vient du parent A ou du parent B, puis le budget est renormalisé.
- **Mutation gaussienne** : bruit ajouté à certains gènes, puis renormalisation ; la route change parfois au hasard.
- Pas de réseau de neurones dans la première version. Piste plus tard : un 2e algorithme génétique qui fait évoluer un **défenseur automatique** (placement des tours) pour entraîner les deux camps l'un contre l'autre (coévolution).

### Structure et paramètres

**Fitness d'un attaquant** (à maximiser) :

```
fitness = distance parcourue sur sa route (0 à 1)
        + 1     s'il atteint la base
        + 0,5 × dégâts faits à la base / dégâts maximum
```

**Paramètres prévus** (à ajuster pendant les tests) :

| Paramètre | Valeur de départ |
|---|---|
| Taille de population (attaquants par vague) | 20 |
| Élitisme | 2 |
| Tournoi | k = 3 |
| Taux de croisement | 0,8 |
| Taux de mutation par gène | 0,15 |
| Écart-type de la mutation | 0,1 |
| Changement de route | 5 % |
| Générations en entraînement accéléré | 200 par configuration de tours |

**Esquisse du code central** :

```csharp
List<Genome> NouvelleGeneration(List<Genome> pop)
{
    var triee = pop.OrderByDescending(g => g.fitness).ToList();
    var enfants = triee.Take(elitisme).Select(g => g.Copie()).ToList();
    while (enfants.Count < pop.Count)
    {
        Genome a = Tournoi(triee, 3), b = Tournoi(triee, 3);
        Genome enfant = Random.value < tauxCroisement ? Croiser(a, b) : a.Copie();
        enfant.Muter(tauxMutation, ecartType, tauxRoute);
        enfants.Add(enfant);
    }
    return enfants;
}
```

## VISUALISATION

### Technologies de visualisation

- **Le jeu lui-même** (Unity 2D) : chaque attaquant est **coloré selon son gène le plus fort** (rouge = vie, vert = vitesse, gris = armure, bleu = résistance), donc on voit la vague changer de couleur quand elle s'adapte.
- **Panneau « meilleur attaquant »** après chaque vague : ses 4 gènes en barres, sa route et sa fitness.
- **Graphique de fitness dans le jeu** : fitness max et moyenne par génération, tracé avec un `LineRenderer` ou l'UI d'Unity.
- **Export CSV** de chaque entraînement pour faire les graphiques de la fiche Test dans un tableur.
- **Démo** : jouer 5 vagues avec une seule stratégie (que des arbalètes), montrer les attaquants devenir blindés, puis changer de stratégie et les voir s'adapter de nouveau.

### Exemple

*(coller ici la capture « Most Powerful Enemy » d'Evo-Strike : c'est le genre de panneau que je veux après chaque vague)*
