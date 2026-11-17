using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Algorithme génétique codé à la main (étape 3). Reçoit la population qui
/// vient d'être évaluée (fitness remplie par la vague) et fabrique la suivante :
///   1. élitisme : les meilleurs passent tels quels ;
///   2. sélection par tournoi (k individus tirés au hasard, le meilleur gagne) ;
///   3. croisement uniforme (chaque gène vient d'un parent ou de l'autre), puis
///      renormalisation du budget ;
///   4. mutation gaussienne de chaque gène (Box-Muller), puis renormalisation ;
///      la route change parfois au hasard.
/// Tous les tirages passent par UnityEngine.Random : même graine = même évolution.
/// </summary>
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

    /// <summary>Tire k individus au hasard (avec remise) et garde le meilleur.</summary>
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

    /// <summary>Croisement uniforme : chaque gène (et la route) vient d'un des deux parents.</summary>
    Genome Croiser(Genome a, Genome b)
    {
        var enfant = new Genome();
        for (int i = 0; i < Genome.NB_GENES; i++)
            enfant.budget[i] = Random.value < 0.5f ? a.budget[i] : b.budget[i];
        enfant.route = Random.value < 0.5f ? a.route : b.route;
        enfant.Normaliser(); // la somme n'est plus 1 après le mélange
        return enfant;
    }

    /// <summary>Bruit gaussien sur certains gènes, puis renormalisation ; route changée parfois.</summary>
    void Muter(Genome g)
    {
        for (int i = 0; i < Genome.NB_GENES; i++)
            if (Random.value < tauxMutation)
                g.budget[i] += Gauss() * ecartTypeMutation;
        g.Normaliser(); // coupe les gènes négatifs à 0 et ramène la somme à 1

        if (nbRoutes > 1 && Random.value < tauxChangementRoute)
            g.route = (g.route + Random.Range(1, nbRoutes)) % nbRoutes; // toujours une autre route
    }

    /// <summary>Loi normale centrée réduite par la transformée de Box-Muller.</summary>
    static float Gauss()
    {
        float u1 = Mathf.Max(1f - Random.value, 1e-7f); // évite log(0)
        float u2 = Random.value;
        return Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Cos(2f * Mathf.PI * u2);
    }
}
