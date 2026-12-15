using UnityEngine;

[CreateAssetMenu(fileName = "NewFactionRoster", menuName = "Faction Roster")]

public class FactionRosterData : ScriptableObject
{
    [Header("Faction")]
    public string factionName;
    public UnitFaction faction;
    public Sprite factionIcon;

    [TextArea]
    public string factionDescription;

    [Header("Units")]
    public UnitData tier1Unit;
    public UnitData tier2Unit;
    public UnitData tier3Unit;
}