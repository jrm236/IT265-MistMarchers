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

    public PlacementToken[] player1Tokens;
    public PlacementToken[] player2Tokens;

    [Header("UI")]
    public TurnPhaseUI turnPhaseUI;
    public TMP_Text endTurnButtonText;

    public void BeginPlacement()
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

        if (turnPhaseUI != null)
        {
            turnPhaseUI.UpdatePhaseText();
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

        if (turnPhaseUI != null)
        {
            turnPhaseUI.UpdatePhaseText();
        }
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

    public void SetupPlayerFactions(FactionRosterData player1Faction, FactionRosterData player2Faction)
    {

        Debug.Log("P1 selected: " + player1Faction.factionName);
        Debug.Log("P2 selected: " + player2Faction.factionName);
        SetupFactionTokens(player1Tokens, player1Faction, PlayerID.Player1);
        SetupFactionTokens(player2Tokens, player2Faction, PlayerID.Player2);
    }

    private void SetupFactionTokens(PlacementToken[] tokens, FactionRosterData faction, PlayerID owner)
    {
        if (tokens.Length < 3)
        {
            return;
        }

        tokens[0].unitData = faction.tier1Unit;
        tokens[1].unitData = faction.tier2Unit;
        tokens[2].unitData = faction.tier3Unit;

        for (int i = 0; i < tokens.Length; i++)
        {
            tokens[i].owner = owner;
            tokens[i].RefreshTokenVisual();

            Debug.Log(owner + " token " + i + " changed to " + tokens[i].unitData.unitName);
        }
    }

}
