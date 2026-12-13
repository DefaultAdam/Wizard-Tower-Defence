using UnityEngine;
using UnityEngine.Events;

// health script for enemies
public class Health : MonoBehaviour
{
    public float maxHealth = 100f; // total health
    public float currentHealth; // current health
    public bool isDead = false; // check if dead
    public float deathDelay = 0.4f; // time the death visuals get before the object is removed
    public float lastDamage; // damage from the most recent hit

    public UnityEvent onDeath; // event when this object dies
    public UnityEvent onDamaged; // event when this object takes damage

    // set health at start
    void Start()
    {
        currentHealth = maxHealth;
    }

    // take damage from an attack
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
        {
            return;
        }

        // report the damage actually dealt so a killing blow shows the health left
        lastDamage = Mathf.Min(damage, currentHealth);
        currentHealth -= damage;

        if (onDamaged != null)
        {
            onDamaged.Invoke();
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // stop the enemy taking hits and let the death visuals play before the object goes
    void Die()
    {
        isDead = true;

        Collider[] colliders = GetComponentsInChildren<Collider>();

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = false;
        }

        if (onDeath != null)
        {
            onDeath.Invoke();
        }

        Destroy(gameObject, deathDelay);
    }
}
