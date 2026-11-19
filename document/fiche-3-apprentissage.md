# FICHE 3 - Apprentissage

**Projet** : Siège Évolutif, un tower defense où les attaquants évoluent (Unity 6.3, C#)
**Voie** : univers de simulation, algorithme génétique codé à la main (sans bibliothèque d'IA)

**Question-clé : qu'est-ce qui varie pendant l'apprentissage, et qu'est-ce qui devient fixe ?**
Pendant l'apprentissage, ce sont les **gènes** qui varient. Chaque attaquant a 4 nombres réels qui répartissent son budget entre vie, vitesse, armure et résistance (somme = 1), plus un nombre entier qui choisit sa route. La sélection, le croisement et la mutation changent ces gènes d'une vague à l'autre. Une fois l'évolution terminée, le **génome champion** est fixe : c'est un attaquant prêt à jouer contre cette défense. La règle qui transforme un génome en attaquant (`ReglagesAttaquant.Convertir`) et la formule de fitness ne changent jamais.

---

## 1. INPUT

Il y a deux niveaux d'entrée : ce que l'attaquant reçoit pendant la partie, et ce que l'algorithme évolutif reçoit entre deux vagues.

**(1) Ce que l'individu reçoit à chaque pas de physique (`FixedUpdate`, toutes les 0,02 s de jeu)**

Nos attaquants n'ont pas de capteurs ni de raycast. Leur comportement est entièrement **écrit dans le génome** dès leur apparition : la route à suivre et la répartition du budget. Pendant la partie, l'attaquant lit seulement :

| Entrée | Format informatique | Format mathématique | Exemple |
|---|---|---|---|
| Position actuelle | `Vector2 rb.position` | (x, y) ∈ [0, 24] × [0, 14], en cases | (2.0, 5.3) |
| Prochain point de passage de sa route | `Vector2 points[prochainPoint]` | (x, y) ∈ ℕ² | (2, 3) |
| Facteur de ralentissement | `float facteurRalenti` | ∈ [0.35, 1] : 1 − 0,65 × (1 − résistance) quand il est gelé | 0.62 |
| Coups reçus (événement, pas à chaque pas) | `RecevoirDegats(float brut, ReglagesTour source)` | brut ∈ [1.8, 33] (dégâts de la tour ± 10 %) ; percement ∈ {0, 0.7} | 8.4 dégâts d'arbalète |

**(2) Ce que l'algorithme évolutif reçoit (`Evolution.NouvelleGeneration`)**

- **Format informatique** : `List<Genome>` de taille **P = 20**. Chaque `Genome` contient `float[4] budget`, `int route` et `float fitness` (remplie par la vague).
- **Format mathématique** : 20 couples (g, r) avec leur fitness f.
  - g = (g_vie, g_vitesse, g_armure, g_résistance), avec chaque gᵢ ≥ 0 et Σ gᵢ = 1. Le génome est donc un point du simplexe Δ³.
  - r ∈ {0 = Nord, 1 = Centre, 2 = Sud}.
  - f ∈ [0, 2.5].

Exemple réel (génération 1, défense « mixte », attaquant n° 0, tiré du CSV) :
```
Genome { budget = [0.2236, 0.3080, 0.3171, 0.1513], route = 1 (Centre), fitness = 2.0757 }
-> vie 75.8, vitesse 1.92 case/s, armure 3.17 points, résistance 0.106
```

## 2. OUTPUT

**(1) La décision de l'individu à chaque pas** : un déplacement `rb.MovePosition(pos)` vers le prochain point de sa route, d'une longueur de `vitesse × facteurRalenti × 0,02` cases. Si l'attaquant atteint la base, il lui inflige des dégâts égaux à sa vie restante (`baseJoueur.Endommager(Vie)`). Il n'y a pas d'autre action : toute la stratégie est dans le génome.

**(2) Le résultat de l'évolution**

- **Format informatique** : une nouvelle `List<Genome>` de 20 génomes pour la vague suivante. Une ligne par génération est écrite dans `generations_ag-<défense>_graine<N>_<date>.csv` (16 colonnes : fitness max, moyenne et min, taux d'arrivée, gènes moyens, parts des routes). Une ligne par attaquant est écrite dans `attaquants_ag-...csv` (21 colonnes).
- **Format mathématique** : le génome champion (g\*, r\*) avec sa fitness f\*.

Exemple de champions après 200 générations (graine 7) :

| Défense | Génome champion (vie / vitesse / armure / résistance) | Route | Fitness |
|---|---|---|---|
| arbalètes | 1.00 / 0.00 / 0.00 / 0.00 | Sud | 2.50 (aucun coup reçu : les tours visaient ceux de devant) |
| canons | 0.94 / 0.06 / 0.00 / 0.00 | Sud | 2.40 |
| mixte | 0.94 / 0.00 / 0.06 / 0.00 | Centre | 2.42 |
| centre | 0.59 / 0.38 / 0.00 / 0.03 | Sud | 2.32 |

## 3. OPTIMISATION

On **maximise** une fitness, calculée pour chaque attaquant à la fin de sa vague (`Fitness.cs`) :

```
fitness = progression + 1 × (atteint la base ? 1 : 0) + 0,5 × degatsBase / 200
```

- **progression** = distance parcourue / longueur de sa route, entre 0 et 1. Diviser par la longueur évite qu'une route plus longue rapporte plus.
- **bonus d'arrivée** = 1 si l'attaquant touche la base.
- **degatsBase** = vie restante à l'arrivée ; 200 est la vie maximale possible (40 + 160). Ce terme vaut au plus 0,5.
- La fitness est comprise entre 0 (mort au départ) et 2,5 (arrivé sans perdre de vie).

**Contre la « triche » dans la physique**

- Le budget est **normalisé** (somme = 1) après chaque croisement et chaque mutation. Un attaquant ne peut pas tout avoir : plus de vie veut dire moins de vitesse.
- Les gènes négatifs sont **coupés à 0**. Il n'y a pas de vie ou de vitesse négative.
- Le déplacement suit les **points de passage** avec `MoveTowards` et `rb.MovePosition` (Rigidbody2D cinématique). Il est impossible de traverser un mur ou de couper un virage, et un grand pas ne peut pas sauter un point.
- Tout est calculé au **pas fixe** (`WaitForFixedUpdate`). Accélérer le temps (×50) ne change rien au résultat : le même entraînement à ×10 et à ×50 donne un CSV identique octet par octet.
- La progression est **bornée à 1** (`Mathf.Clamp01`). Les dégâts reçus ne peuvent pas dépasser la vie restante.
- En entraînement, la base est invincible. Chaque vague est donc jugée contre la même défense, et pas contre une base déjà presque détruite.

Limite connue, observée dans les résultats : l'AG **exploite les faiblesses de la défense**. Une tour ne vise qu'un attaquant à la fois (celui qui est le plus avancé). Quand presque toute la vague prend la même route, les 2 tours de cette route sont débordées : chaque attaquant reçoit environ 30 dégâts sur 200, et certains aucun. Ce n'est pas un bug de physique, mais des défenses préparées trop faibles, à corriger à l'étape 4.

## 4. ALGORITHME

1. **Initialisation** : `Random.InitState(graine)`, puis 20 génomes tirés au hasard. Chaque gène vaut `Random.value`, puis le budget est normalisé ; la route est tirée dans {0, 1, 2}.
2. **Évaluation** : une vague dans Unity. Les 20 attaquants apparaissent dans un ordre mélangé (Fisher-Yates), toutes les 0,5 à 0,8 s. Les tours tirent avec `Physics2D.OverlapCircle`, puis la vague attend que tous soient morts ou arrivés.
3. **Fitness** : chaque attaquant reçoit sa fitness (formule ci-dessus). Tout est écrit dans le CSV.
4. **Tri et élitisme** : la population est triée par fitness décroissante (tri stable pour rester déterministe). Les **2 meilleurs** sont copiés tels quels dans la génération suivante.
5. **Sélection par tournoi (k = 3)** : on tire 3 attaquants au hasard (avec remise), et le meilleur devient le père. On recommence pour la mère.
6. **Croisement uniforme (probabilité 0,8)** : chaque gène de l'enfant (et sa route) vient du père ou de la mère, à 50/50, puis le budget est renormalisé. Sinon (20 %), l'enfant est une copie du père.
7. **Mutation gaussienne** : chaque gène a 15 % de chances de recevoir un bruit N(0, 1) × 0,1, tiré avec Box-Muller. On coupe ensuite à 0 et on renormalise. La route change vers une autre route dans 5 % des cas.
8. **Répétition** : les étapes 5 à 7 sont répétées jusqu'à 20 individus. La nouvelle population joue la vague suivante, sur 200 générations par défense.

## 5. ILLUSTRATION DE L'ALGORITHME

![Boucle de l'algorithme génétique et exemple de croisement et de mutation sur un génome](../images/etape3-algorithme.png)

## 6. CODE

### Construction (classes `Genome` et `Evolution`)

`SiegeEvolutif/Assets/Scripts/Genome.cs` (extrait) :
```csharp
[System.Serializable]
public class Genome
{
    public const int VIE = 0, VITESSE = 1, ARMURE = 2, RESISTANCE = 3;
    public const int NB_GENES = 4;

    public float[] budget = new float[NB_GENES];
    public int route;
    public float fitness;

    public static Genome Aleatoire(int nbRoutes)
    {
        var g = new Genome();
        for (int i = 0; i < NB_GENES; i++)
            g.budget[i] = Random.value;
        g.route = Random.Range(0, nbRoutes); // borne max exclue pour les int
        g.Normaliser();
        return g;
    }

    /// <summary>Ramène les gènes à des parts positives dont la somme fait 1.</summary>
    public void Normaliser()
    {
        float somme = 0f;
        for (int i = 0; i < NB_GENES; i++)
        {
            budget[i] = Mathf.Max(0f, budget[i]);
            somme += budget[i];
        }
        if (somme <= 0f)
        {
            for (int i = 0; i < NB_GENES; i++) budget[i] = 1f / NB_GENES;
            return;
        }
        for (int i = 0; i < NB_GENES; i++) budget[i] /= somme;
    }
}
```

`SiegeEvolutif/Assets/Scripts/Evolution.cs` (complet, sans les commentaires de tête) :
```csharp
[System.Serializable]
public class Evolution
{
    public int elitisme = 2;
    public int tailleTournoi = 3;
    [Range(0f, 1f)] public float tauxCroisement = 0.8f;
    [Range(0f, 1f)] public float tauxMutation = 0.15f; // par gène
    public float ecartTypeMutation = 0.1f;
    [Range(0f, 1f)] public float tauxChangementRoute = 0.05f;

    [System.NonSerialized] public int nbRoutes = 3; // donné par la carte au démarrage

    public List<Genome> NouvelleGeneration(List<Genome> evaluee)
    {
        var triee = new List<Genome>(evaluee);
        // Tri stable (l'ordre d'origine départage les égalités) pour rester déterministe.
        var rang = new Dictionary<Genome, int>();
        for (int i = 0; i < evaluee.Count; i++) rang[evaluee[i]] = i;
        triee.Sort((a, b) =>
        {
            int c = b.fitness.CompareTo(a.fitness);
            return c != 0 ? c : rang[a].CompareTo(rang[b]);
        });

        var suivante = new List<Genome>(evaluee.Count);
        for (int i = 0; i < elitisme && i < triee.Count; i++)
            suivante.Add(triee[i].Copie());

        while (suivante.Count < evaluee.Count)
        {
            Genome pere = Tournoi(triee);
            Genome mere = Tournoi(triee);
            Genome enfant = Random.value < tauxCroisement ? Croiser(pere, mere) : pere.Copie();
            Muter(enfant);
            enfant.fitness = 0f;
            suivante.Add(enfant);
        }
        return suivante;
    }

    Genome Tournoi(List<Genome> population)
    {
        Genome meilleur = null;
        for (int i = 0; i < tailleTournoi; i++)
        {
            Genome g = population[Random.Range(0, population.Count)];
            if (meilleur == null || g.fitness > meilleur.fitness) meilleur = g;
        }
        return meilleur;
    }

    Genome Croiser(Genome a, Genome b)
    {
        var enfant = new Genome();
        for (int i = 0; i < Genome.NB_GENES; i++)
            enfant.budget[i] = Random.value < 0.5f ? a.budget[i] : b.budget[i];
        enfant.route = Random.value < 0.5f ? a.route : b.route;
        enfant.Normaliser(); // la somme n'est plus 1 après le mélange
        return enfant;
    }

    void Muter(Genome g)
    {
        for (int i = 0; i < Genome.NB_GENES; i++)
            if (Random.value < tauxMutation)
                g.budget[i] += Gauss() * ecartTypeMutation;
        g.Normaliser(); // coupe les gènes négatifs à 0 et ramène la somme à 1

        if (nbRoutes > 1 && Random.value < tauxChangementRoute)
            g.route = (g.route + Random.Range(1, nbRoutes)) % nbRoutes; // toujours une autre route
    }

    static float Gauss()
    {
        float u1 = Mathf.Max(1f - Random.value, 1e-7f); // évite log(0)
        float u2 = Random.value;
        return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
    }
}
```

### Exécution (boucle de simulation et passage des générations)

`Jeu.cs` branche l'algorithme génétique sur le gestionnaire de vagues :
```csharp
evolution.nbRoutes = carte.NbRoutes;
if (algorithmeGenetique) vagues.ProchainePopulation = evolution.NouvelleGeneration;
vagues.Initialiser(carte, baseJoueur, reglagesAttaquant, journal);
```

`GestionnaireDeVagues.cs`, fin de la coroutine `Vague()` (une génération) :
```csharp
while (restants > 0) yield return pasFixe;   // tous morts ou arrivés

float degatsMax = reglages.VieMaxPossible;
foreach (var r in resultats)
{
    r.fitness = Fitness.Calculer(r, degatsMax);
    r.genome.fitness = r.fitness;
}
resultats.Sort((a, b) => a.id.CompareTo(b.id));
journal?.EcrireVague(resultats, nbTours);

DerniereStat = Statistiques.De(resultats);
Historique.Add(DerniereStat);
Population = ProchainePopulation(Population);  // sélection, croisement, mutation
VagueTerminee?.Invoke(DerniereStat);
```

`Jeu.cs`, en entraînement accéléré : quand une vague se termine, la suivante part, jusqu'à N générations.
```csharp
if (vagues.Generation >= generationsMax) Quitter();
else vagues.LancerVague();
```

Lancer l'entraînement (version compilée, sans fenêtre) :
```bash
SiegeEvolutif/Build/Linux/SiegeEvolutif.x86_64 -batchmode -nographics \
    -entrainement -graine 7 -generations 200 -defense mixte -vitesse 50
# témoin sans IA (population tirée au hasard à chaque vague) : ajouter -aleatoire
python3 analyse/courbes_apprentissage.py resultats/etape3-ag images/etape3
```

---

## Résultats du premier entraînement (graine 7, 200 générations, P = 20)

| Défense | Fitness moyenne AG (gén. 1-10 → 20 dernières) | Fitness moyenne au hasard | Arrivée AG | Arrivée au hasard | Gènes moyens AG à la fin (vie/vit/arm/rés) | Routes AG à la fin (N/C/S) |
|---|---|---|---|---|---|---|
| arbalètes | 1.96 → 2.28 | 1.46 | 86 % → 94 % | 57 % | 0.97 / 0.01 / 0.01 / 0.01 | 0.02 / 0.02 / 0.96 |
| canons | 1.51 → 2.01 | 0.70 | 62 % → 86 % | 12 % | 0.96 / 0.01 / 0.02 / 0.01 | 0.02 / 0.02 / 0.96 |
| givre | 2.16 → 2.36 | 2.00 | 98 % → 98 % | 92 % | 0.97 / 0.01 / 0.02 / 0.01 | 0.02 / 0.03 / 0.96 |
| mixte | 1.75 → 2.14 | 1.28 | 78 % → 93 % | 48 % | 0.88 / 0.07 / 0.04 / 0.01 | 0.04 / 0.94 / 0.03 |
| centre | 1.65 → 2.03 | 0.85 | 66 % → 91 % | 9 % | 0.57 / 0.41 / 0.01 / 0.01 | 0.03 / 0.02 / 0.95 |

![Courbes d'apprentissage, défense « centre »](../images/etape3/courbes-centre.png)

*Les autres courbes sont dans `images/etape3/`.*

**Ce qui marche**

- L'AG apprend contre toutes les défenses. La fitness moyenne monte en 10 à 20 générations, puis reste haute, loin au-dessus du témoin au hasard. Contre « centre », la moyenne passe de 0,85 (hasard) à 2,03, et le taux d'arrivée de 9 % à 91 %.
- La **route** est apprise très vite. Contre « centre », les attaquants abandonnent la route du centre (défendue) pour le Sud. Contre « mixte », ils prennent la route du centre, la plus courte.
- Contre « centre », la population garde un mélange **vie + vitesse** (0,57 / 0,41) : passer vite devant les tours rapporte autant que d'encaisser.
- Le même entraînement avec la même graine redonne exactement les mêmes CSV, même à une autre vitesse de simulation.

**Ce qu'il faut corriger à l'étape 4 (Test)**

- **Convergence vers « tout en vie »** : contre 4 défenses sur 5, la population finit à environ 97 % de vie. Deux causes :
  1. le terme 0,5 × dégâts à la base récompense directement la vie ;
  2. les défenses préparées (8 tours, 2 ou 3 par route) sont trop faibles. Contre « arbalètes », toute la vague passe par le Sud et déborde les 2 tours de cette route : le champion ne reçoit aucun coup.
- L'armure et la résistance ne sont presque jamais choisies. Il faut des défenses qui couvrent les 3 routes et des tours plus fortes pour qu'elles deviennent utiles.
- La **diversité** s'effondre : avec P = 20 et un tournoi k = 3, la population se ressemble après 20 générations. À tester : plus de mutation, P = 40, ou un tournoi k = 2.
- La fitness de chaque génome n'est mesurée qu'**une seule fois**, mais une vague contient du hasard (± 10 % de dégâts, ordre d'apparition). Un élite peut avoir eu de la chance.
