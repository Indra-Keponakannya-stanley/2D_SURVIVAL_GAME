using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;
    public Button playAgainButton;
    public Button quitButton;

    [Header("Player Reference")]
    public PlayerMovement player;

    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // ✅ PASTIKAN PANEL GAME OVER DISEMBUNYIKAN DI AWAL
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Setup button listeners
        if (playAgainButton != null)
            playAgainButton.onClick.AddListener(RestartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        // Cari player jika belum diassign
        if (player == null)
            player = FindObjectOfType<PlayerMovement>();
    }

    void Update()
    {
        // Test game over dengan tombol (optional)
        if (Input.GetKeyDown(KeyCode.G) && !isGameOver)
        {
            GameOver();
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        // ✅ Tampilkan UI game over HANYA saat game over
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // ✅ BARU DIAKTIFKAN DI SINI
            if (gameOverText != null)
                gameOverText.text = "GAME OVER";
        }

        // Hentikan waktu game
        Time.timeScale = 0f;

        // Nonaktifkan player
        if (player != null)
            player.enabled = false;

        Debug.Log("🎮 Game Over!");
    }

    public void RestartGame()
    {
        // Reset waktu game
        Time.timeScale = 1f;

        // Restart scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Debug.Log("🔄 Restarting Game...");
    }

    public void QuitGame()
    {
        Debug.Log("🚪 Quitting Game...");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }
}