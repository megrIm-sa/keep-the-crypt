using UnityEngine;
using System; // для Action

public class BuildManager : MonoBehaviour
{
    [Header("References")]
    public Camera cam;
    public Grid grid;
    public Transform objectParent;
    public LayerMask placementMask;
    public LayerMask buildTilesMask;
    public GameManager gameManager;

    [Header("Preview")]
    public SpriteRenderer previewRendererPrefab;
    private SpriteRenderer previewInstance;

    [Header("Current Build Item")]
    public BuildableItem currentItem;

    // ================== EVENT ==================
    public event Action<BuildableItem, GameObject> OnItemBuilt;

    void Update()
    {
        if (currentItem == null)
            return;

        if (gameManager == null || gameManager.CurrentPhase != GameManager.GamePhase.Preparation)
        {
            CancelBuild();
            return;
        }

        HandlePreview();
        HandleInput();
    }

    // ================== PREVIEW ==================

    void HandlePreview()
    {
        Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPos = grid.WorldToCell(worldPos);
        Vector3 cellCenter = grid.GetCellCenterWorld(cellPos);
        cellCenter.z = 0f;

        if (previewInstance == null)
            previewInstance = Instantiate(previewRendererPrefab);

        previewInstance.sprite = currentItem.previewSprite;
        previewInstance.transform.position = cellCenter;

        bool canPlace = CheckPlacement(cellPos);
        previewInstance.color = canPlace ? new Color(0, 1, 0, 0.5f) : new Color(1, 0, 0, 0.5f);
    }

    // ================== INPUT ==================

    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
            TryPlaceItem();

        if (Input.GetMouseButtonDown(1))
            CancelBuild();
    }

    // ================== MAIN PLACEMENT ==================

    void TryPlaceItem()
    {
        if (currentItem == null)
            return;

        if (gameManager == null || gameManager.CurrentPhase != GameManager.GamePhase.Preparation)
        {
            Debug.Log("Нельзя строить во время рейда!");
            return;
        }

        Vector3 worldPos = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPos = grid.WorldToCell(worldPos);
        Vector3 cellCenter = grid.GetCellCenterWorld(cellPos);
        cellCenter.z = 0f;

        if (!CheckPlacement(cellPos))
            return;

        if (!gameManager.TrySpendCurrency(currentItem.price))
        {
            Debug.Log("Недостаточно средств для покупки " + currentItem.itemName);
            return;
        }

        GameObject obj = Instantiate(currentItem.prefab, cellCenter, Quaternion.identity, objectParent);

        if (obj.TryGetComponent(out PlaceableObject placeable))
            placeable.sourceItem = currentItem;

        if (obj.TryGetComponent(out SpellBase spell))
            spell.Cast(cellCenter);

        // ВЫЗЫВАЕМ ИВЕНТ ПОСЛЕ УСПЕШНОГО СТРОИТЕЛЬСТВА
        OnItemBuilt?.Invoke(currentItem, obj);

        // Можно очистить текущий предмет, если хотим одноразовую постройку
        // currentItem = null;
    }

    // ================== CHECK ==================

    bool CheckPlacement(Vector3Int cellPos)
    {
        Vector3 cellCenter = grid.GetCellCenterWorld(cellPos);

        if (Physics2D.OverlapPoint(cellCenter, currentItem.obstacleMask))
            return false;

        bool hasSurface = Physics2D.OverlapPoint(cellCenter, buildTilesMask);

        switch (currentItem.placementType)
        {
            case PlacementType.FloorOnly:
                return hasSurface && IsGroundBelow(cellCenter);
            case PlacementType.CeilingOnly:
                return hasSurface && IsCeilingAbove(cellCenter);
            case PlacementType.Any:
                return hasSurface;
        }

        return false;
    }

    // ================== CANCEL ==================

    void CancelBuild()
    {
        currentItem = null;
        if (previewInstance != null)
            Destroy(previewInstance.gameObject);
    }

    // ================== HELPERS ==================

    bool IsGroundBelow(Vector3 pos)
    {
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.down, 0.6f, placementMask);
        return hit.collider != null;
    }

    bool IsCeilingAbove(Vector3 pos)
    {
        RaycastHit2D hit = Physics2D.Raycast(pos, Vector2.up, 0.6f, placementMask);
        return hit.collider != null;
    }
}
