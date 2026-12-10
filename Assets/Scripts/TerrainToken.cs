using UnityEngine;

public class TerrainToken : MonoBehaviour
{
    [Header("Terrain Data")]
    public TerrainData terrainData;

    [Header("Grid Position")]
    public GridCell currentCell;

    [Header("Visuals")]
    private SpriteRenderer spriteRenderer;
    public Vector3 visualOffset = new Vector3(0f, 0.2f, 0f);

    public void SetupTerrain(TerrainData newTerrainData, GridCell newCell)
    {
        terrainData = newTerrainData;
        currentCell = newCell;

        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null && terrainData != null && terrainData.terrainSprite != null)
        {
            spriteRenderer.sprite = terrainData.terrainSprite;
        }

        transform.position = currentCell.transform.position + visualOffset;
    }
}
