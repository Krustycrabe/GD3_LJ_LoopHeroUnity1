using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Équivalent Unreal : la Comment box "DEBUG" du Player.
/// Responsabilité unique : outils de test, séparés du gameplay.
/// Désactive ou supprime ce composant pour une démo sans raccourcis.
///
///  R : recharge la scène (démo de persistance : le pion retrouve sa case)
///  T : efface la session puis recharge (repart de zéro)
///  P : fait exactement un tour (teste le modulo sans lancer le dé)
///  Y : affiche la topologie du circuit dans la Console
///
/// La scène doit être ajoutée aux Build Settings pour que R et T fonctionnent.
/// </summary>
public class DebugCommands : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Board board;

    private void Update()
    {
        if (KeyboardInput.WasPressed(KeyCode.R)) ReloadScene();
        if (KeyboardInput.WasPressed(KeyCode.T)) ClearSessionAndReload();
        if (KeyboardInput.WasPressed(KeyCode.P)) MoveOneLap();
        if (KeyboardInput.WasPressed(KeyCode.Y)) LogTopology();
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ClearSessionAndReload()
    {
        GameSession session = GameSession.Instance;
        if (session != null) session.ClearData();

        ReloadScene();
    }

    private void MoveOneLap()
    {
        if (player != null && board != null)
            player.MoveBy(board.GetCellCount());
    }

    private void LogTopology()
    {
        if (board != null)
            board.DebugTopology();
    }
}
