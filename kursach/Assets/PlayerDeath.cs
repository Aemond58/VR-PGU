using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private bool isDead = false;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (isDead) return;

        if (hit.gameObject.CompareTag("Enemy"))
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        GameManager.Instance.Lose();
    }
}
