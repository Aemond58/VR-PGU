using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public float timeLeft = 60f;
    public TextMeshProUGUI timerText; // для TMP

    void Update()
    {
        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = "TIME: " + Mathf.Ceil(timeLeft);
        }
        else
        {
            timerText.text = "TIME: 0";
            GameManager.Instance.Win();
        }
    }
}
