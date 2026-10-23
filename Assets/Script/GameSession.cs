using UnityEngine;

/// <summary>
/// Équivalent Unreal : BPGI_Board (Game Instance).
/// Responsabilité unique : conserver des DONNÉES entre deux scènes. Aucune règle de jeu ici.
///
/// Elle est créée automatiquement avant le chargement de la première scène
/// (équivalent du réglage "Game Instance Class" des Project Settings d'Unreal) :
/// rien à placer à la main dans la scène.
/// Comme dans Unreal, les données sont en mémoire : elles sont perdues à l'arrêt du Play.
/// </summary>
public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    public int SavedProgress { get; private set; }
    public bool HasSavedData { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        GameObject host = new GameObject(nameof(GameSession));
        host.AddComponent<GameSession>(); // Awake renseigne Instance et applique DontDestroyOnLoad
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>Les deux données sont écrites ensemble : le flag ne peut pas être oublié.</summary>
    public void StoreProgress(int progress)
    {
        SavedProgress = progress;
        HasSavedData = true;
    }

    public void ClearData()
    {
        SavedProgress = 0;
        HasSavedData = false;
    }
}
