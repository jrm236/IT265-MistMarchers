using UnityEngine;
using TMPro;

public class PlacementManager : MonoBehaviour
{
    [Header("Placement Data")]
    public PlayerID placementPlayer = PlayerID.Player1;
    public int unitsPlaced = 0;
    public int unitsRequired = 3;

    [Header("Managers")]
    public GameManager gameManager;
    public TurnManager turnManager;
    public UnitSelectionManager unitSelectionManager;
    public GridManager gridManager;

    [Header("Player Hands")]
    public GameObject player1Hand;
    public GameObject player2Hand;
    public HandLayout handLayout;

    [Header("Button Text")]
    public TMP_Text endTurnButtonText;

    public void Start()
    {
        StartPlayer1Placement();
    }

    public bool CanEndPlacement()
    {
        return unitsPlaced >= unitsRequired;
    }

    public void UnitPlaced()
    {
        unitsPlaced++;
    }

    public void RefreshHand()
    {
        handLayout.ShowPlayerHand(placementPlayer);
    }

    public void EndPlacementTurn()
    {
        if (!CanEndPlacement())
        {
            Debug.Log("Cannot end placement turn.");
            return;
        }

        if (placementPlayer == PlayerID.Player1)
        {
            StartPlayer2Placement();
        }
        else
        {
            FinishPlacement();
        }
    }

    public void EndTurnButtonPressed()
    {
        if (gameManager.currentPhase == GamePhase.Placement)
        {
            EndPlacementTurn();
        }
        else if (gameManager.currentPhase == GamePhase.Playing)
        {
            turnManager.EndTurn();
        }
    }

    private void StartPlayer1Placement()
    {
        placementPlayer = PlayerID.Player1;
        unitsPlaced = 0;

        player1Hand.SetActive(true);
        player2Hand.SetActive(false);

        handLayout.ShowPlayerHand(PlayerID.Player1);

        if (endTurnButtonText != null)
        {
            endTurnButtonText.text = "Ready";
        }

    }

    private void StartPlayer2Placement()
    {
        if (unitSelectionManager != null)
        {
            unitSelectionManager.ClearSelection();
        }

        placementPlayer = PlayerID.Player2;
        unitsPlaced = 0;

        player1Hand.SetActive(false);
        player2Hand.SetActive(true);

        handLayout.ShowPlayerHand(PlayerID.Player2);
    }

    private void FinishPlacement()
    {
        if (player1Hand != null)
        {
            player1Hand.SetActive(false);
        }

        if (player2Hand != null)
        {
            player2Hand.SetActive(false);
        }

        if (unitSelectionManager != null)
        {
            unitSelectionManager.ClearSelection();
        }

        if (endTurnButtonText != null)
        {
            endTurnButtonText.text = "End Turn";
        }

        gameManager.StartGame();
    }
}
