using UnityEngine;

public class NewEmptyCSharpScript : MonoBehaviour
{
    public float myTimer = 5.0f;

    void Update()
    {
        if (myTimer > 0)
        {
            myTimer -= Time.deltaTime;  // уменьшаем таймер
            if (myTimer < 0) myTimer = 0; // фиксируем нижнюю границу
        }
        else
        {
            // Таймер уже равен 0, ничего больше не вычитаем
            Debug.Log("GAME OVER");
        }
    }
}
