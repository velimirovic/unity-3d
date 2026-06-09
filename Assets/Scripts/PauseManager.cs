using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;

    private bool isPaused = false;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    void Update()
    {
        // Escape dugme pauzira/unpauzira igru
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pausePanel.SetActive(true);

        // Time.timeScale = 0 zaustavlja sve fizicke procese i animacije
        Time.timeScale = 0f;

        // Prikazujemo kursor tokom pauze
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);

        // Vracamo normalno vreme
        Time.timeScale = 1f;

        // Sakrivamo kursor tokom igre
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartGame()
    {
        // Vracamo normalno vreme pre restarta
        Time.timeScale = 1f;

        // Ponovo ucitavamo trenutnu scenu
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        // U Unity Editoru zaustavlja Play mod, u buildu zatvara aplikaciju
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
