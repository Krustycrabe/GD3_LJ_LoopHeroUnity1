/// <summary>
/// Équivalent Unreal : BP_Cell_Move (enfant de BP_Cell).
/// Responsabilité unique : décaler le joueur de ActionValue cases.
/// Une valeur positive avance, une valeur négative recule : une seule classe couvre "+2" et "-3".
/// On crée un nouvel enfant pour un nouveau TYPE d'effet, jamais pour un nouveau chiffre.
/// </summary>
public class CellMove : Cell
{
    public override void ActionCell(Player player)
    {
        player.MoveBy(ActionValue);
    }
}
