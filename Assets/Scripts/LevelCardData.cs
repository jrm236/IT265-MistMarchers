using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class TerrainPlacement
{
    public TerrainData terrainData;
    public Vector2Int gridPosition;
}

[CreateAssetMenu(fileName = "NewLevelCard", menuName = "Level Card Data")]

public class LevelCardData : ScriptableObject
{
    [Header("Info")]
    public string levelName;

    [Header("Layout")]
    public List<TerrainPlacement> terrainPlacements = new List<TerrainPlacement>();
}
