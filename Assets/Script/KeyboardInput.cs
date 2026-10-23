using UnityEngine;

/// <summary>
/// Responsabilité unique : savoir si une touche vient d'être pressée,
/// quel que soit le réglage "Active Input Handling" du projet.
/// Unity 6 utilise l'Input System par défaut : Input.GetKeyDown y lèverait une exception.
/// Pour une nouvelle touche, ajouter un "case" dans le switch.
/// </summary>
public static class KeyboardInput
{
    public static bool WasPressed(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard == null) return false;

        switch (key)
        {
            case KeyCode.Space: return keyboard.spaceKey.wasPressedThisFrame;
            case KeyCode.R:     return keyboard.rKey.wasPressedThisFrame;
            case KeyCode.T:     return keyboard.tKey.wasPressedThisFrame;
            case KeyCode.P:     return keyboard.pKey.wasPressedThisFrame;
            case KeyCode.Y:     return keyboard.yKey.wasPressedThisFrame;
            default:            return false;
        }
#else
        return Input.GetKeyDown(key);
#endif
    }
}
