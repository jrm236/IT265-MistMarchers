using UnityEngine;

[CreateAssetMenu(fileName = "NewTerrain", menuName = "Terrain Data")]

public class TerrainData : ScriptableObject
{
    [Header("Identity")]
    public string terrainName;

    [Header("Visuals")]
    public Sprite terrainSprite;

    [Header("Terrain Effects")]
    public bool blockMovement = true;
    public bool blocksAttack = false;
    public int  reduceDamage = 0;
}