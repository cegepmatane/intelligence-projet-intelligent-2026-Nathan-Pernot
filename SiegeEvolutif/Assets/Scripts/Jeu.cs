using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Point d'entrée : construit l'univers (carte, base, vagues) et gère les deux modes.
///  - Jeu : le joueur place des tours avec son or, une génération par vague.
///  - Entraînement accéléré : défense fixe, base invincible, temps accéléré,
///    vagues enchaînées jusqu'à N générations, puis on quitte.
///
/// Ligne de commande (version compilée) :
///   -entrainement -graine 42 -generations 200 -defense mixte -vitesse 20
///   options : -aleatoire = témoin sans IA ;
///             -champion 0.6,0.4,0,0,2 = rejoue ce génome sans évolution ;
///             -degatsTours 1.5 = tours plus fortes (robustesse) ;
///             -population 40 -mutation 0.3 = réglages de l'algorithme génétique ;
///             -capture image.png -captureGeneration 150 -captureApres 8 ;
///             -changerDefense 8 centre = passe à la défense « centre » après la génération 8
///             (rejoue la démo en classe, où on appuie sur P entre deux vagues)
/// </summary>
public class Jeu : MonoBehaviour
{
    public enum Mode { Jeu, Entrainement }

    [Header("Réglages (fichiers .asset)")]
    public ReglagesAttaquant reglagesAttaquant;
    public ReglagesTour[] reglagesTours = new ReglagesTour[3]; // ordre : TypeTour

    [Header("Partie")]
    public Mode mode = Mode.Jeu;
    [Tooltip("0 = graine tirée de l'horloge")]
    public int graine = 0;
    public int orDepart = 300;
    public int orParAttaquantTue = 3;
    public int orParVague = 40;
    public float vieBase = 1000f;

    [Header("Entraînement accéléré")]
    public string defense = "mixte";
    public int generationsMax = 200;
    public float vitesseEntrainement = 20f;
    [Tooltip("Faux = vagues tirées au hasard (témoin sans IA, option -aleatoire)")]
    public bool algorithmeGenetique = true;

    [Tooltip("Rejoue ce génome (vie,vitesse,armure,resistance,route) à chaque vague, sans évolution (option -champion)")]
    public string genomeChampion = "";
    [Tooltip("Multiplie les dégâts de toutes les tours (test de robustesse, option -degatsTours)")]
    public float multiplicateurDegats = 1f;
    [Tooltip("Taille de la population (option -population)")]
    public int taillePopulation = 20;
    [Tooltip("Après cette génération, passe à defenseApres (0 = jamais, option -changerDefense)")]
    public int changerApres = 0;
    public string defenseApres = "centre";

    [Header("Algorithme génétique")]
    public Evolution evolution = new Evolution();

    // -capture fichier.png -captureApres 30 : capture d'écran 30 s (temps de jeu) après le début
    // de la vague -captureGeneration (1 par défaut), pour les fiches
    string captureFichier;
    float captureApres = 20f;
    int captureGeneration = 1; // -captureGeneration 150 : capture pendant la vague 150
    int generationVue;
    float debutVague;

    Carte carte;
    BaseJoueur baseJoueur;
    GestionnaireDeVagues vagues;
    JournalCsv journal;
    int or;
    TypeTour selection = TypeTour.Arbalete;
    bool vaguesAuto;
    int indicePreset = -1;
    float[] vitesses = { 1f, 2f, 4f, 10f };
    int indiceVitesse;
    GameObject curseur;
    LineRenderer cerclePortee;
    Camera cam;

