using UnityEngine;
using System;

public class Target : MonoBehaviour
{
    public int health = 150;

    public Action OnDeath;

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Health remaining: " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        OnDeath?.Invoke(); // notify spawner
        Destroy(gameObject);
    }
}