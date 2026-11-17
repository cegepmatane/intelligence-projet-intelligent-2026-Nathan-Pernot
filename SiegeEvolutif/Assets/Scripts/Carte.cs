using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Carte en grille (Tilemap) avec 3 routes de longueurs différentes entre
/// l'entrée (à gauche) et la base (à droite). Les cases hors route sont
/// constructibles.
/// </summary>
public class Carte : MonoBehaviour
{
    public const int LARGEUR = 24, HAUTEUR = 14;

    // Coins de chaque route, en cases. Départ commun (0,7), arrivée commune (23,7).
    static readonly Vector2Int[][] COINS =
    {
        // Route 0 : nord, longue (serpente)
        new[] { V(0,7), V(2,7), V(2,12), V(8,12), V(8,9), V(13,9), V(13,12), V(21,12), V(21,7), V(23,7) },
        // Route 1 : centre, courte (tout droit)
        new[] { V(0,7), V(23,7) },
        // Route 2 : sud, moyenne
        new[] { V(0,7), V(2,7), V(2,3), V(21,3), V(21,7), V(23,7) },
    };
    public static readonly string[] NomsRoutes = { "Nord", "Centre", "Sud" };

    static readonly Color COULEUR_HERBE = new Color(0.33f, 0.52f, 0.3f);
    static readonly Color COULEUR_HERBE_2 = new Color(0.3f, 0.48f, 0.28f);
    static readonly Color COULEUR_ROUTE = new Color(0.72f, 0.62f, 0.45f);

    public int NbRoutes => COINS.Length;
    public Vector2[][] PointsDePassage { get; private set; }
    public float[] Longueurs { get; private set; }
    public Vector2 PositionBase => Centre(V(LARGEUR - 1, 7));

    readonly HashSet<Vector2Int> casesRoute = new HashSet<Vector2Int>();
    readonly Dictionary<Vector2Int, Tour> tours = new Dictionary<Vector2Int, Tour>();

    static Vector2Int V(int x, int y) => new Vector2Int(x, y);
    public static Vector2 Centre(Vector2Int c) => new Vector2(c.x + 0.5f, c.y + 0.5f);
    public static Vector2Int CaseDe(Vector2 monde) => new Vector2Int(Mathf.FloorToInt(monde.x), Mathf.FloorToInt(monde.y));

    public void Construire()
    {
        PointsDePassage = new Vector2[COINS.Length][];
        Longueurs = new float[COINS.Length];
        for (int r = 0; r < COINS.Length; r++)
        {
            var pts = new Vector2[COINS[r].Length];
            for (int i = 0; i < pts.Length; i++) pts[i] = Centre(COINS[r][i]);
            PointsDePassage[r] = pts;
            for (int i = 1; i < pts.Length; i++) Longueurs[r] += Vector2.Distance(pts[i - 1], pts[i]);
            MarquerCasesRoute(COINS[r]);
        }
        DessinerTilemap();
    }

    void MarquerCasesRoute(Vector2Int[] coins)
    {
        for (int i = 1; i < coins.Length; i++)
        {
            Vector2Int a = coins[i - 1], b = coins[i];
            var pas = new Vector2Int(System.Math.Sign(b.x - a.x), System.Math.Sign(b.y - a.y));
            for (var c = a; c != b; c += pas) casesRoute.Add(c);
            casesRoute.Add(b);
        }
    }

    void DessinerTilemap()
    {
        var grille = new GameObject("Grille", typeof(Grid));
        grille.transform.SetParent(transform, false);
        var goTm = new GameObject("Sol", typeof(Tilemap), typeof(TilemapRenderer));
        goTm.transform.SetParent(grille.transform, false);
        var tm = goTm.GetComponent<Tilemap>();
        goTm.GetComponent<TilemapRenderer>().sortingOrder = -10;

        Tile herbe = Tuile(COULEUR_HERBE), herbe2 = Tuile(COULEUR_HERBE_2), route = Tuile(COULEUR_ROUTE);
        for (int x = 0; x < LARGEUR; x++)
            for (int y = 0; y < HAUTEUR; y++)
            {
                var c = V(x, y);
                tm.SetTile(new Vector3Int(x, y, 0), casesRoute.Contains(c) ? route : ((x + y) % 2 == 0 ? herbe : herbe2));
            }

        // Entrée et base
        var entree = new GameObject("Entree");
        entree.transform.SetParent(transform, false);
        entree.transform.position = Centre(V(0, 7));
        Formes.AjouterSprite(entree, Formes.Carre, new Color(0.5f, 0.1f, 0.1f), -5);
    }

    static Tile Tuile(Color c)
    {
        var t = ScriptableObject.CreateInstance<Tile>();
        t.sprite = Formes.Carre;
        t.color = c;
        return t;
    }

    public bool DansLaCarte(Vector2Int c) => c.x >= 0 && c.y >= 0 && c.x < LARGEUR && c.y < HAUTEUR;

    public bool EstConstructible(Vector2Int c) =>
        DansLaCarte(c) && !casesRoute.Contains(c) && !tours.ContainsKey(c);

    public bool AUneTour(Vector2Int c) => tours.ContainsKey(c);

    public void EnregistrerTour(Vector2Int c, Tour t) => tours[c] = t;

    public Tour RetirerTour(Vector2Int c)
    {
        if (!tours.TryGetValue(c, out var t)) return null;
        tours.Remove(c);
        return t;
    }

    public IEnumerable<Tour> Tours => tours.Values;
}
