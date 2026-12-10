using UnityEngine;
using System.Collections.Generic;

public class TerrainManager : MonoBehaviour
{
    [Header("Level")]
    public List<LevelCardData> levelCards = new List<LevelCardData>();
    public LevelCardData currentLevel;

    [Header("Managers")]
    public GridManager gridManager;

    [Header("Terrain")]
    public GameObject terrainPrefab;

    private void Start()
    {
        SelectRandomLevel();
        LoadLevelCard();
    }

    public void LoadLevelCard()
    {
        foreach (TerrainPlacement placement in currentLevel.terrainPlacements)
        {
            PlaceTerrain(placement.gridPosition, placement.terrainData);
        }
    }

    private void PlaceTerrain(Vector2Int gridPosition, TerrainData terrainData)
    {
        GridCell cell = gridManager.GetCell(gridPosition);

        if (cell == null)
        {
            return;
        }

        if (terrainData == null)
        {
            return;
        }

        GameObject terrainObject = Instantiate(terrainPrefab, cell.transform.position, Quaternion.identity);
        TerrainToken terrainToken = terrainObject.GetComponent<TerrainToken>();

        terrainToken.SetupTerrain(terrainData, cell);
        cell.occupyingTerrain = terrainToken;

        if (terrainData.blockMovement)
        {
            cell.isWalkable = false;
        }
    }

    private void SelectRandomLevel()
    {
        int randomLevel = Random.Range(0, levelCards.Count);
        currentLevel = levelCards[randomLevel];
    }
}
