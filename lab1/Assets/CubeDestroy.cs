using UnityEngine;

public class CubeDestroy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter(Collision collision)
    {
        // Проверяем, что мы именно в объект со стеной
        if (collision.gameObject.CompareTag("Cube"))
        {

            // Уничтожаем стену
            Destroy(collision.gameObject);
            Debug.Log("Куб дизинтегрировался");
        }
    }
}
