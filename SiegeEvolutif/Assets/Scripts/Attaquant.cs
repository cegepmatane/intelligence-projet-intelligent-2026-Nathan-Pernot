using UnityEngine;

/// <summary>Mesures d'un attaquant pendant sa vague (une ligne du CSV).</summary>
[System.Serializable]
public class ResultatAttaquant
{
    public int generation, id;
    public Genome genome;
    public Caracteristiques carac;
    public float distance;        // cases parcourues sur sa route
    public float progression;     // distance / longueur de la route (0 à 1)
    public bool atteintBase;
    public float degatsBase;      // vie restante à l'arrivée = dégâts faits à la base
    public float tempsSurvie;     // secondes (temps de jeu) entre l'apparition et la fin
    public float[] degatsRecusParTour = new float[3]; // après armure, par TypeTour
    public float tempsRalenti;    // secondes passées ralenti
    public float fitness;
}

/// <summary>
/// Attaquant : lit son génome au départ, suit les points de passage de sa route,
/// subit les tours (armure / résistance), et note ses mesures pour la fitness.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Attaquant : MonoBehaviour
{
    public static readonly Color[] CouleursGenes =
    {
        new Color(0.9f, 0.2f, 0.2f),  // vie : rouge
        new Color(0.3f, 0.95f, 0.3f), // vitesse : vert
        new Color(0.6f, 0.6f, 0.6f),  // armure : gris
        new Color(0.25f, 0.45f, 1f),  // résistance : bleu
    };

    public ResultatAttaquant Resultat { get; private set; }
    public bool Termine { get; private set; }
    public float Vie { get; private set; }
    public float Progression => Resultat.progression;

    Caracteristiques c;
    Vector2[] points;
    float longueurRoute;
    int prochainPoint = 1;
    float facteurRalenti = 1f, finRalenti;
    float tempsApparition;
    Rigidbody2D rb;
    Transform barreVie;
    System.Action<Attaquant> surFin;
    BaseJoueur baseJoueur;

    public void Initialiser(ResultatAttaquant resultat, Caracteristiques carac, Vector2[] pointsRoute,
        float longueur, BaseJoueur cible, System.Action<Attaquant> quandTermine)
    {
        Resultat = resultat;
        c = carac;
        Resultat.carac = carac;
        Vie = c.vie;
        points = pointsRoute;
        longueurRoute = longueur;
        baseJoueur = cible;
        surFin = quandTermine;
        tempsApparition = Time.time;

        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.position = points[0];
        transform.position = points[0];
        GetComponent<CircleCollider2D>().radius = 0.5f;

        // Taille selon la vie, couleur selon le gène dominant.
        float taille = Mathf.Lerp(0.35f, 0.7f, resultat.genome.budget[Genome.VIE]);
        transform.localScale = Vector3.one * taille;
        Formes.AjouterSprite(gameObject, Formes.Disque, CouleursGenes[resultat.genome.GeneDominant()], 10);

        var fond = new GameObject("FondVie");
        fond.transform.SetParent(transform, false);
        fond.transform.localPosition = new Vector3(0, 0.75f, 0);
        fond.transform.localScale = new Vector3(1f, 0.15f, 1);
        Formes.AjouterSprite(fond, Formes.Carre, Color.black, 11);
        var barre = new GameObject("BarreVie");
        barre.transform.SetParent(fond.transform, false);
        Formes.AjouterSprite(barre, Formes.Carre, Color.green, 12);
        barreVie = barre.transform;
    }

    void FixedUpdate()
    {
        if (Termine) return;

        if (facteurRalenti < 1f)
        {
            Resultat.tempsRalenti += Time.fixedDeltaTime;
            if (Time.time >= finRalenti) facteurRalenti = 1f;
        }

        float reste = c.vitesse * facteurRalenti * Time.fixedDeltaTime;
        Vector2 pos = rb.position;
        while (reste > 0f && prochainPoint < points.Length)
        {
            Vector2 cible = points[prochainPoint];
            Vector2 nouvelle = Vector2.MoveTowards(pos, cible, reste);
            float fait = Vector2.Distance(pos, nouvelle);
            reste -= fait;
            Resultat.distance += fait;
            pos = nouvelle;
            if (pos == cible) prochainPoint++;
            if (fait <= 0f) break;
        }
        rb.MovePosition(pos);
        Resultat.progression = Mathf.Clamp01(Resultat.distance / longueurRoute);

        if (prochainPoint >= points.Length) ArriverALaBase();
    }

    /// <summary>
    /// Dégâts bruts d'une tour moins les points d'armure (réduits par le percement
    /// de la tour), avec un minimum de partMinimaleDegats du coup.
    /// </summary>
    public void RecevoirDegats(float brut, ReglagesTour source)
    {
        if (Termine) return;
        float armure = c.armure * (1f - source.percementArmure);
        float apresArmure = Mathf.Max(brut * c.partMinimaleDegats, brut - armure);
        float reel = Mathf.Min(Vie, apresArmure);
        Vie -= reel;
        Resultat.degatsRecusParTour[(int)source.type] += reel;
        if (barreVie != null)
        {
            float f = Mathf.Clamp01(Vie / c.vie);
            barreVie.localScale = new Vector3(f, 1, 1);
            barreVie.localPosition = new Vector3((f - 1f) / 2f, 0, 0);
        }
        if (Vie <= 0f) Finir();
    }

    /// <summary>Ralentissement réduit par la résistance.</summary>
    public void Ralentir(float force, float duree)
    {
        if (Termine) return;
        float effectif = force * (1f - c.resistance);
        facteurRalenti = Mathf.Min(facteurRalenti, 1f - effectif);
        finRalenti = Mathf.Max(finRalenti, Time.time + duree);
    }

    void ArriverALaBase()
    {
        Resultat.atteintBase = true;
        Resultat.progression = 1f;
        Resultat.degatsBase = Vie;
        baseJoueur.Endommager(Vie);
        Finir();
    }

    void Finir()
    {
        if (Termine) return;
        Termine = true;
        Resultat.tempsSurvie = Time.time - tempsApparition;
        surFin?.Invoke(this);
        Destroy(gameObject);
    }
}
