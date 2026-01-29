using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool gameEnded = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;
        Time.timeScale = 0f;
        UIManager.Instance.ShowWin(); // <- теперь вывод на экран
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;
        Time.timeScale = 0f;
        UIManager.Instance.ShowLose(); // <- теперь вывод на экран
    }

}
