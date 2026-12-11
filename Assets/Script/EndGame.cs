
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGame : MonoBehaviour
{
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private TMP_Text resultText;

    private bool isGameEnded;

    private void Awake()
    {
        Time.timeScale = 1f;

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(false);
        }

        isGameEnded = false;
    }

    public void OnWinGame()
    {
        ShowEndGame("YOU WIN");
    }

    public void OnPlayerDied()
    {
        ShowEndGame("PLAY AGAIN");
    }

    private void ShowEndGame(string message)
    {

        if (isGameEnded) return;

        isGameEnded = true;

        if (resultText != null)
        {
            resultText.text = message;
        }

        if (endGamePanel != null)
        {
            endGamePanel.SetActive(true);
        }


        Time.timeScale = 0f;
    }


    public void ResetGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
