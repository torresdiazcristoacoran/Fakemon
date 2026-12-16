using UnityEngine;

public class Health : MonoBehaviour
{
    //Rigidbody2D rb
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float currentHealth;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Max(currentHealth - amount, 0);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        gameObject.SetActive(false);
    }
}
