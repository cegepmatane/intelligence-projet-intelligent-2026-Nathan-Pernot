using UnityEngine;

/// <summary>Base du joueur : perd la vie restante de chaque attaquant qui l'atteint.</summary>
public class BaseJoueur : MonoBehaviour
{
    public float vieMax = 1000f;
    public bool invincible; // mode entraînement : on mesure les dégâts sans perdre
    public float Vie { get; private set; }
    public float DegatsTotaux { get; private set; }
    public bool Detruite => !invincible && Vie <= 0f;

    public void Initialiser(float vie, bool estInvincible)
    {
        vieMax = vie;
        Vie = vie;
        invincible = estInvincible;
        transform.localScale = Vector3.one * 1.2f;
        Formes.AjouterSprite(gameObject, Formes.Carre, new Color(0.2f, 0.3f, 0.8f), 1);
    }

    public void Endommager(float degats)
    {
        DegatsTotaux += degats;
        if (!invincible) Vie = Mathf.Max(0f, Vie - degats);
    }
}
