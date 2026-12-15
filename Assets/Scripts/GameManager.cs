using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GamePhase currentPhase = GamePhase.FactionSelection;
    public PlayerID winningPlayer;

    public GameObject endTurnButton;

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

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void CheckGameOver()
    {
        UnitToken[] units = FindObjectsByType<UnitToken>(FindObjectsSortMode.None);

        int player1Units = 0;
        int player2Units = 0;

        foreach (UnitToken unit in units)
        {
            if (unit.owner == PlayerID.Player1)
            {
                player1Units++;
            }
            else if (unit.owner == PlayerID.Player2)
            {
                player2Units++;
            }
        }

        if (player1Units == 0)
        {
            EndGame(PlayerID.Player2);
        }
        else if (player2Units == 0)
        {
            EndGame(PlayerID.Player1);
        }
    }

    public void EndGame(PlayerID winner)
    {
        winningPlayer = winner;
        currentPhase = GamePhase.GameOver;

        TurnPhaseUI turnPhaseUI = FindFirstObjectByType<TurnPhaseUI>();

        if (endTurnButton != null)
        {
            endTurnButton.SetActive(false);
        }

        if (turnPhaseUI != null)
        {
            turnPhaseUI.UpdatePhaseText();
        }
    }
}
