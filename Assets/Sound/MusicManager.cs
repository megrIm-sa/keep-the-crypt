using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;

    [Header("Music Tracks")]
    [SerializeField] private AudioClip preparationMusic;
    [SerializeField] private AudioClip raidMusic;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
    }

    private void Start()
    {
        if (gameManager != null)
        {
            gameManager.OnPhaseChanged += OnPhaseChanged;
        }
        else
        {
            Debug.LogError("MusicManager: GameManager not found!");
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnPhaseChanged -= OnPhaseChanged;
        }
    }

    private void OnPhaseChanged(GameManager.GamePhase phase)
    {
        switch (phase)
        {
            case GameManager.GamePhase.Preparation:
                PlayMusic(preparationMusic);
                break;

            case GameManager.GamePhase.Raid:
                PlayMusic(raidMusic);
                break;
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("MusicManager: Missing AudioClip for this phase.");
            return;
        }

        if (audioSource.clip == clip && audioSource.isPlaying)
            return;

        audioSource.clip = clip;
        audioSource.Play();
    }
}
