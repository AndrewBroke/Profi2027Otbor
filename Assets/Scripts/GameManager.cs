using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public int Score;
    public int Lines;
    [SerializeField] private GameUI gameUI;
    public float FallInterval = 0.8f;

    public void EndGame()
    {
        gameOverPanel.SetActive(true);
    }

//    public void AddLines(int count)
//    {
//        Lines += count;
//        switch (count)
//        {
//            case 1: Score += 100; break;
//            case 2: Score += 300; break;
//            case 3: Score += 500; break;
//            case 4: Score += 800; break;
//        }
//
//        gameUI.UpdateScore(Score, Lines);
//        FallInterval = MathF.Max(0.1f, 0,8f - Lines * 0.02f);
//    }

    private static readonly int[] PointsByLines = { 0, 100, 300, 500, 800 };

    public void AddLines(int count)
    {
        Lines += count;
        Score += PointsByLines[count];
        FallInterval = Mathf.Max(0.1f, 0.8f - Lines * 0.02f);
        gameUI.UpdateScore(Score, Lines);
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
