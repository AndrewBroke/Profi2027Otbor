// Подключаем типы Unity.
using UnityEngine;
// Подключаем управление сценами.
using UnityEngine.SceneManagement;

// Класс хранит состояние игры.
public class GameManager : MonoBehaviour
{
    // Очки за соответствующее число линий.
    private int[] lineScores = { 0, 100, 300, 500, 800 };

    // Текущий счёт.
    public int Score;
    // Общее число линий.
    public int Lines;
    // Признак окончания игры.
    public bool IsGameOver;
    // Интервал падения уменьшается с числом линий до минимума 0,1 секунды.
    public float FallInterval => Mathf.Max(0.1f, 0.8f - Lines * 0.02f);
    // Время до следующего шага падения.
    public float TimeToNextStep = 0.8f;

    // Учитываем удалённые линии.
    public void AddClearedLines(int count)
    {
        // Начисляем очки по таблице.
        Score += lineScores[count];
        // Увеличиваем общее число линий.
        Lines += count;
    }

    // Обновляем время до следующего шага.
    public void SetTimeToNextStep(float seconds)
    {
        // Сохраняем переданное время.
        TimeToNextStep = seconds;
    }

    // Завершаем игру.
    public void EndGame()
    {
        // Устанавливаем признак окончания.
        IsGameOver = true;
        // Обнуляем таймер.
        TimeToNextStep = 0f;
    }

    // Перезапускаем игру.
    public void Restart()
    {
        // Загружаем сцену Game.
        SceneManager.LoadScene("Game");
    }

    // Выходим из игры.
    public void Exit()
    {
// Следующий код выполняется только в редакторе.
#if UNITY_EDITOR
        // Останавливаем режим Play.
        UnityEditor.EditorApplication.isPlaying = false;
// В сборке выполняется другая ветка.
#else
        // Закрываем приложение.
        Application.Quit();
// Завершаем условную компиляцию.
#endif
    }
}
