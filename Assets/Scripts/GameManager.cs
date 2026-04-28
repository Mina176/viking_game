using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private static bool isRestarting = false;

    [Header("UI Panels")]
    public GameObject startScreen;
    public GameObject gameOverScreen;

    [Header("Kill Counter")]
    public Text killText;
    private int kills = 0;
[HideInInspector] public bool isPlaying = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 0f;
        isPlaying = false;
        startScreen.SetActive(true);
        gameOverScreen.SetActive(false);
        if (killText != null) killText.text = "Kills: 0";

       if (isRestarting)
        {
            // ✅ Skip main menu, go straight into game
            isRestarting = false;
            startScreen.SetActive(false);
            Time.timeScale = 1f;
            isPlaying = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            // First time opening — show main menu
            startScreen.SetActive(true);
            Time.timeScale = 0f;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

StartCoroutine(EnablePlayerNextFrame());

    }
private System.Collections.IEnumerator EnablePlayerNextFrame()
{
    yield return new WaitForSecondsRealtime(0.1f); // ✅ Real time, not game time
    isPlaying = true;  // ✅ Now attacks are allowed
}
    void Update() // ✅ Removed static
    {
        if (Time.timeScale == 0f)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void StartGame()
    {
        startScreen.SetActive(false);
        Time.timeScale = 1f;
isPlaying = false;

    Input.ResetInputAxes();     StartCoroutine(EnablePlayerNextFrame());

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void AddKill()
    {
        kills++;
        if (killText != null) killText.text = "Kills: " + kills;
    }

    public void GameOver()

    {
            if (gameOverScreen == null)
    {
        Debug.LogError("GameOver panel is NOT assigned in GameManager Inspector!");
        return;
    }
        isPlaying = false; 
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f; // ✅ Added — pauses the game on death

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void RestartGame()
    {isRestarting = true; 
        Time.timeScale = 1f; // ✅ Added — prevents scene loading while paused
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}