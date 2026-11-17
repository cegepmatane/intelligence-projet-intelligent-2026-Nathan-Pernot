/// <summary>
/// fitness = progression sur la route (0 à 1)
///         + 1 si l'attaquant atteint la base
///         + 0,5 x dégâts faits à la base / dégâts maximum
/// Les dégâts faits à la base valent la vie restante à l'arrivée ;
/// le maximum est la plus grande vie possible (vieBase + vieParGene).
/// Valeur entre 0 et 2,5.
/// </summary>
public static class Fitness
{
    public const float BONUS_BASE = 1f;
    public const float POIDS_DEGATS = 0.5f;

    public static float Calculer(ResultatAttaquant r, float degatsMax)
    {
        float f = r.progression;
        if (r.atteintBase) f += BONUS_BASE;
        if (degatsMax > 0f) f += POIDS_DEGATS * r.degatsBase / degatsMax;
        return f;
    }
}
