using System.Globalization;
using UnityEngine;

/// <summary>
/// Génome d'un attaquant : 4 gènes réels qui répartissent un budget (somme = 1)
/// entre vie, vitesse, armure et résistance, plus 1 gène entier pour la route.
/// </summary>
[System.Serializable]
public class Genome
{
    public const int VIE = 0, VITESSE = 1, ARMURE = 2, RESISTANCE = 3;
    public const int NB_GENES = 4;
    public static readonly string[] NomsGenes = { "vie", "vitesse", "armure", "resistance" };

    public float[] budget = new float[NB_GENES];
    public int route;

    /// <summary>Calculée à la fin de la vague (voir Fitness.cs).</summary>
    public float fitness;

    /// <summary>Génome tiré au hasard : chaque gène dans [0, 1], puis normalisé.</summary>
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

    /// <summary>Lit « vie,vitesse,armure,resistance,route » (ex. 0.6,0.4,0,0,2), puis normalise.</summary>
    public static Genome Lire(string texte)
    {
        var morceaux = texte.Split(',');
        if (morceaux.Length != NB_GENES + 1)
            throw new System.FormatException($"Génome attendu : {NB_GENES} gènes + route, reçu « {texte} »");
        var g = new Genome();
        for (int i = 0; i < NB_GENES; i++)
            g.budget[i] = float.Parse(morceaux[i], CultureInfo.InvariantCulture);
        g.route = int.Parse(morceaux[NB_GENES], CultureInfo.InvariantCulture);
        g.Normaliser();
        return g;
    }

    public Genome Copie()
    {
        var g = new Genome { route = route, fitness = fitness };
        System.Array.Copy(budget, g.budget, NB_GENES);
        return g;
    }

    /// <summary>Indice du gène le plus fort (sert à colorer l'attaquant).</summary>
    public int GeneDominant()
    {
        int meilleur = 0;
        for (int i = 1; i < NB_GENES; i++)
            if (budget[i] > budget[meilleur]) meilleur = i;
        return meilleur;
    }

    public override string ToString()
    {
        var c = CultureInfo.InvariantCulture;
        return string.Format(c, "(vie {0:0.00}; vit {1:0.00}; arm {2:0.00}; res {3:0.00}) route {4}",
            budget[VIE], budget[VITESSE], budget[ARMURE], budget[RESISTANCE], route);
    }
}
