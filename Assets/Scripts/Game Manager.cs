using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Player player;
    [SerializeField] private Spawner spawner;
    [SerializeField] private Text scoreText;
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject gameOver;

    [Header("Audio")]
    [SerializeField] private AudioSource bgAudioSource;
    [SerializeField] private AudioSource deathAudioSource;
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip scoreSound;

    [Header("Music Buttons")]
    [SerializeField] private GameObject musicOnButton;
    [SerializeField] private GameObject musicOffButton;

    private bool isMusicOn = true;

    public int score { get; private set; } = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            DestroyImmediate(gameObject);
        }
        else
        {
            Instance = this;
        }

        
        if (gameOver != null)
            gameOver.SetActive(false);
    }

    private void Start()
    {
        Pause();
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        player.enabled = false;
    }

    public void Play()
    {
        score = 0;
        scoreText.text = score.ToString();
        playButton.SetActive(false);
        gameOver.SetActive(false); // 👈 hide gameOver on restart

        Time.timeScale = 1f;
        player.enabled = true;

        if (deathAudioSource.isPlaying)
            deathAudioSource.Stop();

        bgAudioSource.Stop();
        bgAudioSource.clip = backgroundMusic;
        bgAudioSource.loop = true;
        bgAudioSource.Play();

        Pipes[] pipes = FindObjectsByType<Pipes>(FindObjectsSortMode.None);
        foreach (Pipes pipe in pipes)
            Destroy(pipe.gameObject);
    }

    public void GameOver()
    {
        playButton.SetActive(true);
        gameOver.SetActive(true); 

        Pause();

        bgAudioSource.Stop();
        deathAudioSource.clip = deathSound;
        deathAudioSource.loop = false;
        deathAudioSource.Play();
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();

        if (scoreSound != null)
            bgAudioSource.PlayOneShot(scoreSound);
    }

    public void MusicOn()
    {
        isMusicOn = true;

        // Turn ON all audio sources in the scene
        AudioListener.volume = 1f;

        musicOnButton.SetActive(false);
        musicOffButton.SetActive(true);
    }

    public void MusicOff()
    {
        isMusicOn = false;

        // Turn OFF all audio globally
        AudioListener.volume = 0f;

        musicOnButton.SetActive(true);
        musicOffButton.SetActive(false);
    }
}
