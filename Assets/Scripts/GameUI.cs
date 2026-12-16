// Подключаем TextMeshPro.
using TMPro;
// Подключаем типы Unity.
using UnityEngine;

// Класс управляет интерфейсом.
public class GameUI : MonoBehaviour
{
    // Ссылка на менеджер игры.
    [SerializeField] private GameManager gameManager;
    // Ссылка на игровое поле.
    [SerializeField] private Board board;
    // Текст счёта.
    [SerializeField] private TMP_Text scoreText;
    // Текст числа линий.
    [SerializeField] private TMP_Text linesText;
    // Текст таймера.
    [SerializeField] private TMP_Text timerText;
    // Стартовая панель.
    [SerializeField] private GameObject startPanel;
    // Панель окончания игры.
    [SerializeField] private GameObject gameOverPanel;

    // Обновляем интерфейс каждый кадр.
    private void Update()
    {
        // Выводим текущий счёт.
        scoreText.text = "Score: " + gameManager.Score;
        // Выводим число линий.
        linesText.text = "Lines: " + gameManager.Lines;
        // Выводим время с двумя знаками после запятой.
        timerText.text = "Next: " + gameManager.TimeToNextStep.ToString("F2");
        // Показываем панель, если игра закончилась.
        gameOverPanel.SetActive(gameManager.IsGameOver);
    }

    // Обрабатываем кнопку Start.
    public void StartGame()
    {
        // Скрываем стартовую панель.
        startPanel.SetActive(false);
        // Запускаем игровое поле.
        board.StartGame();
    }

    // Обрабатываем кнопку Restart.
    public void Restart()
    {
        // Просим менеджер перезапустить игру.
        gameManager.Restart();
    }

    // Обрабатываем кнопку Exit.
    public void Exit()
    {
        // Просим менеджер завершить игру.
        gameManager.Exit();
    }
}
