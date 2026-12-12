using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Referencias del Canvas")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Música de fondo")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Sonidos")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip spawnSound;
    [SerializeField] private AudioClip minionDeathSound;

    [Header("Escenas")]
    [SerializeField] private string menuSceneName = "MainMenu";

    private bool gameEnded;

    public bool GameEnded => gameEnded;

    private void Start()
    {
        Time.timeScale = 1f;

        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);

        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlayerDefeated()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        Time.timeScale = 0f;

        // Detener música de fondo
        if (musicSource != null)
            musicSource.Stop();

        gameOverPanel.SetActive(true);

        if (audioSource != null && gameOverSound != null)
            audioSource.PlayOneShot(gameOverSound);
    }

    public void BossDefeated()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        Time.timeScale = 0f;

        // Detener música de fondo
        if (musicSource != null)
            musicSource.Stop();

        victoryPanel.SetActive(true);

        if (audioSource != null && victorySound != null)
            audioSource.PlayOneShot(victorySound);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    public void PlaySpawnSound()
    {
        if (audioSource != null && spawnSound != null)
            audioSource.PlayOneShot(spawnSound);
    }
    
    public void PlayMinionDeathSound()
    {
        if (audioSource != null && minionDeathSound != null)
            audioSource.PlayOneShot(minionDeathSound);
    }
}


