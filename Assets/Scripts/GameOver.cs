using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameOver : MonoBehaviour
{
    public GameObject gameOver;
    public static bool gameEnded;

    [Header("Mensagens")]
    public string gameOverMessage = "Game Over";
    public string winMessage = "Parabens! Voce fez {score} pontos!";

    private Text panelText;
    private Score scoreManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1;
        gameEnded = false;

        if (gameOver != null)
        {
            gameOver.SetActive(false);
            panelText = gameOver.GetComponentInChildren<Text>(true);
        }

        scoreManager = FindFirstObjectByType<Score>();
    }

    public void GameOverActive()
    {
        if (gameEnded) return;

        if (scoreManager == null)
        {
            scoreManager = FindFirstObjectByType<Score>();
        }

        int pointsToWin = scoreManager != null ? scoreManager.scoreToWin : 3;
        if (Score.scoreValue >= pointsToWin)
        {
            WinActive((int)Score.scoreValue);
            return;
        }

        gameEnded = true;
        ShowEndPanel(gameOverMessage);
    }

    public void WinActive(int finalScore)
    {
        if (gameEnded) return;

        gameEnded = true;
        string message = winMessage.Replace("{score}", finalScore.ToString());
        ShowEndPanel(message);
    }

    private void ShowEndPanel(string message)
    {
        if (gameOver != null)
        {
            gameOver.SetActive(true);
        }

        if (panelText != null)
        {
            panelText.text = message;
        }

        Time.timeScale = 0;
    }

    public void Load()
    {
        Score.ResetScore();
        gameEnded = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
