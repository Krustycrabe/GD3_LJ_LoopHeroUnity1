using System.Collections;
using UnityEngine;

/// <summary>
/// Nouveau par rapport au schéma du prof (en Unreal, c'était le node "Move Component To").
/// Responsabilité unique : déplacer visuellement le pion vers une position monde.
/// Il ne sait rien du plateau, des cases ni des règles.
/// </summary>
public class PawnMover : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float stepDuration = 0.3f;
    [Tooltip("Hauteur du petit saut entre deux cases (0 = déplacement à plat).")]
    [SerializeField, Min(0f)] private float jumpHeight = 0.5f;

    /// <summary>Téléportation instantanée (utilisée uniquement à l'initialisation).</summary>
    public void TeleportTo(Vector3 position)
    {
        transform.position = position;
    }

    /// <summary>Animation d'un pas. À utiliser avec "yield return" depuis une coroutine.</summary>
    public IEnumerator MoveTo(Vector3 target)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;

        while (elapsed < stepDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / stepDuration);

            Vector3 position = Vector3.Lerp(start, target, t);
            position.y += Mathf.Sin(t * Mathf.PI) * jumpHeight; // arc : 0 au départ, 0 à l'arrivée
            transform.position = position;

            yield return null;
        }

        transform.position = target; // position exacte garantie
    }
}
