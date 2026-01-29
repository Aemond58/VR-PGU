using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public bool isAlive = true;

    public void Die()
    {
        if (!isAlive) return;

        isAlive = false;
        Debug.Log("PLAYER DIED");
        Time.timeScale = 0f;
    }
}
