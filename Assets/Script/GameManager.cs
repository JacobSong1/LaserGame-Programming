using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject gameOverUI;

    private bool isGameOver;
    public static GameManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Ensure game runs normally on start
        Time.timeScale = 1f;
        isGameOver = false;

        // Hide UI on start if assigned
        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        // Lock cursor for third person controller
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void LoseGame()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("You have alerted security");

        // Show UI
        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // Pause game
        Time.timeScale = 0f;

        // Unlock cursor so you can click buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }
}