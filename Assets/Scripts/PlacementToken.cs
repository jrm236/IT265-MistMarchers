using UnityEngine;
using System.Collections.Generic;

public class PlacementToken : MonoBehaviour
{
    [Header("Unit Data")]
    public UnitData unitData;

    [Header("Owner")]
    public PlayerID owner;

    [Header("Managers")]
    public PlacementManager placementManager;

    [Header("Token Visual")]
    public Vector3 HandSize = new Vector3(1.5f, 1.5f, 1f);
    public Vector3 GridScale = new Vector3(1f, 1f, 1f);
    private SpriteRenderer spriteRenderer;
    private int normalSortingOrder;

    public float hoverCardHeight = 0.3f;
    private Vector3 handPosition;
    private Vector3 hoverHeight;

    private bool isDragging = false;
    private Camera mainCamera;
    private List<GridCell> placementCells = new List<GridCell>();

    private void Start()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && unitData != null && unitData.unitTokenSprite != null)
        {
            spriteRenderer.sprite = unitData.unitTokenSprite;
            normalSortingOrder = spriteRenderer.sortingOrder;
        }

        SaveHandPosition();
        transform.localScale = HandSize;
    }

    public void SaveHandPosition()
    {
        handPosition = transform.position;
        hoverHeight = handPosition + new Vector3(0f, hoverCardHeight, 0f);
    }

        private void OnMouseEnter()
    {
        if (isDragging)
        {
            return;
        }

        transform.position = hoverHeight;
        spriteRenderer.sortingOrder = 99;
    }

    private void OnMouseExit()
    {
        if (isDragging)
        {
            return;
        }

        transform.position = handPosition;
        spriteRenderer.sortingOrder = normalSortingOrder;
    }

    private void OnMouseDown()
    {
        if (placementManager == null)
        {
            return;
        }

        if (placementManager.placementPlayer != owner)
        {
            return;
        }

        isDragging = true;
        spriteRenderer.sortingOrder = 99;
        transform.localScale = GridScale;
        placementCells = placementManager.gridManager.GetPlacementCells(owner);

        HighlightPlacementCells();
    }

    private void OnMouseDrag()
    {
        if (!isDragging || mainCamera == null)
        {
            return;
        }

        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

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

        GridCell targetCell = placementManager.gridManager.GetCellFromWorld(transform.position);

        if (targetCell != null && placementCells.Contains(targetCell) && targetCell.occupyingUnit == null)
        {
            PlaceUnit(targetCell);
        }
        else
        {
            ReturnToHand();
        }

        ClearPlacementHighlights();
    }

    private void ReturnToHand()
    {
        transform.position = handPosition;
        transform.localScale = HandSize;
        spriteRenderer.sortingOrder = normalSortingOrder;
    }

    private void HighlightPlacementCells()
    {
        foreach (GridCell cell in placementCells)
        {
            if (owner == PlayerID.Player1)
            {
                cell.GridHighlight(new Color(1f, 0.55f, 0.25f));
            }
            else
            {
                cell.GridHighlight(new Color(0.75f, 0.25f, 1f));
            }
        }
    }

    private void ClearPlacementHighlights()
    {
        foreach (GridCell cell in placementCells)
        {
            cell.ClearHighlight();
        }

        placementCells.Clear();
    }

    private void PlaceUnit(GridCell targetCell)
    {
         if (unitData == null || unitData.unitPrefab == null)
        {
            Debug.LogError(unitData.unitName + " has no unit prefab assigned.");
            ReturnToHand();
            return;
        }

        GameObject newUnitObject = Instantiate(unitData.unitPrefab, targetCell.transform.position, Quaternion.identity);
        UnitToken newUnit = newUnitObject.GetComponent<UnitToken>();

        if (newUnit == null)
        {
            Destroy(newUnitObject);
            ReturnToHand();
            return;
        }

        newUnit.unitData = unitData;
        newUnit.owner = owner;
        newUnit.turnManager = placementManager.turnManager;
        newUnit.gridManager = placementManager.gridManager;
        newUnit.unitSelectionManager = placementManager.unitSelectionManager;
        newUnit.currentCell = targetCell;

        targetCell.occupyingUnit = newUnit;
        newUnitObject.transform.position = targetCell.transform.position + newUnit.visualOffset;

        placementManager.UnitPlaced();
        gameObject.SetActive(false);
        placementManager.RefreshHand();

        Debug.Log(unitData.unitName + " placed at " + targetCell.gridPosition);
    }

    public void RefreshTokenVisual()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && unitData != null)
        {
            spriteRenderer.sprite = unitData.unitTokenSprite;
        }
    }
}
