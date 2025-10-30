using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StoreElement : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;

    private BuildableItem currentItem;
    private BuildManager buildManager;

    public void Setup(BuildableItem item, BuildManager manager)
    {
        currentItem = item;
        buildManager = manager;

        if (iconImage) iconImage.sprite = item.icon;
        if (nameText) nameText.text = $"{item.itemName}\nCost: {item.price}";
        if (descriptionText) descriptionText.text = item.description;
    }

    public void OnClick()
    {
        if (buildManager == null)
        {
            Debug.LogError("StoreElement: BuildManager не назначен!");
            return;
        }

        buildManager.currentItem = currentItem;
    }
}
