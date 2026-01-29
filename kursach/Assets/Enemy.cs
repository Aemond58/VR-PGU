using UnityEngine;
using System;

public class Enemy : MonoBehaviour
{
    public int health = 3;
    public float speed = 3f;
    public Transform player;

    public Action OnDeath;
    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        transform.LookAt(player);
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
        if (health <= 0)
            Die();
    }

    void Die()
    {
        OnDeath?.Invoke();
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.Lose();
        }
    }

}
