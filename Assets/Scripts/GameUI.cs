using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Board board;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text linesText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameObject;

    public void StartGame()
    {
        startPanel.SetActive(false);
        board.StartGame();
    }
    public void Exit()
    {
        Application.Quit();

    }

    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }

    public void UpdateScore(int score, int lines)
    {
        scoreText.text = "Score: "+ score;
        linesText.text = "Lines: "+ lines;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
