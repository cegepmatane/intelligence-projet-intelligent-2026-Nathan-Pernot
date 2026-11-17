using UnityEngine;

/// <summary>
/// Conversion génome -> caractéristiques de jeu. Fichier .asset modifiable
/// dans l'éditeur pour équilibrer sans toucher au code.
/// </summary>
[CreateAssetMenu(menuName = "Siege Evolutif/Reglages attaquant")]
public class ReglagesAttaquant : ScriptableObject
{
    [Header("vie = vieBase + vieParGene x g_vie")]
    public float vieBase = 40f;
    public float vieParGene = 160f;

    [Header("vitesse (cases/s) = vitesseBase + vitesseParGene x g_vitesse")]
    public float vitesseBase = 1f;
    public float vitesseParGene = 3f;

    // Armure fixe : chaque coup perd « armure » points de dégâts (minimum
    // partMinimaleDegats du coup). Elle contre les petits coups rapides
    // (arbalète) mais peu les gros coups (canon). Une armure en pourcentage
    // (première version, 60 % x g_armure) ne valait jamais le budget mis en vie.
    [Header("armure (points retirés à chaque coup) = armurePointsMax x g_armure")]
    public float armurePointsMax = 10f;
    [Range(0f, 1f)] public float partMinimaleDegats = 0.15f;

    [Header("résistance (part du ralentissement bloquée) = resistanceMax x g_resistance")]
    [Range(0f, 1f)] public float resistanceMax = 0.7f;

    public float VieMaxPossible => vieBase + vieParGene;

    public Caracteristiques Convertir(Genome g)
    {
        return new Caracteristiques
        {
            vie = vieBase + vieParGene * g.budget[Genome.VIE],
            vitesse = vitesseBase + vitesseParGene * g.budget[Genome.VITESSE],
            armure = armurePointsMax * g.budget[Genome.ARMURE],
            resistance = resistanceMax * g.budget[Genome.RESISTANCE],
            partMinimaleDegats = partMinimaleDegats,
        };
    }
}

public struct Caracteristiques
{
    public float vie, vitesse, armure, resistance;
    public float partMinimaleDegats; // réglage commun, copié pour l'attaquant
}
