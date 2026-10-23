using System.Collections;
using UnityEngine;

/// <summary>
/// Équivalent Unreal : BP_Player.
/// Responsabilité unique : détenir l'état du joueur (TotalProgress) et orchestrer sa marche.
/// Il délègue : le dé (Dice), la sauvegarde (PlayerPersistence), l'animation (PawnMover),
/// les règles (Board). Il ne contient aucune règle de plateau.
/// </summary>
[RequireComponent(typeof(Dice), typeof(PlayerPersistence), typeof(PawnMover))]
public class Player : MonoBehaviour
{
    [SerializeField] private Board board;
    [Tooltip("Hauteur du pion au-dessus de la case.")]
    [SerializeField] private float heightOffset = 1.5f;

    private Dice dice;
    private PlayerPersistence persistence;
    private PawnMover mover;

    private int totalProgress;   // cases parcourues depuis le départ (donnée persistante)
    private bool isReady;
    private bool isMoving;
    private bool raceFinished;

    /// <summary>Lecture seule : seul le Player modifie sa progression (encapsulation).</summary>
    public int TotalProgress => totalProgress;

    private bool CanMove => isReady && !isMoving && !raceFinished;

    // ---------------------------------------------------------------- Cycle de vie

    private void Awake()
    {
        dice = GetComponent<Dice>();
        persistence = GetComponent<PlayerPersistence>();
        mover = GetComponent<PawnMover>();
    }

    // Start s'exécute après tous les Awake : les cases sont prêtes.
    // C'est le Player qui appelle InitBoard : l'ordre entre deux objets est ainsi explicite.
    private void Start()
    {
        InitializePlayer();
    }

    private void InitializePlayer()
    {
        if (board == null)
        {
            Debug.LogError("[Player] Board non assigné.", this);
            return; // isReady reste false : aucun déplacement possible
        }

        board.InitBoard();

        persistence.LoadPosition(out int savedProgress);
        // Le clamp protège d'une ancienne sauvegarde si LapsToWin ou le nombre de cases change.
        totalProgress = Mathf.Clamp(savedProgress, 0, board.GetFinishProgress());

        UpdateWorldPosition();
        isReady = true;
    }

    // ---------------------------------------------------------------- API publique

    /// <summary>Lance le dé puis déplace le joueur de ce résultat.</summary>
    public void PrepareMove()
    {
        if (!CanMove) return;

        int result = dice.GetDiceResult();
        Debug.Log($"Dé : {result}");
        MoveBy(result);
    }

    /// <summary>
    /// Déplacement relatif : le dé et les cases expriment tous deux "avance/recule de n".
    /// Appelée aussi par les cases (CellMove) : c'est ce qui permet l'enchaînement d'actions.
    /// </summary>
    public void MoveBy(int steps)
    {
        if (!CanMove || steps == 0) return;

        isMoving = true;
        StartCoroutine(WalkRoutine(steps));
    }

    // ---------------------------------------------------------------- Marche

    /// <summary>
    /// Cœur de la marche. En Unreal, il fallait des Custom Events récursifs (Completed → WalkStep)
    /// car un For Loop n'attend pas un Delay. Ici, une coroutine peut attendre DANS la boucle :
    /// même logique, écriture plus simple. Les variables locales gardent l'état entre les pas.
    /// </summary>
    private IEnumerator WalkRoutine(int steps)
    {
        int direction = (int)Mathf.Sign(steps);   // +1 ou -1
        int remaining = Mathf.Abs(steps);
        int startProgress = totalProgress;

        while (remaining > 0)
        {
            int next = totalProgress + direction;

            // Le Board valide UN pas (adjacence, bornes de la course, case existante).
            if (!board.TryMoveToCell(next, this))
                break;                             // bord de la course : on s'arrête là

            yield return mover.MoveTo(GetCellWorldPosition(next));

            SetTotalProgress(next);                // APRÈS l'arrivée visuelle
            remaining--;
        }

        FinishWalk(startProgress);
    }

    private void FinishWalk(int startProgress)
    {
        // Avant l'action : l'action peut relancer une marche (CellMove → MoveBy).
        isMoving = false;

        // Garde-fou : aucun pas effectué = pas d'action (évite une boucle infinie au bord).
        if (totalProgress == startProgress) return;

        // La victoire est testée AVANT l'action de la case.
        if (board.IsFinishReached(totalProgress))
        {
            OnRaceFinished();
            return;
        }

        Debug.Log($"Tour {board.GetLapFromProgress(totalProgress) + 1}/{board.LapsToWin}");
        board.TriggerCellAction(this);             // action déclenchée à l'atterrissage uniquement
    }

    private void OnRaceFinished()
    {
        raceFinished = true;
        Debug.Log("Arrivée atteinte !");
        persistence.ClearPosition();               // la prochaine partie repart de zéro
    }

    // ---------------------------------------------------------------- Position et état

    /// <summary>Modifie la progression ET la sauvegarde. Ne touche pas à la position visuelle.</summary>
    private void SetTotalProgress(int newProgress)
    {
        totalProgress = newProgress;
        persistence.SavePosition(newProgress);
    }

    /// <summary>Téléportation, utilisée uniquement à l'initialisation.</summary>
    private void UpdateWorldPosition()
    {
        mover.TeleportTo(GetCellWorldPosition(totalProgress));
    }

    /// <summary>Position monde du pion pour une progression donnée (une seule source de l'offset).</summary>
    private Vector3 GetCellWorldPosition(int progress)
    {
        Cell cell = board.GetCellByProgress(progress);
        if (cell == null) return transform.position;

        return cell.transform.position + Vector3.up * heightOffset;
    }
}