    void Awake()
    {
        LireLigneDeCommande();
        if (graine == 0) graine = System.Environment.TickCount & 0x7fffffff;
        Random.InitState(graine);

        if (reglagesAttaquant == null) reglagesAttaquant = ScriptableObject.CreateInstance<ReglagesAttaquant>();
        for (int i = 0; i < 3; i++)
        {
            if (reglagesTours[i] == null) reglagesTours[i] = ReglagesTour.ParDefaut((TypeTour)i);
            if (!Mathf.Approximately(multiplicateurDegats, 1f))
            {
                reglagesTours[i] = Instantiate(reglagesTours[i]); // copie : l'asset ne change pas
                reglagesTours[i].degats *= multiplicateurDegats;
            }
        }
        bool champion = !string.IsNullOrEmpty(genomeChampion);

        cam = Camera.main;
        if (cam == null) cam = new GameObject("Camera", typeof(Camera)).GetComponent<Camera>();
        cam.orthographic = true;
        cam.backgroundColor = new Color(0.12f, 0.14f, 0.12f);
        cam.clearFlags = CameraClearFlags.SolidColor;

        carte = new GameObject("Carte").AddComponent<Carte>();
        carte.Construire();

        baseJoueur = new GameObject("Base").AddComponent<BaseJoueur>();
        baseJoueur.transform.position = carte.PositionBase;
        baseJoueur.Initialiser(vieBase, mode == Mode.Entrainement);

        string prefixe = mode == Mode.Entrainement
            ? $"{(champion ? "champion" : algorithmeGenetique ? "ag" : "aleatoire")}-{defense}" +
              (Mathf.Approximately(multiplicateurDegats, 1f) ? "" :
                  string.Format(CultureInfo.InvariantCulture, "-degats{0:0.##}", multiplicateurDegats)) +
              (taillePopulation == 20 ? "" : $"-p{taillePopulation}") +
              (Mathf.Approximately(evolution.tauxMutation, 0.15f) ? "" :
                  string.Format(CultureInfo.InvariantCulture, "-m{0:0.##}", evolution.tauxMutation)) +
              (changerApres > 0 ? $"-puis{changerApres}{defenseApres}" : "")
            : "jeu";
        journal = new JournalCsv(prefixe, graine);

        vagues = new GameObject("Vagues").AddComponent<GestionnaireDeVagues>();
        vagues.taillePopulation = taillePopulation;
        evolution.nbRoutes = carte.NbRoutes;
        if (champion) vagues.ProchainePopulation = _ => Clones(Genome.Lire(genomeChampion));
        else if (algorithmeGenetique) vagues.ProchainePopulation = evolution.NouvelleGeneration;
        vagues.Initialiser(carte, baseJoueur, reglagesAttaquant, journal);
        if (champion) vagues.DefinirPopulation(Clones(Genome.Lire(genomeChampion)));
        vagues.VagueTerminee += QuandVagueTerminee;
        vagues.AttaquantTue += _ => or += orParAttaquantTue;

        or = orDepart;
        if (mode == Mode.Entrainement)
        {
            ChargerDefense(defense);
            Time.timeScale = vitesseEntrainement;
            Time.maximumDeltaTime = 1f; // laisse plusieurs pas fixes par image
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            Debug.Log($"[Entrainement] graine={graine} defense={defense} generations={generationsMax} " +
                      $"vitesse=x{vitesseEntrainement}\nCSV : {journal.FichierGenerations}");
            vagues.LancerVague();
        }
        else CreerCurseur();
    }

