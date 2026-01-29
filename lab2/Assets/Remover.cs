using UnityEngine;

public class Remover : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PrefabObject"))
        {
            Destroy(collision.gameObject);
        }
    }
}
