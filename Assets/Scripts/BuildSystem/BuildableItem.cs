using UnityEngine;

[CreateAssetMenu(menuName = "Dungeon/Buildable Item")]
public class BuildableItem : ScriptableObject
{
    [Header("General")]
    public string itemName;
    public Sprite icon;
    public string description;
    public int price;
    public BuildCategory category;

    [Header("Prefab Settings")]
    public GameObject prefab;              // объект, если он создаётся
    public Sprite previewSprite;           // для предпросмотра
    public PlacementType placementType;    // только для ловушек
    public LayerMask obstacleMask;
}
