using UnityEngine;
using System.Collections.Generic;

public class UnitSelectionManager : MonoBehaviour
{
    [Header("Managers")]
    public TurnManager turnManager;
    public UnitActionUI unitActionUI;
    public PlacementManager placementManager;
    public GameManager gameManager;

    [Header("Selection")]
    public UnitToken selectedUnit;

    [Header("Unit States")]
    public UnitState currentUnitState = UnitState.None;

    [Header("Faction Selection")]
    private List<UnitToken> factionAbilityTargets = new List<UnitToken>();

    public void SelectUnit(UnitToken unit)
    {
        if (unit == null)
        {
            return;
        }

        if (gameManager.currentPhase == GamePhase.Placement)
        {
            if (unit.owner != placementManager.placementPlayer)
            {
                return;
            }
        }
        else if (gameManager.currentPhase == GamePhase.Playing)
        {
            if (!turnManager.IsPlayerTurn(unit.owner))
            {
                return;
            }
        }

        if (selectedUnit == unit)
        {
            ClearSelection();
            return;
        }

        if (selectedUnit != null && selectedUnit != unit)
        {
            if (selectedUnit.activationStarted)
            {
                selectedUnit.EndActivation();
            }
            else
            {
                selectedUnit.CancelUnitMovement();
                selectedUnit.CancelUnitAttack();
            }

            selectedUnit.SetSelected(false);
        }

        selectedUnit = unit;
        selectedUnit.SetSelected(true);
        currentUnitState = UnitState.UnitSelected;

        if (unitActionUI != null)
        {
            unitActionUI.ShowUnit(selectedUnit);
        }

        Debug.Log("Selected: " + selectedUnit.unitData.unitName);
    }

    public void TryUseFactionAbility(UnitToken targetUnit)
    {
        if (selectedUnit == null)
        {
            return;
        }

        if (targetUnit == null)
        {
            return;
        }

        if (currentUnitState != UnitState.UnitFactionAbility)
        {
            return;
        }

        if (!selectedUnit.CanUseFactionAbility(targetUnit))
        {
            return;
        }

        if (!turnManager.SpendFactionPoint())
        {
            return;
        }

        selectedUnit.UseFactionAbilityOn(targetUnit);
        CancelFactionAbility();
        RefreshUnitUI();
    }

    public void ClearSelection()
    {
        if (selectedUnit != null)
        {
            if (selectedUnit.activationStarted)
            {
                selectedUnit.EndActivation();
            }
            else
            {
                selectedUnit.CancelUnitMovement();
                selectedUnit.CancelUnitAttack();
            }

            selectedUnit.SetSelected(false);

        }

        if (unitActionUI != null)
        {
            unitActionUI.HideUnitUI();
        }

        selectedUnit = null;
        currentUnitState = UnitState.None;

        Debug.Log("Selection cleared.");
    }

    public bool CanStartActivation(UnitToken unit)
    {
        if (unit == null)
        {
            return false;
        }

        if (unit.activationStarted)
        {
            return true;
        }

        return turnManager.canSpendActionPoints(unit.unitData.actionPointCost);
    }

    public bool ConfirmActivation(UnitToken unit)
    {
        if (unit == null)
        {
            return false;
        }

        if (unit.activationStarted)
        {
            return true;
        }

        int cost = unit.unitData.actionPointCost;

        if (!turnManager.spendActionPoints(cost))
        {
            return false;
        }

        unit.StartActivation();
        Debug.Log(unit.unitData.unitName + " activation started for " + cost + " AP.");

        return true;
    }

    public void RefreshUnitUI()
    {
        if (selectedUnit != null && unitActionUI != null)
        {
            unitActionUI.ShowUnit(selectedUnit);
        }
    }

    public void RefreshFactionAbilityTargets()
    {
        if (currentUnitState != UnitState.UnitFactionAbility)
        {
            return;
        }

        HighlightFactionAbilityTargets();
    }

    public void ToggleFactionAbility()
    {
        if (selectedUnit == null)
        {
            return;
        }

        if (currentUnitState == UnitState.UnitFactionAbility)
        {
            CancelFactionAbility();
            return;
        }

        if (!turnManager.CanUseFactionAbility())
        {
            return;
        }

        selectedUnit.CancelUnitMovement();
        selectedUnit.CancelUnitAttack();

        currentUnitState = UnitState.UnitFactionAbility;
        HighlightFactionAbilityTargets();

        if (unitActionUI != null)
        {
            unitActionUI.UpdateFactionAbilityButton();
        }
    
    }

    public void CancelFactionAbility()
    {
        ClearFactionAbilityHighlights();
        currentUnitState = UnitState.UnitSelected;
        
        if (unitActionUI != null)
        {
            unitActionUI.UpdateFactionAbilityButton();
        }
    }

    private void HighlightFactionAbilityTargets()
    {
        ClearFactionAbilityHighlights();

        UnitToken[] units = FindObjectsByType<UnitToken>(FindObjectsSortMode.None);

        foreach (UnitToken unit in units)
        {
            if (unit == null)
            {
                continue;
            }

            if (selectedUnit.CanUseFactionAbility(unit))
            {
                factionAbilityTargets.Add(unit);

                unit.SetFactionHighlight(true);
            }
        }
    }

    private void ClearFactionAbilityHighlights()
    {
        foreach (UnitToken unit in factionAbilityTargets)
        {
            if (unit != null)
            {
                unit.SetFactionHighlight(false);
            }
        }

        factionAbilityTargets.Clear();
    }
}
