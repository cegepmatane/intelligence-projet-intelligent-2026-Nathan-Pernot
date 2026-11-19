using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Une vague = une génération. Fait apparaître la population (ordre mélangé,
/// intervalle un peu aléatoire), attend que tous les attaquants soient morts
/// ou arrivés, calcule la fitness, écrit le CSV, puis prépare la population
/// suivante.
///
/// ProchainePopulation : l'algorithme génétique (Evolution.cs) par défaut, ou un
/// tirage au hasard (témoin sans IA de l'étape 2, option -aleatoire).
/// </summary>
public class GestionnaireDeVagues : MonoBehaviour
{
    public int taillePopulation = 20;
    public float intervalleApparition = 0.5f;
    public float variationIntervalle = 0.3f;

    /// <summary>Fabrique la population suivante à partir de la vague évaluée.</summary>
    public System.Func<List<Genome>, List<Genome>> ProchainePopulation;

    public int Generation { get; private set; }
    public bool VagueEnCours { get; private set; }
    public int Restants => restants;
    public List<Genome> Population { get; private set; }
    public Statistiques DerniereStat { get; private set; }
    public readonly List<Statistiques> Historique = new List<Statistiques>();
    public event System.Action<Statistiques> VagueTerminee;
    public event System.Action<Attaquant> AttaquantTue;

    Carte carte;
    BaseJoueur baseJoueur;
    ReglagesAttaquant reglages;
    JournalCsv journal;
    readonly List<ResultatAttaquant> resultats = new List<ResultatAttaquant>();
    int restants;

    public void Initialiser(Carte c, BaseJoueur b, ReglagesAttaquant r, JournalCsv j)
    {
        carte = c; baseJoueur = b; reglages = r; journal = j;
        Population = PopulationAleatoire();
        ProchainePopulation ??= _ => PopulationAleatoire();
    }

    /// <summary>Remplace la population de la prochaine vague (ex. : rejouer un champion).</summary>
    public void DefinirPopulation(List<Genome> p) { if (!VagueEnCours) Population = p; }

    public List<Genome> PopulationAleatoire()
    {
        var p = new List<Genome>(taillePopulation);
        for (int i = 0; i < taillePopulation; i++) p.Add(Genome.Aleatoire(carte.NbRoutes));
        return p;
    }

    public void LancerVague()
    {
        if (VagueEnCours) return;
        StartCoroutine(Vague());
    }

    IEnumerator Vague()
    {
        VagueEnCours = true;
        Generation++;
        resultats.Clear();
        restants = Population.Count;

        // Ordre d'apparition mélangé (Fisher-Yates).
        var ordre = new List<int>(Population.Count);
        for (int i = 0; i < Population.Count; i++) ordre.Add(i);
        for (int i = ordre.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (ordre[i], ordre[j]) = (ordre[j], ordre[i]);
        }

        // Tout se passe au pas fixe de la physique (WaitForFixedUpdate) : le
        // résultat ne dépend pas du nombre d'images par seconde ni de Time.timeScale,
        // ce qui permet de refaire un entraînement à l'identique avec la même graine.
        var pasFixe = new WaitForFixedUpdate();
        foreach (int i in ordre)
        {
            FaireApparaitre(Population[i], i);
            float prochain = Time.time + intervalleApparition + Random.Range(0f, variationIntervalle);
            while (Time.time < prochain) yield return pasFixe;
        }
        while (restants > 0) yield return pasFixe;

        float degatsMax = reglages.VieMaxPossible;
        foreach (var r in resultats)
        {
            r.fitness = Fitness.Calculer(r, degatsMax);
            r.genome.fitness = r.fitness;
        }
        resultats.Sort((a, b) => a.id.CompareTo(b.id));

        var nbTours = new int[3];
        foreach (var t in carte.Tours) nbTours[(int)t.Reglages.type]++;
        journal?.EcrireVague(resultats, nbTours);

        DerniereStat = Statistiques.De(resultats);
        Historique.Add(DerniereStat);
        Population = ProchainePopulation(Population);
        VagueEnCours = false;
        VagueTerminee?.Invoke(DerniereStat);
    }

    void FaireApparaitre(Genome g, int id)
    {
        var go = new GameObject($"Attaquant G{Generation}-{id}");
        go.transform.SetParent(transform, false);
        var a = go.AddComponent<Attaquant>();
        var r = new ResultatAttaquant { generation = Generation, id = id, genome = g };
        a.Initialiser(r, reglages.Convertir(g), carte.PointsDePassage[g.route], carte.Longueurs[g.route],
            baseJoueur, QuandTermine);
    }

    void QuandTermine(Attaquant a)
    {
        resultats.Add(a.Resultat);
        restants--;
        if (!a.Resultat.atteintBase) AttaquantTue?.Invoke(a);
    }
}
