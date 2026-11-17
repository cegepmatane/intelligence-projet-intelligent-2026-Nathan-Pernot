using UnityEngine;

/// <summary>
/// Sprites blancs générés par code (carré et disque), teintés ensuite avec
/// SpriteRenderer.color. Pas d'image à importer : l'apparence viendra à la fin.
/// </summary>
public static class Formes
{
    const int TAILLE = 32;
    static Sprite carre, disque;
    static Material materielLigne;

    public static Sprite Carre => carre != null ? carre : (carre = Creer(false));
    public static Sprite Disque => disque != null ? disque : (disque = Creer(true));

    static Sprite Creer(bool rond)
    {
        var tex = new Texture2D(TAILLE, TAILLE, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        float r = TAILLE / 2f;
        for (int y = 0; y < TAILLE; y++)
            for (int x = 0; x < TAILLE; x++)
            {
                float a = 1f;
                if (rond)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                    a = Mathf.Clamp01(r - d); // bord adouci d'un pixel
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        // pixelsPerUnit = TAILLE : le sprite mesure exactement 1 case.
        return Sprite.Create(tex, new Rect(0, 0, TAILLE, TAILLE), new Vector2(0.5f, 0.5f), TAILLE);
    }

    public static SpriteRenderer AjouterSprite(GameObject go, Sprite sprite, Color couleur, int ordre)
    {
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = couleur;
        sr.sortingOrder = ordre;
        return sr;
    }

    /// <summary>Matériau des sprites par défaut, réutilisé pour les LineRenderer.</summary>
    public static Material MaterielLigne
    {
        get
        {
            if (materielLigne == null)
            {
                var tmp = new GameObject("tmp");
                materielLigne = tmp.AddComponent<SpriteRenderer>().sharedMaterial;
                Object.Destroy(tmp);
            }
            return materielLigne;
        }
    }
}
