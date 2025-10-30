using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using IDosGames;

public class GameManager : MonoBehaviour
{
    public enum GamePhase
    {
        Preparation,
        Raid
    }

    [Header("References")]
    public GameObject heroPrefab;
    public DungeonGenerator dungeonGenerator; // ссылка на генератор подземелья

    public GameObject currentHero;
    public Hero CurrentHeroEntity { get; private set; }

    [Header("UI References")]
    public GameObject gameOverWindow;

    // События
    public event Action<Entity> OnHeroSpawned;
    public event Action<GamePhase> OnPhaseChanged;
    public event Action<float> OnPreparationTimerTick;

    // ================== ЭКОНОМИКА ==================
    [Header("Economy")]
    [SerializeField] private int startCurrency = 100;
    [SerializeField] private int rewardPerRaid = 50;
    public int Currency { get; private set; }

    public UnityEvent<int> OnCurrencyChanged;
    public event Action<int> OnLevelChanged;
    // =====================================================

    // ================== ИГРОВАЯ ЛОГИКА ==================
    [Header("Game Loop")]
    [SerializeField] private float preparationDuration = 15f;
    public GamePhase CurrentPhase { get; private set; }

    public int Level { get; private set; } = 1;

    private Coroutine phaseCoroutine;
    private bool gameOver = false;

    private Point heroSpawnPoint; // теперь это Point, а не Transform
    // =====================================================

    void Awake()
    {
        Currency = startCurrency;
        OnCurrencyChanged?.Invoke(Currency);
        if (gameOverWindow != null)
            gameOverWindow.SetActive(false);
    }

    void Start()
    {
        // Генерируем подземелье
        if (dungeonGenerator != null)
        {
            dungeonGenerator.GenerateDungeon();
            heroSpawnPoint = dungeonGenerator.spawnPoint;
        }
        else
        {
            Debug.LogError("DungeonGenerator не назначен в GameManager!");
        }

        StartPreparationPhase();
        OnLevelChanged?.Invoke(Level);
    }

    // ================== ЭКОНОМИКА ==================
    public bool TrySpendCurrency(int amount)
    {
        if (Currency < amount)
            return false;

        Currency -= amount;
        OnCurrencyChanged?.Invoke(Currency);
        return true;
    }

    public void AddCurrency(int amount)
    {
        Currency += amount;
        OnCurrencyChanged?.Invoke(Currency);

        // IDOS GAMES

        if (Level % 5 == 0)
        {
            ClaimRewardSystem.ClaimCoinReward(5, 1);
        }
        else
        {
            ClaimRewardSystem.ClaimCoinReward(1, 1);
        }

    }
    // =====================================================

    // ================== ЭТАПЫ ИГРЫ ==================
    private void StartPreparationPhase()
    {
        if (gameOver) return;

        CurrentPhase = GamePhase.Preparation;
        OnPhaseChanged?.Invoke(CurrentPhase);
        Debug.Log("=== Preparation Phase Started ===");

        if (phaseCoroutine != null)
            StopCoroutine(phaseCoroutine);
        phaseCoroutine = StartCoroutine(PreparationTimer());
    }

    private IEnumerator PreparationTimer()
    {
        float timer = preparationDuration;
        while (timer > 0)
        {
            timer -= Time.deltaTime;
            OnPreparationTimerTick?.Invoke(timer);
            yield return null;
        }

        StartRaidPhase();
    }

    private void StartRaidPhase()
    {
        if (gameOver) return;

        CurrentPhase = GamePhase.Raid;
        OnPhaseChanged?.Invoke(CurrentPhase);
        Debug.Log("=== Raid Phase Started ===");

        SpawnHero();

        if (CurrentHeroEntity != null)
        {
            CurrentHeroEntity.OnEscaped += OnHeroEscaped;

            PathFollower pathFollower = CurrentHeroEntity.GetComponent<PathFollower>();
            if (pathFollower != null)
            {
                pathFollower.OnPathCompleted += OnHeroCompletedPath;
            }
        }
    }

    private void OnHeroEscaped(Hero escapedHero)
    {
        Debug.Log("Hero escaped! Raid completed!");

        escapedHero.OnEscaped -= OnHeroEscaped;

        if (currentHero != null)
            Destroy(currentHero);

        Level++;
        OnLevelChanged?.Invoke(Level);
        
        AddCurrency(rewardPerRaid);
        StartPreparationPhase();
    }

    private void OnHeroCompletedPath()
    {
        Debug.Log("Hero reached the end of the dungeon! GAME OVER!");

        gameOver = true;

        if (currentHero != null)
            Destroy(currentHero);

        if (gameOverWindow != null)
            gameOverWindow.SetActive(true);
        else
            Debug.LogWarning("GameOverWindow not assigned!");
    }

    // ================== СПАВН ГЕРОЯ ==================
    public void SpawnHero()
    {
        if (heroPrefab == null || heroSpawnPoint == null)
        {
            Debug.LogError("Hero prefab или spawn point не назначены!");
            return;
        }

        if (currentHero != null)
            Destroy(currentHero);

        currentHero = Instantiate(heroPrefab, heroSpawnPoint.transform.position, Quaternion.identity);
        CurrentHeroEntity = currentHero.GetComponent<Hero>();

        if (CurrentHeroEntity == null)
        {
            Debug.LogError("Hero prefab не содержит компонент Hero!");
            return;
        }

        PathFollower pathFollower = currentHero.GetComponent<PathFollower>();
        if (pathFollower == null)
        {
            Debug.LogError("Hero prefab не содержит компонент PathFollower!");
            return;
        }

        pathFollower.pathPoints = dungeonGenerator.pathPoints;
        pathFollower.mover.ResumeMovement();

        CurrentHeroEntity.ApplyLevelScaling(Level);

        Debug.Log("Hero spawned and path assigned.");
        OnHeroSpawned?.Invoke(CurrentHeroEntity);
    }

    // ================== ПЕРЕЗАПУСК ИГРЫ ==================
    public void RestartGame()
    {
        Debug.Log("Restarting scene...");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
