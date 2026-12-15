using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class FactionSelectionManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject factionSelectionPanel;
    public TMP_Dropdown player1Dropdown;
    public TMP_Dropdown player2Dropdown;
    public Button playButton;

    public Image player1FactionIcon;
    public TMP_Text player1DescriptionText;
    public Image player2FactionIcon;
    public TMP_Text player2DescriptionText;
    
    [Header("Faction Data")]
    public List<FactionRosterData> factionRosters = new List<FactionRosterData>();

    [Header("Managers")]
    public GameManager gameManager;
    public PlacementManager placementManager;

    private FactionRosterData player1Faction;
    private FactionRosterData player2Faction;

     private void Start()
    {
        SetupDropdowns();
        ClearPreview(player1FactionIcon, player1DescriptionText);
        ClearPreview(player2FactionIcon, player2DescriptionText);
        UpdatePlayButton();
    }

    private void SetupDropdowns()
    {
        player1Dropdown.ClearOptions();
        player2Dropdown.ClearOptions();

        List<string> options = new List<string>();
        options.Add("Select Faction");

        foreach (FactionRosterData roster in factionRosters)
        {
            options.Add(roster.factionName);
        }

        player1Dropdown.AddOptions(options);
        player2Dropdown.AddOptions(options);

        player1Dropdown.value = 0;
        player2Dropdown.value = 0;

        player1Dropdown.onValueChanged.AddListener(Player1FactionChanged);
        player2Dropdown.onValueChanged.AddListener(Player2FactionChanged);
    }

    private void Player1FactionChanged(int index)
    {
        if (index == 0)
        {
            player1Faction = null;
        }
        else
        {
            player1Faction = factionRosters[index - 1];
        }

        UpdatePreview(player1Faction, player1FactionIcon, player1DescriptionText);
        CheckForSameFaction();
        UpdatePlayButton();
    }

    private void Player2FactionChanged(int index)
    {
        if (index == 0)
        {
            player2Faction = null;
        }
        else
        {
            player2Faction = factionRosters[index - 1];
        }

        UpdatePreview(player2Faction, player2FactionIcon, player2DescriptionText);
        CheckForSameFaction();
        UpdatePlayButton();
    }

    private void UpdatePreview(FactionRosterData faction, Image iconImage, TMP_Text descriptionText)
    {
        if (faction == null)
        {
            ClearPreview(iconImage, descriptionText);
            return;
        }

        if (iconImage != null)
        {
            iconImage.sprite = faction.factionIcon;
            iconImage.enabled = faction.factionIcon != null;
        }

        if (descriptionText != null)
        {
            descriptionText.text = faction.factionDescription;
        }
    }

    private void ClearPreview(Image iconImage, TMP_Text descriptionText)
    {
        if (iconImage != null)
        {
            iconImage.sprite = null;
            iconImage.enabled = false;
        }

        if (descriptionText != null)
        {
            descriptionText.text = "";
        }
    }

    private void CheckForSameFaction()
    {
        if (player1Faction == null || player2Faction == null)
        {
            return;
        }

        if (player1Faction == player2Faction)
        {
            player2Dropdown.value = 0;
            player2Faction = null;
            ClearPreview(player2FactionIcon, player2DescriptionText);
        }
    }

    private void UpdatePlayButton()
    {
        if (playButton != null)
        {
            playButton.interactable = player1Faction != null && player2Faction != null && player1Faction != player2Faction;
        }
    }

    public void ConfirmFactions()
    {
        if (player1Faction == null || player2Faction == null)
        {
            return;
        }

        if (player1Faction == player2Faction)
        {
            return;
        }

        placementManager.SetupPlayerFactions(player1Faction, player2Faction);

        factionSelectionPanel.SetActive(false);

        gameManager.currentPhase = GamePhase.Placement;
        placementManager.BeginPlacement();
    }
}
