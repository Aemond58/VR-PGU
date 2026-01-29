using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject winText;   // объект с Text "YOU WIN"
    public GameObject loseText;  // объект с Text "YOU LOSE"

    void Awake()
    {
        Instance = this;
    }

    public void ShowWin()
    {
        winText.SetActive(true);
    }

    public void ShowLose()
    {
        loseText.SetActive(true);
    }
}
