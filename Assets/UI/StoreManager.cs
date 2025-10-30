using UnityEngine;
using TMPro;

public class StoreManager : MonoBehaviour
{
    [Header("Store Data")]
    [SerializeField] private BuildableItem[] trapItems;
    [SerializeField] private BuildableItem[] monsterItems;

    [Header("UI References")]
    [SerializeField] private Transform trapsContainer;
    [SerializeField] private Transform monstersContainer;
    [SerializeField] private GameObject storeElementPrefab;
    [SerializeField] private TMP_Text currencyText;

    [Header("External References")]
    [SerializeField] private BuildManager buildManager;
    [SerializeField] private GameManager gameManager; // добавлена ссылка на GameManager

    private void Start()
    {
        GenerateStoreSection(trapItems, trapsContainer);
        GenerateStoreSection(monsterItems, monstersContainer);

        // Подписываемся на изменение валюты
        if (gameManager != null)
        {
            gameManager.OnCurrencyChanged.AddListener(UpdateCurrencyUI);
            UpdateCurrencyUI(gameManager.Currency); // сразу обновляем при старте
        }
        else
        {
            Debug.LogWarning("StoreManager: ссылка на GameManager не установлена!");
        }
    }

    private void OnDestroy()
    {
        //отписываемся при уничтожении
        if (gameManager != null)
            gameManager.OnCurrencyChanged.RemoveListener(UpdateCurrencyUI);
    }

    private void GenerateStoreSection(BuildableItem[] items, Transform container)
    {
        if (container == null || storeElementPrefab == null)
        {
            Debug.LogError("StoreManager: контейнер или префаб не назначены!");
            return;
        }

        // очищаем старые карточки
        foreach (Transform child in container)
            Destroy(child.gameObject);

        // создаем новые карточки
        foreach (var item in items)
        {
            GameObject elementObj = Instantiate(storeElementPrefab, container);
            var element = elementObj.GetComponent<StoreElement>();
            element.Setup(item, buildManager);
        }
    }

    //Метод для обновления текста валюты
    private void UpdateCurrencyUI(int newCurrency)
    {
        if (currencyText != null)
            currencyText.text = newCurrency.ToString();
    }
}
