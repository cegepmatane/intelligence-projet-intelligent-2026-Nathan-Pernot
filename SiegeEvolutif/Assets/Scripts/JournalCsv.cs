using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Écrit deux CSV par partie / entraînement :
///  - attaquants_*.csv : une ligne par attaquant (génome, caractéristiques, mesures, fitness) ;
///  - generations_*.csv : une ligne par vague (fitness max / moyenne / min, gènes moyens, routes).
/// Séparateur ',' et point décimal (CultureInfo.InvariantCulture).
/// </summary>
public class JournalCsv
{
    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    public string Dossier { get; }
    public string FichierAttaquants { get; }
    public string FichierGenerations { get; }

    public JournalCsv(string prefixe, int graine)
    {
        // Dans l'éditeur : <projet>/Resultats ; dans une version compilée : à côté de l'exécutable.
        Dossier = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Resultats"));
        Directory.CreateDirectory(Dossier);
        string horodatage = System.DateTime.Now.ToString("yyyyMMdd-HHmmss");
        string nom = $"{prefixe}_graine{graine}_{horodatage}";
        FichierAttaquants = Path.Combine(Dossier, $"attaquants_{nom}.csv");
        FichierGenerations = Path.Combine(Dossier, $"generations_{nom}.csv");

        File.WriteAllText(FichierAttaquants,
            "generation,id,g_vie,g_vitesse,g_armure,g_resistance,route," +
            "vie,vitesse,armure,resistance," +
            "distance,progression,atteint_base,degats_base,temps_survie," +
            "degats_arbalete,degats_canon,degats_givre,temps_ralenti,fitness\n");
        File.WriteAllText(FichierGenerations,
            "generation,fitness_max,fitness_moyenne,fitness_min,taux_arrivee,degats_base_total," +
            "moy_g_vie,moy_g_vitesse,moy_g_armure,moy_g_resistance,part_route0,part_route1,part_route2," +
            "nb_arbaletes,nb_canons,nb_givres\n");
    }

    public void EcrireVague(List<ResultatAttaquant> vague, int[] nbToursParType)
    {
        var sb = new StringBuilder();
        foreach (var r in vague)
        {
            var g = r.genome.budget;
            sb.AppendLine(string.Join(",",
                r.generation.ToString(C), r.id.ToString(C),
                F(g[0]), F(g[1]), F(g[2]), F(g[3]), r.genome.route.ToString(C),
                F(r.carac.vie), F(r.carac.vitesse), F(r.carac.armure), F(r.carac.resistance),
                F(r.distance), F(r.progression), r.atteintBase ? "1" : "0", F(r.degatsBase), F(r.tempsSurvie),
                F(r.degatsRecusParTour[0]), F(r.degatsRecusParTour[1]), F(r.degatsRecusParTour[2]),
                F(r.tempsRalenti), F(r.fitness)));
        }
        File.AppendAllText(FichierAttaquants, sb.ToString());

        var s = Statistiques.De(vague);
        File.AppendAllText(FichierGenerations, string.Join(",",
            vague[0].generation.ToString(C), F(s.fitnessMax), F(s.fitnessMoyenne), F(s.fitnessMin),
            F(s.tauxArrivee), F(s.degatsBase),
            F(s.genesMoyens[0]), F(s.genesMoyens[1]), F(s.genesMoyens[2]), F(s.genesMoyens[3]),
            F(s.partRoutes[0]), F(s.partRoutes[1]), F(s.partRoutes[2]),
            nbToursParType[0].ToString(C), nbToursParType[1].ToString(C), nbToursParType[2].ToString(C)) + "\n");
    }

    static string F(float v) => v.ToString("0.####", C);
}

/// <summary>Résumé d'une vague (sert au CSV et au panneau du jeu).</summary>
public class Statistiques
{
    public int generation;
    public float fitnessMax, fitnessMoyenne, fitnessMin, tauxArrivee, degatsBase;
    public float[] genesMoyens = new float[Genome.NB_GENES];
    public float[] partRoutes = new float[3];
    public ResultatAttaquant meilleur;

    public static Statistiques De(List<ResultatAttaquant> vague)
    {
        var s = new Statistiques
        {
            generation = vague[0].generation,
            fitnessMax = vague.Max(r => r.fitness),
            fitnessMoyenne = vague.Average(r => r.fitness),
            fitnessMin = vague.Min(r => r.fitness),
            tauxArrivee = vague.Count(r => r.atteintBase) / (float)vague.Count,
            degatsBase = vague.Sum(r => r.degatsBase),
            meilleur = vague.OrderByDescending(r => r.fitness).First(),
        };
        foreach (var r in vague)
        {
            for (int i = 0; i < Genome.NB_GENES; i++) s.genesMoyens[i] += r.genome.budget[i] / vague.Count;
            if (r.genome.route < s.partRoutes.Length) s.partRoutes[r.genome.route] += 1f / vague.Count;
        }
        return s;
    }
}
