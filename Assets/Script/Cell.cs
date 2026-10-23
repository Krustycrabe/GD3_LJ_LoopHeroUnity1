using TMPro;
using UnityEngine;

/// <summary>
/// Équivalent Unreal : BP_Cell.
/// Responsabilité unique : représenter une case (son index et son action).
/// ActionCell est VIDE : c'est la "méthode virtuelle" que les cases spécialisées surchargent.
/// Une case neutre ne fait donc rien.
/// </summary>
public class Cell : MonoBehaviour
{
    [Tooltip("Valeur utilisée par les cases à effet (ex : +2, -3).")]
    [SerializeField] private int actionValue;

    [Tooltip("Optionnel : texte affichant l'index de la case.")]
    [SerializeField] private TMP_Text indexLabel;

    /// <summary>Assigné par le Board : l'ordre de son tableau est la seule source de vérité.</summary>
    public int Index { get; private set; }

    public int ActionValue => actionValue;

    public void InitializeCell(int newIndex)
    {
        Index = newIndex;

        if (indexLabel != null)
            indexLabel.text = newIndex.ToString();
    }

    public virtual void ActionCell(Player player)
    {
        // Volontairement vide.
    }
}
