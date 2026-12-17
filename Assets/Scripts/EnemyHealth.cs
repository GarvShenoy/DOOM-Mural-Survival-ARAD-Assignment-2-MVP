//https://chatgpt.com/share/6b240902-40b4-83ec-86b8-c67deb2046fa
// https://chatgpt.com/share/6b2408d5-9100-83ec-a72f-b4046e575880
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maximumHealth = 3;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maximumHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("Enemy health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
