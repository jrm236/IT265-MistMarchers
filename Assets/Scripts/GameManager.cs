using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GamePhase currentPhase = GamePhase.Placement;

    [Header("Managers")]
    public TurnManager turnManager;

    public void StartGame()
    {
        currentPhase = GamePhase.Playing;

        if (turnManager != null)
        {
            turnManager.BeginGame();
        }

        Debug.Log("Placement Complete, Game Starting...");
    }

    public bool IsPlacementPhase()
    {
        return currentPhase == GamePhase.Placement;
    }

    public bool IsPlaying()
    {
        return currentPhase == GamePhase.Playing;
    }
}
