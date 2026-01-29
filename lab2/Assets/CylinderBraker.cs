using UnityEngine;

public class CylinderBreaker : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, что мы именно в объект со стеной
        if (collision.gameObject.CompareTag("Stena"))
        {

            // Уничтожаем стену
            Destroy(collision.gameObject);
            Debug.Log("Стена разлетелась.");
        }
    }
}

