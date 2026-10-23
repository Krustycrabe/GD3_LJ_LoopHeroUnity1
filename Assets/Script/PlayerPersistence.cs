using UnityEngine;

/// <summary>
/// Équivalent Unreal : AC_PlayerPersistence.
/// Responsabilité unique : être le SEUL point d'accès du Player aux données persistantes.
/// Seul ce composant connaît GameSession : si la technologie change (JSON, PlayerPrefs...),
/// seul ce fichier est modifié.
/// </summary>
public class PlayerPersistence : MonoBehaviour
{
    public void SavePosition(int progress)
    {
        GameSession session = GameSession.Instance;
        if (session == null)
        {
            Debug.LogWarning("[PlayerPersistence] GameSession introuvable.", this);
            return;
        }

        session.StoreProgress(progress);
    }

    /// <returns>true si une donnée existait ; sinon progress vaut 0.</returns>
    public bool LoadPosition(out int progress)
    {
        GameSession session = GameSession.Instance;
        if (session == null || !session.HasSavedData)
        {
            progress = 0;
            return false;
        }

        progress = session.SavedProgress;
        return true;
    }

    public void ClearPosition()
    {
        // Test explicite (pas de "?.") : l'opérateur ?. ignore la vérification
        // "objet détruit" propre à Unity.
        GameSession session = GameSession.Instance;
        if (session != null) session.ClearData();
    }
}
