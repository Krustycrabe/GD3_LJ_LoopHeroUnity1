using UnityEngine;

/// <summary>
/// Équivalent Unreal : AC_Dice.
/// Responsabilité unique : produire un résultat de dé.
/// </summary>
public class Dice : MonoBehaviour
{
    [SerializeField, Min(1)] private int minValue = 1;
    [SerializeField, Min(1)] private int maxValue = 6;

    private void OnValidate()
    {
        maxValue = Mathf.Max(maxValue, minValue);
    }

    public int GetDiceResult()
    {
        // Random.Range(int, int) EXCLUT la borne max, d'où le +1 pour un dé inclusif.
        return Random.Range(minValue, maxValue + 1);
    }
}
