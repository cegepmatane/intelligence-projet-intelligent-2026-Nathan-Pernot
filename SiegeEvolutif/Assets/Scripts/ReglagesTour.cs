using UnityEngine;

public enum TypeTour { Arbalete = 0, Canon = 1, Givre = 2 }

/// <summary>Réglages d'un type de tour (un fichier .asset par type).</summary>
[CreateAssetMenu(menuName = "Siege Evolutif/Reglages tour")]
public class ReglagesTour : ScriptableObject
{
    public TypeTour type;
    public string nom = "Tour";
    public int cout = 50;
    public Color couleur = Color.white;

    [Header("Tir")]
    public float portee = 2.5f;          // en cases
    public float cadence = 1f;           // tirs par seconde
    public float degats = 10f;
    [Range(0f, 0.5f)] public float variationDegats = 0.1f; // +/- 10 % au hasard

    [Header("Zone (0 = une seule cible ; Givre : toutes les cibles à portée)")]
    public float rayonZone = 0f;
    public bool toucheToutesLesCiblesAPortee = false;

    [Header("Armure : part des points d'armure ignorée par cette tour")]
    [Range(0f, 1f)] public float percementArmure = 0f;

    [Header("Ralentissement (Givre)")]
    [Range(0f, 1f)] public float ralentissement = 0f; // 0,5 = vitesse divisée par 2
    public float dureeRalenti = 0f;

    public static ReglagesTour ParDefaut(TypeTour type)
    {
        var r = CreateInstance<ReglagesTour>();
        r.type = type;
        r.name = type.ToString();
        switch (type)
        {
            case TypeTour.Arbalete:
                r.nom = "Arbalète"; r.cout = 50; r.couleur = new Color(0.95f, 0.75f, 0.2f);
                r.portee = 2.5f; r.cadence = 2.5f; r.degats = 8f;
                break;
            case TypeTour.Canon:
                r.nom = "Canon"; r.cout = 90; r.couleur = new Color(0.35f, 0.35f, 0.4f);
                r.portee = 2.2f; r.cadence = 0.6f; r.degats = 30f;
                r.rayonZone = 1.0f; r.percementArmure = 0.7f;
                break;
            case TypeTour.Givre:
                r.nom = "Givre"; r.cout = 70; r.couleur = new Color(0.45f, 0.8f, 1f);
                r.portee = 2.0f; r.cadence = 1f; r.degats = 2f;
                r.toucheToutesLesCiblesAPortee = true;
                r.ralentissement = 0.65f; r.dureeRalenti = 2f;
                break;
        }
        return r;
    }
}
