using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameUI2 : MonoBehaviour
{
    [SerializeField] private GameManager2 gameManager;
    [SerializeField] private Board2 board;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text linesText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameOverPanel;

    public void StartGame()
    {
        // Скрываем стартовую панель.
        startPanel.SetActive(false);
        // Запускаем игровое поле.
        board.StartGame();
        StartCoroutine("RunTimer");
    }

    private IEnumerator RunTimer()
    {
        float elapsedTime = 0f;

        while (true)
        {
            elapsedTime++;

            int totalSeconds = Mathf.FloorToInt(elapsedTime);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            timerText.text = $"Time: {minutes:00}:{seconds:00}";

            yield return new WaitForSeconds(1);
        }
    }

    public void UpdateScore(int score, int lines)
    {
        scoreText.text = "Score: " + score;
        linesText.text = "Lines: " + lines;
    }

    public void EndGame()
    {
        StopAllCoroutines();
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Game1");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
