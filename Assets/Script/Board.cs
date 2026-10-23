using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Équivalent Unreal : BP_Board.
/// Responsabilité unique : décrire le circuit (cases, nombre de tours) et arbitrer les pas.
/// Le Board ne modifie JAMAIS le Player : il répond oui/non et déclenche l'action de la case.
///
/// Règles du circuit :
///  - le plateau est une boucle, la case 0 est le départ ET l'arrivée ;
///  - le joueur retient un seul nombre, TotalProgress (cases parcourues depuis le départ) ;
///  - case = TotalProgress % N, tour = TotalProgress / N, arrivée = LapsToWin * N.
/// </summary>
public class Board : MonoBehaviour
{
    [Header("Circuit")]
    [Tooltip("Cases dans l'ordre du circuit. L'ordre du tableau définit l'index. Élément 0 = départ et arrivée.")]
    [SerializeField] private List<Cell> cells = new List<Cell>();
    [SerializeField, Min(1)] private int lapsToWin = 3;

    [Header("Debug")]
    [SerializeField] private bool debugLogs;

    public int LapsToWin => lapsToWin;

    // ---------------------------------------------------------------- Initialisation

    /// <summary>Donne leur index aux cases posées à la main. Appelée par le Player.</summary>
    public void InitBoard()
    {
        for (int i = 0; i < cells.Count; i++)
        {
            if (cells[i] == null)
            {
                Debug.LogWarning($"[Board] Case vide à l'index {i}", this);
                continue;
            }

            cells[i].InitializeCell(i);
        }
    }

    // ---------------------------------------------------------------- Accès aux cases

    public Cell GetCellByIndex(int index)
    {
        bool isValidIndex = index >= 0 && index < cells.Count;
        return isValidIndex ? cells[index] : null;
    }

    public int GetIndexFromCell(Cell cell) => cells.IndexOf(cell); // -1 si absente

    public int GetCellCount() => cells.Count;

    // ---------------------------------------------------------------- Topologie du circuit

    public int GetCellIndexFromProgress(int progress)
    {
        int count = GetCellCount();
        if (count <= 0) return 0;      // évite la division par zéro
        return progress % count;       // progress n'est jamais négatif (refusé par TryMoveToCell)
    }

    public int GetLapFromProgress(int progress)
    {
        int count = GetCellCount();
        if (count <= 0) return 0;
        return progress / count;       // division entière
    }

    public Cell GetCellByProgress(int progress) => GetCellByIndex(GetCellIndexFromProgress(progress));

    public int GetFinishProgress() => Mathf.Max(lapsToWin, 1) * GetCellCount();

    public bool IsFinishReached(int progress) => progress >= GetFinishProgress();

    // ---------------------------------------------------------------- Arbitrage

    /// <summary>
    /// Valide UN pas. N'exécute aucune action : l'action est déclenchée à l'arrivée
    /// par TriggerCellAction. Ne modifie pas le Player.
    /// </summary>
    public bool TryMoveToCell(int targetProgress, Player player)
    {
        if (Mathf.Abs(targetProgress - player.TotalProgress) != 1)
            return Refuse($"REFUS 1 : pas non adjacent (cible {targetProgress})");

        if (targetProgress < 0 || targetProgress > GetFinishProgress())
            return Refuse($"REFUS 2 : hors de [0, {GetFinishProgress()}] (cible {targetProgress})");

        if (GetCellByProgress(targetProgress) == null)
            return Refuse($"REFUS 3 : case introuvable (cible {targetProgress}, " +
                          $"index {GetCellIndexFromProgress(targetProgress)}, N={GetCellCount()})");

        return true;
    }

    /// <summary>Déclenche l'action de la case où se trouve le joueur (polymorphisme).</summary>
    public void TriggerCellAction(Player player)
    {
        Cell cell = GetCellByProgress(player.TotalProgress);
        if (cell != null)
            cell.ActionCell(player);
    }

    private bool Refuse(string reason)
    {
        if (debugLogs) Debug.Log($"[Board] {reason}", this);
        return false;
    }

    // ---------------------------------------------------------------- Debug

    /// <summary>
    /// Test de la logique pure (sans dé, sans mouvement, sans GameSession).
    /// Clic droit sur le composant Board → "Debug Topology".
    /// </summary>
    [ContextMenu("Debug Topology")]
    public void DebugTopology()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"N = {GetCellCount()} | LapsToWin = {lapsToWin} | Finish = {GetFinishProgress()}");

        for (int i = 0; i < cells.Count; i++)
            sb.AppendLine($"  case {i} = {(cells[i] != null ? cells[i].name : "NULL")}");

        for (int p = 0; p <= GetFinishProgress(); p++)
            sb.AppendLine($"P={p} → case {GetCellIndexFromProgress(p)} | tour {GetLapFromProgress(p)} | arrivée {IsFinishReached(p)}");

        Debug.Log(sb.ToString(), this);
    }
}
