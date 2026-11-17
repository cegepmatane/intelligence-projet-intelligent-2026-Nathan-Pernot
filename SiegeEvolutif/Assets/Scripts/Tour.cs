using UnityEngine;

/// <summary>
/// Tour : cherche les attaquants à portée (Physics2D.OverlapCircleAll), vise
/// le plus avancé sur sa route et tire selon ses réglages.
/// </summary>
public class Tour : MonoBehaviour
{
    public ReglagesTour Reglages { get; private set; }

    static readonly Collider2D[] tampon = new Collider2D[64];
    static ContactFilter2D filtre;

    float prochainTir;
    LineRenderer trait;
    float finTrait;

    public void Initialiser(ReglagesTour reglages)
    {
        Reglages = reglages;
        filtre = ContactFilter2D.noFilter; // tous les colliders, déclencheurs compris

        Formes.AjouterSprite(gameObject, Formes.Carre, reglages.couleur, 5);
        transform.localScale = Vector3.one * 0.8f;

        trait = gameObject.AddComponent<LineRenderer>();
        trait.material = Formes.MaterielLigne;
        trait.widthMultiplier = 0.08f;
        trait.positionCount = 2;
        trait.useWorldSpace = true;
        trait.sortingOrder = 20;
        trait.startColor = trait.endColor = Color.Lerp(reglages.couleur, Color.white, 0.4f);
        trait.enabled = false;
    }

    void FixedUpdate()
    {
        if (trait.enabled && Time.time >= finTrait) trait.enabled = false;
        if (Time.time < prochainTir) return;

        int n = Physics2D.OverlapCircle(transform.position, Reglages.portee, filtre, tampon);
        Attaquant cible = null;
        for (int i = 0; i < n; i++)
        {
            var a = tampon[i].GetComponent<Attaquant>();
            if (a == null || a.Termine) continue;
            if (Reglages.toucheToutesLesCiblesAPortee)
            {
                Toucher(a);
                if (cible == null) cible = a;
            }
            else if (cible == null || a.Progression > cible.Progression)
                cible = a;
        }
        if (cible == null) return;

        Vector2 pointImpact = cible.transform.position;
        if (!Reglages.toucheToutesLesCiblesAPortee)
        {
            if (Reglages.rayonZone > 0f)
            {
                int m = Physics2D.OverlapCircle(pointImpact, Reglages.rayonZone, filtre, tampon);
                for (int i = 0; i < m; i++)
                {
                    var a = tampon[i].GetComponent<Attaquant>();
                    if (a != null && !a.Termine) Toucher(a);
                }
            }
            else Toucher(cible);
        }

        prochainTir = Time.time + 1f / Reglages.cadence;
        trait.SetPosition(0, transform.position);
        trait.SetPosition(1, pointImpact);
        trait.enabled = true;
        finTrait = Time.time + 0.08f;
    }

    void Toucher(Attaquant a)
    {
        float v = Reglages.variationDegats;
        a.RecevoirDegats(Reglages.degats * Random.Range(1f - v, 1f + v), Reglages);
        if (Reglages.ralentissement > 0f) a.Ralentir(Reglages.ralentissement, Reglages.dureeRalenti);
    }

    void OnDrawGizmosSelected()
    {
        if (Reglages == null) return;
        Gizmos.color = Reglages.couleur;
        Gizmos.DrawWireSphere(transform.position, Reglages.portee);
    }
}
