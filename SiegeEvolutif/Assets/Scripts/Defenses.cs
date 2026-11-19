using UnityEngine;

/// <summary>
/// Défenses fixes préparées à l'avance pour l'entraînement accéléré (sans joueur)
/// et pour la démo. Chacune met une pression de sélection différente.
/// </summary>
public static class Defenses
{
    public struct Placement
    {
        public TypeTour type; public Vector2Int c;
        public Placement(TypeTour t, int x, int y) { type = t; c = new Vector2Int(x, y); }
    }

    // 8 emplacements répartis sur les 3 routes (nord, centre, sud).
    static readonly Vector2Int[] REPARTIS =
    {
        new Vector2Int(5, 8), new Vector2Int(10, 6), new Vector2Int(16, 8),   // centre
        new Vector2Int(5, 11), new Vector2Int(11, 10), new Vector2Int(17, 11), // nord
        new Vector2Int(7, 4), new Vector2Int(15, 4),                           // sud
    };

    // 8 emplacements serrés autour de la route du centre seulement.
    static readonly Vector2Int[] CENTRE =
    {
        new Vector2Int(4, 6), new Vector2Int(7, 8), new Vector2Int(10, 6), new Vector2Int(13, 8),
        new Vector2Int(16, 6), new Vector2Int(19, 8), new Vector2Int(22, 6), new Vector2Int(22, 8),
    };

    // Passages obligés : l'entrée (x 0 à 2) et la sortie (x 21 à 23) sont communes
    // aux 3 routes. Une tour placée là touche tous les attaquants, quelle que soit
    // leur route : plus de trou à exploiter.
    static readonly Placement[] PASSAGES =
    {
        new Placement(TypeTour.Givre, 3, 6), new Placement(TypeTour.Canon, 1, 8),
        new Placement(TypeTour.Arbalete, 1, 6), new Placement(TypeTour.Arbalete, 20, 8),
        new Placement(TypeTour.Arbalete, 20, 6),
    };

    public static readonly string[] Noms = { "arbaletes", "canons", "givre", "mixte", "centre", "forte" };

    public static string Description(string nom) => nom switch
    {
        "arbaletes" => "8 arbalètes réparties (favorise l'armure)",
        "canons" => "8 canons répartis (favorise la vitesse)",
        "givre" => "4 givres + 4 arbalètes (favorise la résistance et la vie)",
        "mixte" => "3 arbalètes, 3 canons, 2 givres répartis",
        "centre" => "8 arbalètes et canons sur la route du centre (favorise les autres routes)",
        "forte" => "mixte + 5 tours aux passages obligés (entrée et sortie communes aux 3 routes)",
        _ => "aucune tour",
    };

    public static Placement[] Obtenir(string nom)
    {
        switch (nom)
        {
            case "arbaletes": return Toutes(REPARTIS, TypeTour.Arbalete);
            case "canons": return Toutes(REPARTIS, TypeTour.Canon);
            case "givre":
                return Alterner(REPARTIS, TypeTour.Givre, TypeTour.Arbalete);
            case "mixte":
                return new[]
                {
                    new Placement(TypeTour.Arbalete, 5, 8), new Placement(TypeTour.Canon, 10, 6),
                    new Placement(TypeTour.Givre, 16, 8), new Placement(TypeTour.Arbalete, 5, 11),
                    new Placement(TypeTour.Canon, 11, 10), new Placement(TypeTour.Givre, 17, 11),
                    new Placement(TypeTour.Arbalete, 7, 4), new Placement(TypeTour.Canon, 15, 4),
                };
            case "centre": return Alterner(CENTRE, TypeTour.Arbalete, TypeTour.Canon);
            case "forte":
            {
                var mixte = Obtenir("mixte");
                var p = new Placement[mixte.Length + PASSAGES.Length];
                mixte.CopyTo(p, 0);
                PASSAGES.CopyTo(p, mixte.Length);
                return p;
            }
            default: return new Placement[0];
        }
    }

    static Placement[] Toutes(Vector2Int[] cases, TypeTour t)
    {
        var p = new Placement[cases.Length];
        for (int i = 0; i < cases.Length; i++) p[i] = new Placement(t, cases[i].x, cases[i].y);
        return p;
    }

    static Placement[] Alterner(Vector2Int[] cases, TypeTour a, TypeTour b)
    {
        var p = new Placement[cases.Length];
        for (int i = 0; i < cases.Length; i++) p[i] = new Placement(i % 2 == 0 ? a : b, cases[i].x, cases[i].y);
        return p;
    }
}
