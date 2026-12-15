using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UnitActionUI : MonoBehaviour
{
    [Header("Managers")]
    public UnitSelectionManager selectionManager;
    public TurnManager turnManager;
    public GameManager gameManager;

    [Header("Panels")]
    public GameObject unitInfoPanel;
    public GameObject unitActionPanel;
    public ActionPoints actionPoints;

    [Header("Unit Card")]
    public GameObject frontPanel;
    public GameObject backPanel;

    [Header("Unit Information")]
    public Image    unitPortraitImage;
    public TMP_Text unitNameText;
    public TMP_Text healthText;
    public TMP_Text armorText;
    public TMP_Text movementSpeedText;
    public TMP_Text damageDiceText;
    public TMP_Text attackRangeText;
    public TMP_Text apCostText;

    public TMP_Text unitFactionText;
    public TMP_Text unitTierText;
    public TMP_Text unitPassiveNameText;
    public TMP_Text unitPassiveDescriptionText;

    [Header("Buttons")]
    public GameObject attackButton;
    public GameObject moveButton;
    public GameObject abilityButton;
    public TMP_Text attackButtonText;
    public TMP_Text moveButtonText;
    public TMP_Text factionAbilityButtonText;

    private bool showingBack = false;

    private void Start()
    {
        HideUnitUI();
    }

    public void ShowUnit(UnitToken unit)
    {
        if (unit == null || unit.unitData == null)
        {
            return;
        }

        UnitData data = unit.unitData;
        unitInfoPanel.SetActive(true);

        if (gameManager.currentPhase == GamePhase.Playing)
        {
            unitActionPanel.SetActive(true);

            if (actionPoints != null)
            {
                actionPoints.MoveToActionMenu();
            }
        }
        else 
        {
            unitActionPanel.SetActive(false);
        }

        showingBack = false;
        frontPanel.SetActive(true);
        backPanel.SetActive(false);

        unitPortraitImage.sprite = unit.unitData.unitPortrait;

        unitNameText.text = unit.unitData.unitName;

        healthText.text = "HP: " + unit.currentHealth + " / " + unit.unitData.maxHealth;

        armorText.text = "Armor: " + unit.unitData.armorValue;

        movementSpeedText.text = "Movement: " + unit.unitData.movementSpeed;

        damageDiceText.text = "Damage: " + unit.unitData.damageVisual;

        attackRangeText.text = "Range: " + unit.unitData.attackRange;

        apCostText.text = "AP Cost: " + unit.unitData.actionPointCost;

        unitFactionText.text = "-" + unit.unitData.faction + "-";

        unitTierText.text = unit.unitData.tier.ToString();

        unitPassiveNameText.text = unit.unitData.passiveName;

        unitPassiveDescriptionText.text = unit.unitData.passiveDescription;

        UpdateActionButtonText();
        UpdateActionButtons(unit);
        UpdateFactionAbilityButton();
    }

    public void FlipUnitCard()
    {
        showingBack = !showingBack;
        frontPanel.SetActive(!showingBack);
        backPanel.SetActive(showingBack);
    }

    public void HideUnitUI()
    {
        unitInfoPanel.SetActive(false);
        unitActionPanel.SetActive(false);

        if (actionPoints != null)
        {
            actionPoints.MoveToEndTurnButton();
        }
    }

    public void HidePanel()
    {
        unitActionPanel.SetActive(false);
    }

    
    public void UpdateActionButtonText()
    {
        if (moveButtonText != null)
        {
            if (selectionManager.currentUnitState == UnitState.UnitMoving)
            {
                moveButtonText.text = "Back";
            }
            else
            {
                moveButtonText.text = "Move";
            }
        }

        if (attackButtonText != null)
        {
            if (selectionManager.currentUnitState == UnitState.UnitAttacking)
            {
                attackButtonText.text = "Back";
            }
            else
            {
                attackButtonText.text = "Attack";
            }
        }
    }

    public void MoveSelectedUnit()
    {
        UnitToken unit = selectionManager.selectedUnit;

        if (unit == null)
        {
            return;
        }

        if (selectionManager.currentUnitState == UnitState.UnitMoving)
        {
            unit.CancelUnitMovement();
            selectionManager.currentUnitState = UnitState.UnitSelected;
            UpdateActionButtonText();

            return;
        }

        if (selectionManager.currentUnitState == UnitState.UnitAttacking)
        {
            unit.CancelUnitAttack();
            UpdateActionButtonText();
        }

        if (unit.hasMovedThisActivation)
        {
            Debug.Log(unit.unitData.unitName + " has already moved this activation.");
            return;
        }

        if (!selectionManager.CanStartActivation(unit))
        {
            Debug.Log("Not enough action points for " + unit.unitData.unitName);

            return;
        }

        selectionManager.currentUnitState = UnitState.UnitMoving;
        unit.BeginUnitMovement();
        UpdateActionButtonText();

    }

    public void UpdateActionButtons(UnitToken unit)
    {
        if (unit == null)
        {
            return;
        }

        moveButton.SetActive(!unit.hasMovedThisActivation);
        attackButton.SetActive(!unit.hasAttackedThisActivation);

    }

    public void AttackSelectedUnit()
    {
        UnitToken unit = selectionManager.selectedUnit;

        if (unit == null)
        {
            return;
        }

        if (selectionManager.currentUnitState == UnitState.UnitAttacking)
        {
            unit.CancelUnitAttack();
            selectionManager.currentUnitState = UnitState.UnitSelected;
            UpdateActionButtonText();

            return;
        }

        if (selectionManager.currentUnitState == UnitState.UnitMoving)
        {
            unit.CancelUnitMovement();
        }

        if (unit.hasAttackedThisActivation)
        {
            Debug.Log("This unit has already attacked this activation.");
            return;
        }

        if (!selectionManager.CanStartActivation(unit))
        {
            Debug.Log("Not enough action points for " + unit.unitData.unitName);
            return;
        }

        selectionManager.currentUnitState = UnitState.UnitAttacking;
        unit.BeginUnitAttack();
        UpdateActionButtonText();

    }

    public void UpdateFactionAbilityButton()
    {
        if (factionAbilityButtonText == null || abilityButton== null || turnManager == null)
        {
            return;
        }

        Button factionButton = abilityButton.GetComponent<Button>();
        int factionPoints = turnManager.GetCurrentFactionPoints();

        if (selectionManager.currentUnitState == UnitState.UnitFactionAbility)
        {
            factionAbilityButtonText.text = "Back";      

            if (factionButton != null)
            {
                factionButton.interactable = true;
            }      

            return;
        }

        factionAbilityButtonText.text = "Faction Ability (" + factionPoints + ")";

        if (factionButton != null)
        {
            if (factionPoints <= 0 || turnManager.factionAbilityUsedThisTurn)
            {
                factionButton.interactable = false;
            }
            else
            {
                factionButton.interactable = true;
            }
        }
    }
}