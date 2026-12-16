using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2 : MonoBehaviour
{
    public int Score;
    public int Lines;
    [SerializeField] private GameUI2 gameUI;
    public float FallInterval = 0.8f;

    // Конец игры
    public void EndGame()
    {
        gameUI.EndGame();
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

    public void AddLines(int count)
    {
        Lines += count;

        switch (count)
        {
            case 1: Score += 100; break;
            case 2: Score += 300; break;
            case 3: Score += 500; break;
            case 4: Score += 800; break;
        }

        gameUI.UpdateScore(Score, Lines);
        FallInterval = Mathf.Max(0.1f, 0.8f - Lines * 0.02f);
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
