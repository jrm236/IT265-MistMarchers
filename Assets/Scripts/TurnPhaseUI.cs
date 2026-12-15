using UnityEngine;
using TMPro;

public class TurnPhaseUI : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;
    public PlacementManager placementManager;
    public TurnManager turnManager;

    public TMP_Text phaseText;

    public void UpdatePhaseText()
    {
        if (phaseText == null)
        {
            return;
        }

        if (gameManager.currentPhase == GamePhase.Placement)
        {
            if (placementManager.placementPlayer == PlayerID.Player1)
            {
                phaseText.text = "Player 1 Placement";
            }
            else
            {
                phaseText.text = "Player 2 Placement";
            }

            return;
        }

        if (gameManager.currentPhase == GamePhase.Playing)
        {
            if (turnManager.currentPlayer == PlayerID.Player1)
            {
                phaseText.text = "Player 1 Turn - " + turnManager.turnNumber;
            }
            else
            {
                phaseText.text = "Player 2 Turn - " + turnManager.turnNumber;
            }

            return;
        }

        if (gameManager.currentPhase == GamePhase.GameOver)
        {
            if (gameManager.winningPlayer == PlayerID.Player1)
            {
                phaseText.text = "Game Over \n Player 1 Wins";
            }
            else
            {
                phaseText.text = "Game Over \n Player 2 Wins";
            }

            return;
        }
    }
}