using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("Left Panel Buttons")]
    [SerializeField] private Button trapsButton;
    [SerializeField] private Button monstersButton;

    [Header("Button Sprites")]
    [SerializeField] private Sprite trapsOnSprite;
    [SerializeField] private Sprite trapsOffSprite;
    [SerializeField] private Sprite monstersOnSprite;
    [SerializeField] private Sprite monstersOffSprite;

    [Header("Center Panel Windows")]
    [SerializeField] private GameObject trapsWindow;
    [SerializeField] private GameObject monstersWindow;

    [Header("Right Panel Elements")]
    [SerializeField] private Image heroImage;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Preparation Timer")]
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("External References")]
    [SerializeField] private GameManager gameManager;

    private Entity heroEntity;

    private void Start()
    {
        trapsButton.onClick.AddListener(() => SwitchWindow(true));
        monstersButton.onClick.AddListener(() => SwitchWindow(false));
        SwitchWindow(true);

        if (gameManager != null)
        {
            gameManager.OnHeroSpawned += SubscribeToHero;
            gameManager.OnPreparationTimerTick += UpdateTimerUI;
            gameManager.OnLevelChanged += UpdateLevelUI; // <<< Подписка
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnHeroSpawned -= SubscribeToHero;
            gameManager.OnPreparationTimerTick -= UpdateTimerUI;
            gameManager.OnLevelChanged -= UpdateLevelUI; // <<< Отписка
        }

        if (heroEntity != null)
            heroEntity.OnDamage -= OnHeroDamaged;
    }

    private void SwitchWindow(bool showTraps)
    {
        trapsWindow.SetActive(showTraps);
        monstersWindow.SetActive(!showTraps);

        trapsButton.image.sprite = showTraps ? trapsOnSprite : trapsOffSprite;
        monstersButton.image.sprite = showTraps ? monstersOffSprite : monstersOnSprite;
    }

    private void SubscribeToHero(Entity hero)
    {
        if (heroEntity != null)
            heroEntity.OnDamage -= OnHeroDamaged;

        heroEntity = hero;

        if (heroEntity != null)
        {
            heroEntity.OnDamage += OnHeroDamaged;
            OnHeroDamaged(heroEntity.currentHealth, heroEntity.maxHealth);
        }
    }

    private void OnHeroDamaged(int current, int max)
    {
        if (hpText != null)
        {
            current = Mathf.Max(0, current);
            hpText.text = $"HP:\n {current}/{max}";
        }
    }

    private void UpdateTimerUI(float timeLeft)
    {
        if (timerText == null) return;

        if (timeLeft >= 0f)
        {
            timerText.enabled = true;
        }
        else
        {
            timerText.enabled = false;
        }

        timeLeft = Mathf.Max(0, timeLeft);
        int minutes = Mathf.FloorToInt(timeLeft / 60);
        int seconds = Mathf.FloorToInt(timeLeft % 60);
        timerText.text = $"{seconds:00}";
    }

    private void UpdateLevelUI(int newLevel)
    {
        if (levelText != null)
            levelText.text = $"Lvl. {newLevel}";
    }
}
