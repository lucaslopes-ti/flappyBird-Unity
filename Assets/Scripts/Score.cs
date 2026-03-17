using UnityEngine;
using UnityEngine.UI;
public class Score : MonoBehaviour
{
    public Text scoreTxt;
    public static float scoreValue;
    public int scoreToWin = 3;

    private GameOver gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreValue = 0;
        scoreTxt.text = scoreValue.ToString();
        gameManager = FindFirstObjectByType<GameOver>();
    }

    // Update is called once per frame
    void Update()
    {
        scoreTxt.text = scoreValue.ToString();

        if (!GameOver.gameEnded && scoreValue >= scoreToWin)
        {
            if (gameManager == null)
            {
                gameManager = FindFirstObjectByType<GameOver>();
            }

            if (gameManager != null)
            {
                gameManager.WinActive((int)scoreValue);
            }
        }
    }

    // Reseta o score para 0 (usado ao reiniciar o jogo)
    public static void ResetScore()
    {
        scoreValue = 0;
    }
}