    void LireLigneDeCommande()
    {
        string[] a = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < a.Length; i++)
        {
            string suivant = i + 1 < a.Length ? a[i + 1] : null;
            switch (a[i])
            {
                case "-entrainement": mode = Mode.Entrainement; break;
                case "-aleatoire": algorithmeGenetique = false; break;
                case "-champion": if (suivant != null) genomeChampion = suivant; break;
                case "-population": int.TryParse(suivant, out taillePopulation); break;
                case "-mutation":
                    float.TryParse(suivant, NumberStyles.Float, CultureInfo.InvariantCulture, out evolution.tauxMutation);
                    break;
                case "-degatsTours":
                    float.TryParse(suivant, NumberStyles.Float, CultureInfo.InvariantCulture, out multiplicateurDegats);
                    break;
                case "-graine": int.TryParse(suivant, out graine); break;
                case "-generations": int.TryParse(suivant, out generationsMax); break;
                case "-defense": if (suivant != null) defense = suivant; break;
                case "-changerDefense":
                    int.TryParse(suivant, out changerApres);
                    if (i + 2 < a.Length) defenseApres = a[i + 2];
                    break;
                case "-capture": captureFichier = suivant; break;
                case "-captureGeneration": int.TryParse(suivant, out captureGeneration); break;
                case "-captureApres":
                    float.TryParse(suivant, NumberStyles.Float, CultureInfo.InvariantCulture, out captureApres);
                    break;
                case "-vitesse":
                    float.TryParse(suivant, NumberStyles.Float, CultureInfo.InvariantCulture, out vitesseEntrainement);
                    break;
            }
        }
    }

    void QuandVagueTerminee(Statistiques s)
    {
        or += orParVague;
        Debug.Log(string.Format(CultureInfo.InvariantCulture,
            "[Generation {0}] fitness max {1:0.000} moy {2:0.000} min {3:0.000} | arrivee {4:P0} | " +
            "genes moy vie {5:0.00} vit {6:0.00} arm {7:0.00} res {8:0.00} | routes {9:0.00}/{10:0.00}/{11:0.00}",
            s.generation, s.fitnessMax, s.fitnessMoyenne, s.fitnessMin, s.tauxArrivee,
            s.genesMoyens[0], s.genesMoyens[1], s.genesMoyens[2], s.genesMoyens[3],
            s.partRoutes[0], s.partRoutes[1], s.partRoutes[2]));

        if (mode == Mode.Entrainement)
        {
            if (vagues.Generation >= generationsMax) Quitter();
            else
            {
                if (vagues.Generation == changerApres) ChargerDefense(defenseApres);
                vagues.LancerVague();
            }
        }
        else if (vaguesAuto && !baseJoueur.Detruite) vagues.LancerVague();
    }

    /// <summary>Une vague entière du même génome (test de robustesse du champion).</summary>
    System.Collections.Generic.List<Genome> Clones(Genome g)
    {
        var p = new System.Collections.Generic.List<Genome>(vagues.taillePopulation);
        for (int i = 0; i < vagues.taillePopulation; i++) p.Add(g.Copie());
        return p;
    }

    void Quitter()
    {
        Debug.Log($"[Entrainement] termine apres {vagues.Generation} generations. CSV : {journal.Dossier}");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Tours ----------

    bool PlacerTour(TypeTour type, Vector2Int c, bool payer)
    {
        var r = reglagesTours[(int)type];
        if (!carte.EstConstructible(c) || (payer && or < r.cout)) return false;
        if (payer) or -= r.cout;
        var go = new GameObject($"{r.nom} {c.x},{c.y}");
        go.transform.SetParent(carte.transform, false);
        go.transform.position = Carte.Centre(c);
        var t = go.AddComponent<Tour>();
        t.Initialiser(r);
        carte.EnregistrerTour(c, t);
        return true;
    }

    void VendreTour(Vector2Int c)
    {
        var t = carte.RetirerTour(c);
        if (t == null) return;
        or += Mathf.RoundToInt(t.Reglages.cout * 0.7f);
        Destroy(t.gameObject);
    }

    void ChargerDefense(string nom)
    {
        foreach (var t in new System.Collections.Generic.List<Tour>(carte.Tours))
        {
            carte.RetirerTour(Carte.CaseDe(t.transform.position));
            Destroy(t.gameObject);
        }
        foreach (var p in Defenses.Obtenir(nom)) PlacerTour(p.type, p.c, false);
    }

    // ---------- Mode jeu : entrées ----------

    Vector2Int tailleEcran;

    /// <summary>Place la carte dans la zone libre (hors barre du haut, commandes et panneau).</summary>
    void CadrerCamera()
    {
        tailleEcran = new Vector2Int(Screen.width, Screen.height);
        float bas = mode == Mode.Jeu ? 120f : 10f, haut = 54f, gauche = 10f;
        float libreL = Screen.width - LARGEUR_PANNEAU - 20f - gauche, libreH = Screen.height - haut - bas;
        float marge = 0.5f;
        float unitesParPixel = Mathf.Max((Carte.LARGEUR + 2 * marge) / libreL, (Carte.HAUTEUR + 2 * marge) / libreH);
        cam.orthographicSize = Screen.height * unitesParPixel / 2f;
        Vector2 centreLibre = new Vector2(gauche + libreL / 2f, bas + libreH / 2f);
        Vector2 decalage = (centreLibre - new Vector2(Screen.width, Screen.height) / 2f) * unitesParPixel;
        Vector2 centreCarte = new Vector2(Carte.LARGEUR / 2f, Carte.HAUTEUR / 2f);
        cam.transform.position = new Vector3(centreCarte.x - decalage.x, centreCarte.y - decalage.y, -10f);
    }

    void Update()
    {
        if (Screen.width != tailleEcran.x || Screen.height != tailleEcran.y) CadrerCamera();
        if (vagues.Generation != generationVue) { generationVue = vagues.Generation; debutVague = Time.time; }
        if (captureFichier != null && vagues.Generation >= captureGeneration && Time.time - debutVague >= captureApres)
        {
            ScreenCapture.CaptureScreenshot(captureFichier);
            Debug.Log($"[Capture] {captureFichier}");
            captureFichier = null;
        }
        if (mode == Mode.Entrainement) return;

        if (baseJoueur.Detruite)
        {
            if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1)) selection = TypeTour.Arbalete;
        if (Input.GetKeyDown(KeyCode.Alpha2)) selection = TypeTour.Canon;
        if (Input.GetKeyDown(KeyCode.Alpha3)) selection = TypeTour.Givre;
        if (Input.GetKeyDown(KeyCode.Space)) vagues.LancerVague();
        if (Input.GetKeyDown(KeyCode.A))
        {
            vaguesAuto = !vaguesAuto;
            if (vaguesAuto) vagues.LancerVague();
        }
        if (Input.GetKeyDown(KeyCode.V))
        {
            indiceVitesse = (indiceVitesse + 1) % vitesses.Length;
            Time.timeScale = vitesses[indiceVitesse];
        }
        if (Input.GetKeyDown(KeyCode.P) && !vagues.VagueEnCours)
        {
            // Démo : remplace les tours par une défense préparée (gratuite).
            indicePreset = (indicePreset + 1) % Defenses.Noms.Length;
            ChargerDefense(Defenses.Noms[indicePreset]);
        }

        Vector2 souris = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2Int c = Carte.CaseDe(souris);
        MettreAJourCurseur(c);
        if (SourisSurPanneau()) return;
        if (Input.GetMouseButtonDown(0)) PlacerTour(selection, c, true);
        if (Input.GetMouseButtonDown(1)) VendreTour(c);
    }

    bool SourisSurPanneau()
    {
        Vector2 m = Input.mousePosition;
        return m.x > Screen.width - LARGEUR_PANNEAU - 20;
    }

    void CreerCurseur()
    {
        curseur = new GameObject("Curseur");
        Formes.AjouterSprite(curseur, Formes.Carre, new Color(1, 1, 1, 0.35f), 2);
        cerclePortee = curseur.AddComponent<LineRenderer>();
        cerclePortee.material = Formes.MaterielLigne;
        cerclePortee.loop = true;
        cerclePortee.useWorldSpace = false;
        cerclePortee.widthMultiplier = 0.04f;
        cerclePortee.positionCount = 48;
        cerclePortee.sortingOrder = 21;
    }

    void MettreAJourCurseur(Vector2Int c)
    {
        bool visible = carte.DansLaCarte(c);
        curseur.SetActive(visible);
        if (!visible) return;
        curseur.transform.position = Carte.Centre(c);
        var r = reglagesTours[(int)selection];
        bool ok = carte.EstConstructible(c) && or >= r.cout;
        curseur.GetComponent<SpriteRenderer>().color = ok ? new Color(0.3f, 1f, 0.3f, 0.4f) : new Color(1f, 0.3f, 0.3f, 0.4f);
        cerclePortee.startColor = cerclePortee.endColor = new Color(1, 1, 1, 0.6f);
        for (int i = 0; i < cerclePortee.positionCount; i++)
        {
            float ang = i * Mathf.PI * 2f / cerclePortee.positionCount;
            cerclePortee.SetPosition(i, new Vector3(Mathf.Cos(ang), Mathf.Sin(ang)) * r.portee);
        }
    }

    // ---------- Affichage (IMGUI : simple, l'apparence viendra à la fin) ----------

    const float LARGEUR_PANNEAU = 300f;
    GUIStyle titre, petit;

    void OnGUI()
    {
        if (titre == null)
        {
            titre = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            petit = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        }

        // Barre du haut
        string etat = vagues.VagueEnCours ? $"vague en cours ({vagues.Restants} restants)" : "entre deux vagues";
        string haut = mode == Mode.Entrainement
            ? $"ENTRAÎNEMENT ({defense})   Génération {vagues.Generation}/{generationsMax}   x{Time.timeScale:0}   graine {graine}"
            : $"Génération {vagues.Generation}   Or {or}   Base {baseJoueur.Vie:0}/{baseJoueur.vieMax:0}   " +
              $"{etat}   x{Time.timeScale:0}   graine {graine}";
        GUI.Box(new Rect(10, 10, Screen.width - LARGEUR_PANNEAU - 40, 34), "");
        GUI.Label(new Rect(20, 14, Screen.width - LARGEUR_PANNEAU - 60, 30), haut, titre);

        if (mode == Mode.Jeu) AfficherCommandes();
        AfficherPanneau();

        if (baseJoueur.Detruite)
        {
            var r = new Rect(Screen.width / 2f - 220, Screen.height / 2f - 40, 440, 80);
            GUI.Box(r, "");
            GUI.Label(new Rect(r.x + 20, r.y + 10, 400, 60),
                $"Base détruite à la génération {vagues.Generation}.\nR : recommencer", titre);
        }
    }

    void AfficherCommandes()
    {
        float y = Screen.height - 110;
        GUI.Box(new Rect(10, y, 640, 100), "");
        for (int i = 0; i < 3; i++)
        {
            var r = reglagesTours[i];
            bool choisi = (int)selection == i;
            GUI.color = choisi ? Color.yellow : Color.white;
            if (GUI.Button(new Rect(20 + i * 160, y + 10, 150, 40), $"{i + 1}. {r.nom} ({r.cout})"))
                selection = (TypeTour)i;
        }
        GUI.color = Color.white;
        GUI.Label(new Rect(20, y + 55, 620, 45),
            "Clic gauche : construire   Clic droit : vendre (70 %)   Espace : vague   A : vagues auto " +
            $"({(vaguesAuto ? "oui" : "non")})\nV : vitesse   P : défense préparée " +
            $"({(indicePreset >= 0 ? Defenses.Noms[indicePreset] : "aucune")})", petit);
    }

    void AfficherPanneau()
    {
        float x = Screen.width - LARGEUR_PANNEAU - 10, y = 10;
        GUI.Box(new Rect(x, y, LARGEUR_PANNEAU, Screen.height - 20), "");
        x += 10; float w = LARGEUR_PANNEAU - 20;

        var s = vagues.DerniereStat;
        GUI.Label(new Rect(x, y + 5, w, 26), "Meilleur attaquant", titre);
        y += 34;
        if (s == null)
        {
            GUI.Label(new Rect(x, y, w, 90), "Aucune vague terminée.\nCouleur = gène dominant :\nrouge vie, vert vitesse,\ngris armure, bleu résistance", petit);
            return;
        }

        var m = s.meilleur;
        GUI.Label(new Rect(x, y, w, 22), $"Génération {s.generation}, fitness {m.fitness:0.00}", petit); y += 22;
        GUI.Label(new Rect(x, y, w, 22),
            $"Route {Carte.NomsRoutes[m.genome.route]}, {(m.atteintBase ? "a atteint la base" : $"{m.progression:P0} du chemin")}", petit);
        y += 26;
        y = Barres(x, y, w, m.genome.budget);

        y += 10;
        GUI.Label(new Rect(x, y, w, 26), "Vague (moyenne des gènes)", titre); y += 30;
        y = Barres(x, y, w, s.genesMoyens);
        GUI.Label(new Rect(x, y, w, 22),
            $"Routes N/C/S : {s.partRoutes[0]:P0} / {s.partRoutes[1]:P0} / {s.partRoutes[2]:P0}", petit); y += 22;
        GUI.Label(new Rect(x, y, w, 22), $"Arrivés à la base : {s.tauxArrivee:P0}", petit); y += 22;
        GUI.Label(new Rect(x, y, w, 22),
            $"Fitness max {s.fitnessMax:0.00}  moy {s.fitnessMoyenne:0.00}  min {s.fitnessMin:0.00}", petit); y += 30;

        GUI.Label(new Rect(x, y, w, 26), "Fitness par génération", titre); y += 30;
        Graphique(new Rect(x, y, w, 140));
        GUI.Label(new Rect(x, y + 144, w, 22), "blanc : max   jaune : moyenne", petit);
    }

    float Barres(float x, float y, float w, float[] genes)
    {
        for (int i = 0; i < Genome.NB_GENES; i++)
        {
            GUI.Label(new Rect(x, y, 90, 20), Genome.NomsGenes[i], petit);
            GUI.color = Color.gray;
            GUI.DrawTexture(new Rect(x + 90, y + 4, w - 140, 12), Texture2D.whiteTexture);
            GUI.color = Attaquant.CouleursGenes[i];
            GUI.DrawTexture(new Rect(x + 90, y + 4, (w - 140) * genes[i], 12), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + w - 45, y, 45, 20), genes[i].ToString("0.00"), petit);
            y += 20;
        }
        return y;
    }

    void Graphique(Rect r)
    {
        GUI.color = new Color(0, 0, 0, 0.5f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        var h = vagues.Historique;
        int n = Mathf.Min(h.Count, 60);
        float maxF = 1f + Fitness.BONUS_BASE + Fitness.POIDS_DEGATS; // 2,5
        float bw = r.width / 60f;
        for (int i = 0; i < n; i++)
        {
            var s = h[h.Count - n + i];
            float hMax = r.height * s.fitnessMax / maxF, hMoy = r.height * s.fitnessMoyenne / maxF;
            GUI.color = Color.white;
            GUI.DrawTexture(new Rect(r.x + i * bw, r.yMax - hMax, Mathf.Max(1f, bw - 1f), 2), Texture2D.whiteTexture);
            GUI.color = Color.yellow;
            GUI.DrawTexture(new Rect(r.x + i * bw, r.yMax - hMoy, Mathf.Max(1f, bw - 1f), hMoy), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }
}
