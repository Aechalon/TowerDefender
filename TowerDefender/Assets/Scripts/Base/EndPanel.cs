using UnityEngine;

/// <summary>
/// Controls the behavior of the end game panel that appears when the game is over.
/// This panel handles resetting game state when shown.
/// </summary>
public class EndPanel : MonoBehaviour
{
    /// <summary>
    /// Called when the panel is initialized. Resets the game speed to its default value
    /// through the GameManager to ensure proper game state on game over.
    /// </summary>
    private void Awake()
    {
        GameManager.Instance.ResetSpeed();
    }
}
