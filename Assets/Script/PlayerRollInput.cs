using UnityEngine;

/// <summary>
/// Remplace PlayerInputHandler (renommé pour éviter l'erreur CS0101 : classe définie en double).
/// Équivalent Unreal : l'event "Space Bar (Pressed)" de l'Event Graph de BP_Player.
/// Responsabilité unique : traduire une entrée en appel au Player.
/// Le Player ignore d'où vient l'ordre (clavier, manette, UI...).
///
/// Dépend de : Player.cs et KeyboardInput.cs (qui doivent exister dans le projet).
/// Le nom du fichier doit rester identique au nom de la classe : PlayerRollInput.cs.
/// </summary>
[RequireComponent(typeof(Player))]
public class PlayerRollInput : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        if (KeyboardInput.WasPressed(KeyCode.Space))
            player.PrepareMove();
    }
}
