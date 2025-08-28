using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [SerializeField] float Health = 100f;
    [SerializeField] public float CurrentHealth;
    void Start()
    {
        CurrentHealth = Health;
    }

    public void TakeDamage(float damage)
    {
        Debug.Log("Enemy " + gameObject.name + " took damage: " + damage + ", CurrentHealth: " + CurrentHealth);
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}