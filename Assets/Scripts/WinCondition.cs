using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class WinCondition : MonoBehaviour
{
    [Header("Referência do Gerenciador")]
    public GameObject ScoreManager; // Arraste o objeto que tem o script ScoreManager aqui

    [Header("Configurações de UI")]
    public GameObject winText;      // O texto de "Vitória"
    public GameObject gameOverPanel; // O painel que tem o botão de reiniciar
    public string victoryMessage = "Parabens! Voce fez 3 pontos!";

    [Header("Regras de Jogo")]
    public int scoreToWin = 3;

    [Header("Reinicio")]
    public KeyCode restartKey = KeyCode.R;

    private bool gameFinished = false;

    void Start()
    {
        Time.timeScale = 1;
        gameFinished = false;
        Score.ResetScore();

        // Esconde os avisos ao começar/reiniciar
        if (winText != null) winText.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (gameFinished)
        {
            if (Input.GetKeyDown(restartKey))
            {
                Load();
            }

            return;
        }

        // Checa se o scoreManager foi arrastado e se atingiu a meta
        // Verifique se no seu ScoreManager a variável se chama 'score' ou 'pontos'
        // Use o valor estático de Score para evitar CS0176
        if (Score.scoreValue >= scoreToWin)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameFinished = true;
        
        if (winText != null)
        {
            winText.SetActive(true);

            // Atualiza automaticamente o texto de vitoria, se houver componente de texto no objeto.
            TMP_Text tmpText = winText.GetComponent<TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = victoryMessage;
            }
            else
            {
                Text legacyText = winText.GetComponent<Text>();
                if (legacyText != null)
                {
                    legacyText.text = victoryMessage;
                }
            }
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        Time.timeScale = 0; // Pausa o jogo para mostrar o resultado
    }

    public void GameOverActive()
    {
        if (!gameFinished)
        {
            gameFinished = true;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void Load()
    {
        Score.ResetScore();
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}