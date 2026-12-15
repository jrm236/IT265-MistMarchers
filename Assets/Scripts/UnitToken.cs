using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UnitToken : MonoBehaviour
{
    [Header("Unit Data")]
    public UnitData unitData;

    [Header("Runtime Data")]
    public int currentHealth;

    [Header("Player Ownership Data")]
    public PlayerID owner;

    [Header("Grid Placement Data")]
    public GridCell currentCell;

    [Header("Visual Placement Data")]
    public Vector3 visualOffset = new Vector3(0f, 0.2f, 0f);

    [Header("UI")]
    public TMP_Text healthDisplayText;
    public ActionLogUI actionLogUI;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;

    [Header("Managers")]
    public TurnManager turnManager;
    public GridManager gridManager;
    public UnitSelectionManager unitSelectionManager;
    public GameManager gameManager;

    [Header("Unit Activation Data")]
    public bool activationStarted = false;
    public bool hasMovedThisActivation = false;
    public bool hasAttackedThisActivation = false;

    private Vector3 startingPosition;
    private List<GridCell> reachableCells = new List<GridCell>();
    private List<GridCell> attackableCells = new List<GridCell>();
    private Camera mainCamera;
    private bool isDragging = false;
    private bool movementEnabled = false;
    private bool attackEnabled = false;

    [Header("Ability Effects")]
    public bool holdPositionActive = false;
    public bool regenerationProtectionActive = false;
    public bool swarmActive = false;
    public PlayerID swarmOwner;
    public int nextAttackDamageMod = 0;

    private void Start()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (turnManager == null)
        {
            turnManager = FindFirstObjectByType<TurnManager>();
        }

        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        if (unitSelectionManager == null)
        {
            unitSelectionManager = FindFirstObjectByType<UnitSelectionManager>();
        }

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }

        if (actionLogUI == null)
        {
            actionLogUI = FindFirstObjectByType<ActionLogUI>();
        }

        if (unitData == null) 
        {
            Debug.LogError(gameObject.name + "Unit data is not assigned.");
            return;
        }

        if (gridManager == null)
        {
            Debug.LogWarning(gameObject.name + " has no GridManager assigned.");
            return;
        }

        if (spriteRenderer != null)
        {
            normalColor = spriteRenderer.color;
        }
        
        currentHealth = unitData.maxHealth;
        UpdateHealthDisplay();

        if (currentCell == null)
        {
            SnapToStartingCell(); 
        }
        else
        {
            currentCell.occupyingUnit = this;
            transform.position = currentCell.transform.position + visualOffset;
        }

        Debug.Log("Unit Loaded: " + unitData.unitName);
        Debug.Log("HP: " + currentHealth);
        Debug.Log("Move: " + unitData.movementSpeed);
        Debug.Log("Armor: " + unitData.armorValue);
        Debug.Log("Grid Position: " + currentCell.gridPosition);
    }

    private void SnapToStartingCell()
    {
        currentCell = gridManager.GetCellFromWorld(transform.position);

        if (currentCell == null)
        {
            Debug.LogWarning(gameObject.name + " is not in a valid grid.");
            return;
        }

        currentCell.occupyingUnit = this;

        transform.position = currentCell.transform.position + visualOffset;

        Debug.Log("Grid Position: " + currentCell.gridPosition);
    }

    private void UpdateHealthDisplay()
    {
        if (healthDisplayText == null)
        {
            return;
        }

        healthDisplayText.text = currentHealth + " / " + unitData.maxHealth;
    }

    private void OnMouseDown()
    {
        if (unitSelectionManager == null)
        {
            return;
        }

        UnitToken attacker = unitSelectionManager.selectedUnit;

        if (attacker != null && unitSelectionManager.currentUnitState == UnitState.UnitFactionAbility)
        {
            unitSelectionManager.TryUseFactionAbility(this);
            return;
        }

        if (movementEnabled)
        {
            if (unitSelectionManager.selectedUnit != this)
            {
                return;
            }

            isDragging = true;
            startingPosition = transform.position;
            CursorManager.instance.SetHoldingUnitCursor();

            if (attackEnabled)
            {
                CancelUnitAttack();
            }

            return;
        }

        if (attacker != null && unitSelectionManager.currentUnitState == UnitState.UnitAttacking)
        {
            attacker.TryAttack(this);
            return;
        }  

        unitSelectionManager.SelectUnit(this);

    }

    private void OnMouseDrag()
    {
        if (!movementEnabled)
        {
            return;
        }

        if (unitSelectionManager == null)
        {
            Debug.LogError(gameObject.name + " has no UnitSelectionManager assigned.");
            return;
        }

        if (unitSelectionManager.selectedUnit != this)
        {
            return;
        }

        if (!isDragging)
        {
            return;
        }

        if (mainCamera == null)
        {
            return;
        }

        Vector3 mousePosition =
            mainCamera.ScreenToWorldPoint(Input.mousePosition);

        mousePosition.z = 0;

        transform.position = mousePosition;
    }

    private void OnMouseUp()
    {
        if (!isDragging)
        {
            return;
        }

        isDragging = false;
        CursorManager.instance.SetNormalCursor();

        GridCell targetCell = gridManager.GetCellFromWorld(transform.position - visualOffset);

        if (targetCell != null && reachableCells.Contains(targetCell) && targetCell != currentCell)
        {
            if (!activationStarted)
            {
                bool activationConfirmed = unitSelectionManager.ConfirmActivation(this);

                if (!activationConfirmed)
                {
                    transform.position = startingPosition;

                    return;
                }
            }

            MoveToCell(targetCell);

            hasMovedThisActivation = true;
            unitSelectionManager.RefreshUnitUI();
        }
        else
        {
            transform.position = startingPosition;
        }

        ClearMovementHighlights();
        movementEnabled = false;

        if (unitSelectionManager != null)
        {
            unitSelectionManager.currentUnitState = UnitState.UnitSelected;
        }
    }

    private void OnMouseEnter()
    {
        if (CursorManager.instance == null)
        {
            return;
        }

        UnitToken attacker = unitSelectionManager.selectedUnit;

        if (attacker != null && unitSelectionManager.currentUnitState == UnitState.UnitFactionAbility)
        {
            if (attacker.CanUseFactionAbility(this))
            {
                CursorManager.instance.SetAttackCursor();
            }
            else
            {
                CursorManager.instance.SetNormalCursor();
            }

            return;
        }

        if (attacker != null && unitSelectionManager.currentUnitState == UnitState.UnitAttacking)
        {
            if (attacker.CanAttackUnit(this))
            {
                CursorManager.instance.SetAttackCursor();
            }
            else
            {
                CursorManager.instance.SetNormalCursor();
            }

            return;
        }

        if (turnManager.IsPlayerTurn(owner))
        {
            CursorManager.instance.SetHoverGrabbableCursor();
        }
    }

    private void OnMouseExit()
    {
        if (CursorManager.instance == null)
        {
            return;
        }

        if (!isDragging)
        {
            CursorManager.instance.SetNormalCursor();
        }
    }

    private void ClearMovementHighlights()
    {
        foreach (GridCell cell in reachableCells)
        {
            cell.ClearHighlight();
        }

        reachableCells.Clear();
    }

    private void MoveToCell(GridCell newCell)
    {
        if (currentCell != null)
        {
            currentCell.occupyingUnit = null;
        }

        currentCell = newCell;
        currentCell.occupyingUnit = this;

        transform.position = currentCell.transform.position + visualOffset;

        Debug.Log("Grid Position: " + currentCell.gridPosition);
    }

    public void SetSelected(bool selected)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (selected)
        {
            spriteRenderer.color = Color.yellow;
        }
        else
        {
            spriteRenderer.color = normalColor;
        }
    }

    public void BeginUnitMovement()
    {
        if (unitData == null || currentCell == null || turnManager == null)
        {
            return;
        }

        movementEnabled = true;

        reachableCells = gridManager.GetReachableCells(currentCell, unitData.movementSpeed, this);
    
        foreach (GridCell cell in reachableCells)
        {
            if (cell != currentCell)
            {
                cell.GridHighlight(Color.green);
            }
        }
    }

    public void CancelUnitMovement()
    {
        ClearMovementHighlights();
        movementEnabled = false;
        isDragging = false;

        if (currentCell != null)
        {
            transform.position = currentCell.transform.position + visualOffset;
        }

        if (CursorManager.instance != null)
        {
            CursorManager.instance.SetNormalCursor();
        }
    }

    public void StartActivation()
    {
        activationStarted = true;

        Debug.Log("Unit Activation Started: " + unitData.unitName);
    }

    public void EndActivation()
    {
        HasHoldPosition();

        activationStarted = false;
        hasMovedThisActivation = false;
        hasAttackedThisActivation = false;

        CancelUnitMovement();
        CancelUnitAttack();

        Debug.Log("Unit Activation Ended: " + unitData.unitName);
    }

    public void BeginUnitAttack()
    {
        if (unitData == null || currentCell == null)
        {
            return;
        }

        attackEnabled = true;
        List<GridCell> cellsInRange = gridManager.GetAttackableCells(currentCell, unitData.attackRange);
        attackableCells.Clear();

        foreach (GridCell cell in cellsInRange)
        {
            if (gridManager.HasLineOfSight(currentCell, cell))
            {
                attackableCells.Add(cell);
                cell.GridHighlight(new Color(1f, 0.55f, 0.25f));
            }
        }

        if (movementEnabled)
        {
            CancelUnitMovement();
        }
    }

    public void CancelUnitAttack()
    {
        foreach (GridCell cell in attackableCells)
        {
            cell.ClearHighlight();
        }

        attackableCells.Clear();
        attackEnabled = false;
    }

    public bool CanAttackUnit(UnitToken targetUnit)
    {
        if (targetUnit == null)
        {
            return false;
        }

        if (!attackEnabled)
        {
            return false;
        }

        if (targetUnit.owner == owner)
        {
            return false;
        }

        if (!attackableCells.Contains(targetUnit.currentCell))
        {
            return false;
        }

        if (!gridManager.HasLineOfSight(currentCell, targetUnit.currentCell))
        {
            return false;
        }

        return true;
    }

    public void TryAttack(UnitToken targetUnit)
    {

        if (!CanAttackUnit(targetUnit))
        {
            return;
        }

        if (!activationStarted)
        {
            bool activationConfirmed =  unitSelectionManager.ConfirmActivation(this);

            if (!activationConfirmed)
            {
                return;
            }
        }

        ResolveAttack(targetUnit);
    }

    private int GetPassiveAccuracyBonus(UnitToken targetUnit)
    {
        if (unitData == null)
        {
            return 0;
        }

        int bonus = 0;

        if (unitData.passiveType == PassiveType.CarefulAim)
        {
            if (!hasMovedThisActivation)
            {
                bonus += 1;
            }
        }

        if (unitData.passiveType == PassiveType.Relentless)
        {
            if (currentHealth <= 4)
            {
                bonus += 1;
            }
        }

        if (unitData.passiveType == PassiveType.PackHunter && HasPackHunter(targetUnit))
        {
            bonus += 1;
        }

        return bonus;
    }

    private void ResolveAttack(UnitToken targetUnit)
    {
        bool usingSwarm = targetUnit.swarmActive && targetUnit.swarmOwner == owner && unitData.faction == UnitFaction.DemonicHorde;
        int swarmAccuracyBonus = 0;
        int swarmDamageBonus = 0;

        int fumesDamageMod = nextAttackDamageMod;
        nextAttackDamageMod = 0;
        int criticalDamageBonus = 0;

        if (usingSwarm)
        {
            swarmAccuracyBonus = 1;
            swarmDamageBonus = 1;
        }

        int accuracyRoll = Random.Range(1,7);
        int accuracyBonus = GetPassiveAccuracyBonus(targetUnit);
        int totalAccuracy = accuracyRoll + accuracyBonus + swarmAccuracyBonus;

        if (accuracyRoll == 6)
        {
            if (actionLogUI != null)
            {
                actionLogUI.AddLogs(unitData.unitName + " CRITS for +1 damage against " + targetUnit.unitData.unitName + "!" + "(Rolled Accuracy: " + accuracyRoll + " vs Target's Armor: " + targetUnit.unitData.armorValue + ")");
            }            

            criticalDamageBonus = 1;
        }
        else
        {
            if (actionLogUI != null)
            {
                actionLogUI.AddLogs(unitData.unitName + " attacks " + targetUnit.unitData.unitName + ". " + "(Total Accuracy: " + totalAccuracy + " vs Target's Armor: " + targetUnit.unitData.armorValue + ")");
            }
        }
        
        if (totalAccuracy <= targetUnit.unitData.armorValue)
        {
            if (actionLogUI != null)
            {
                actionLogUI.AddLogs(unitData.unitName + " misses " + targetUnit.unitData.unitName + ".");
            }

            if (usingSwarm)
            {
                targetUnit.swarmActive = false;
            }

            FinishAttack();
            return;
        }

        int damageRoll = Random.Range(1, unitData.damageDice + 1);
        int totalDamage = damageRoll + unitData.damageBonus + swarmDamageBonus + fumesDamageMod + criticalDamageBonus;

        if (totalDamage < 0)
        {
            totalDamage = 0;
        }

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(unitData.unitName + " hits for " + totalDamage + " damage.");
        }

        targetUnit.TakeDamage(totalDamage);
        hasAttackedThisActivation = true;

        if (usingSwarm)
        {
            targetUnit.swarmActive = false;
        }

        FinishAttack();
    }

    private void TakeDamage(int damage)
    {
        if (unitData.passiveType == PassiveType.ExperimentalAntidote)
        {
            damage = Mathf.Min(damage, 4);
        }

        if (holdPositionActive)
        {
            damage -= 1;

            if (damage < 0)
            {
                damage = 0;
            }

            holdPositionActive = false;
        }

        if (regenerationProtectionActive)
        {
            damage -= 1;

            if (damage < 0)
            {
                damage = 0;
            }

            regenerationProtectionActive = false;
        }

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
        }

        UpdateHealthDisplay();

        if (currentHealth <= 0)
        {
            DefeatUnit();
        }
    }

    private void FinishAttack()
    {
        CancelUnitAttack();
        hasAttackedThisActivation = true;
        EndActivation();

        if (unitSelectionManager != null)
        {
            unitSelectionManager.currentUnitState = UnitState.UnitSelected;
            unitSelectionManager.RefreshUnitUI();
        }
    }

    private void DefeatUnit()
    {
        if (currentCell != null)
        {
            currentCell.occupyingUnit = null;
        }

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(unitData.unitName + " was defeated. ");
        }

        gameObject.SetActive(false);

        if (gameManager != null)
        {
            gameManager.CheckGameOver();
        }
    }

    private FactionAbilityType GetFactionAbilityType()
    {
        if (unitData.faction == UnitFaction.FungalCrusaders)
        {
            return FactionAbilityType.Regeneration;
        }

        if (unitData.faction == UnitFaction.CarrionCrows)
        {
            return FactionAbilityType.InvigoratingFumes;
        }

        if (unitData.faction == UnitFaction.DemonicHorde)
        {
            return FactionAbilityType.Swarm;
        }

        return FactionAbilityType.None;
    }

    private bool IsAdjacentToOwnedUnit(UnitToken targetUnit)
    {
        List<GridCell> adjacentCells = gridManager.GetAdjacentCells(targetUnit.currentCell);

        foreach (GridCell cell in adjacentCells)
        {
            UnitToken adjacentUnit = cell.occupyingUnit;

            if (adjacentUnit == null)
            {
                continue;
            }

            if (adjacentUnit.owner == owner)
            {
                return true;
            }
        }

        return false;
    }

    public bool CanUseFactionAbility(UnitToken targetUnit)
    {
        if (targetUnit == null)
        {
            return false;
        }

        FactionAbilityType factionAbility = GetFactionAbilityType();

        if (factionAbility == FactionAbilityType.Regeneration)
        {
            return targetUnit.owner == owner;
        }

        if (factionAbility == FactionAbilityType.Swarm)
        {
            if (targetUnit.owner == owner)
            {
                return false;
            }

            int remaingHordeUnits = gridManager.CountFactionUnits(owner, UnitFaction.DemonicHorde);

            if (remaingHordeUnits == 1)
            {
                return true;
            }

            int adjacentHordeUnits = CountAdjacentHordeUnits(targetUnit);

            return adjacentHordeUnits >= 2;
        }

        if (factionAbility == FactionAbilityType.InvigoratingFumes)
        {
            if (targetUnit.owner == owner)
            {
                return true;
            }

            return IsAdjacentToOwnedUnit(targetUnit);
        }

        return false;
    }

    public void UseFactionAbilityOn(UnitToken targetUnit)
    {
        FactionAbilityType factionAbility = GetFactionAbilityType();

        if (factionAbility == FactionAbilityType.Regeneration)
        {
            UseRegeneration(targetUnit);
        }

        if (factionAbility == FactionAbilityType.Swarm)
        {
            UseSwarm(targetUnit);
        }

        if (factionAbility == FactionAbilityType.InvigoratingFumes)
        {
            UseInvigoratingFumes(targetUnit);
        }
    }

    public void SetFactionHighlight(bool highlighted)
    {
        if (highlighted)
        {
            spriteRenderer.color = new Color(0.15f, 0.05f, 1f);
        }
        else
        {
            if (unitSelectionManager != null && unitSelectionManager.selectedUnit == this)
            {
                spriteRenderer.color = Color.yellow;
            }
            else
            {
                spriteRenderer.color = normalColor;                
            }
        }
    }

    public void HealUnit(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        if (currentHealth <= 0)
        {
            return;
        }

        int OldHealthValue = currentHealth;
        currentHealth += amount;

        if (currentHealth > unitData.maxHealth)
        {
            currentHealth = unitData.maxHealth;
        }

        UpdateHealthDisplay();

        int amountHealed = currentHealth - OldHealthValue;

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(unitData.unitName + " healed for " + amountHealed + " health.");
        }

        CheckAdjacentSermonOfRenewal();

        if (unitSelectionManager != null)
        {
            unitSelectionManager.RefreshUnitUI();
        }
    }

    private void UseRegeneration(UnitToken targetUnit)
    {
        int healRoll = Random.Range(1, 5);
        int totalHealing = healRoll;

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(targetUnit.unitData.unitName + "'s flesh begins to regenerate.");
        }

        targetUnit.HealUnit(totalHealing);
        targetUnit.regenerationProtectionActive = true;

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(targetUnit.unitData.unitName + " gains spore protection. (-1 damage taken from the next hit)");
        }
    }

    private void CheckAdjacentSermonOfRenewal()
    {
        List<GridCell> adjacentCells = gridManager.GetAdjacentCells(currentCell);

        foreach (GridCell cell in adjacentCells)
        {
            UnitToken adjacentUnit = cell.occupyingUnit;

            if (adjacentUnit == null)
            {
                continue;
            }

            if (adjacentUnit.owner != owner)
            {
                continue;
            }

            if (adjacentUnit.unitData.passiveType != PassiveType.SermonOfRenewal)
            {
                continue;
            }

            adjacentUnit.HealFromSermon();
        }
    }

    private void HealFromSermon()
    {
        if (currentHealth <= 0)
        {
            return;
        }

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs("The sermon of renewal empowers the heal. (+1 health restored)");
        }

        currentHealth += 1;

        if (currentHealth > unitData.maxHealth)
        {
            currentHealth = unitData.maxHealth;
        }

        UpdateHealthDisplay();
    }

    private bool HasPackHunter(UnitToken targetUnit)
    {
        if (unitData.passiveType != PassiveType.PackHunter)
        {
            return false;
        }

        List<GridCell> adjacentCells = gridManager.GetAdjacentCells(targetUnit.currentCell);

        foreach (GridCell cell in adjacentCells)
        {
            UnitToken adjacentUnit = cell.occupyingUnit;

            if (adjacentUnit == null)
            {
                continue;
            }

            if (adjacentUnit == this)
            {
                continue;
            }

            if (adjacentUnit.owner == owner && adjacentUnit.unitData.faction == unitData.faction)
            {
                return true;
            }
        }

        return false;
    }

    private void HasHoldPosition()
    {
        if (unitData.passiveType != PassiveType.HoldPosition)
        {
            return;
        }

        holdPositionActive = false;

        List<GridCell> adjacentCells = gridManager.GetAdjacentCells(currentCell);

        foreach (GridCell cell in adjacentCells)
        {
            if (cell.occupyingTerrain != null)
            {
                holdPositionActive = true;
            }

            return;
        }
    }

    private int CountAdjacentHordeUnits(UnitToken targetUnit)
    {
        int count = 0;

        List<GridCell> adjacentCells = gridManager.GetAdjacentCells(targetUnit.currentCell);

        foreach (GridCell cell in adjacentCells)
        {
            UnitToken adjacentUnit = cell.occupyingUnit;

            if (adjacentUnit == null)
            {
                continue;
            }

            if (adjacentUnit.owner == owner && adjacentUnit.unitData.faction == UnitFaction.DemonicHorde)
            {
                count++;
            }
        }

        return count;
    }

    private void UseSwarm(UnitToken targetUnit)
    {
        targetUnit.swarmActive = true;
        targetUnit.swarmOwner = owner;

        if (actionLogUI != null)
        {
            actionLogUI.AddLogs(targetUnit.unitData.unitName + " is marked by the swarm. (+1 to attack and accuracy from the next hit)");
        }
    }

    private void UseInvigoratingFumes(UnitToken targetUnit)
    {
        int coinFlip = Random.Range(0, 2);
        bool heads = coinFlip == 1;

        if (targetUnit.owner == owner)
        {
            if (heads)
            {
                targetUnit.nextAttackDamageMod = 2;

                if (actionLogUI != null)
                {
                    actionLogUI.AddLogs(targetUnit.unitData.unitName + " absorbs empowering fumes. (+2 damage for next attack)");
                }
            }
            else
            {
                if (actionLogUI != null)
                {
                    actionLogUI.AddLogs(targetUnit.unitData.unitName + " absorbs regenerative fumes.");
                }

                targetUnit.HealUnit(1);
            }
        }
        else
        {
            if (heads)
            {
                targetUnit.nextAttackDamageMod = -1;

                if (actionLogUI != null)
                {
                    actionLogUI.AddLogs(targetUnit.unitData.unitName + " absorbs weakening fumes. (-1 damage for next attack)");
                }
            }
            else
            {
                if (actionLogUI != null)
                {
                    actionLogUI.AddLogs(targetUnit.unitData.unitName + " absorbs poisonous fumes.");
                    actionLogUI.AddLogs(targetUnit.unitData.unitName + " takes 2 damage.");                    
                }

                targetUnit.TakeDamage(2);
            }
        }
    }

}
