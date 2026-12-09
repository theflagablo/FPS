using UnityEngine;

// Tracks an enemy's health and whether it's dead.
public class PlayerHealth : MonoBehaviour
{
    // How much damage the enemy can take before it dies.
    [SerializeField] float hitPoints = 100f;
    [SerializeField] float maxHitPoints = 100f;

    public void Heal(float amount)
    {
        if (hitPoints <= 0f) return; // Don't revive a dead player
        hitPoints = Mathf.Min(hitPoints + amount, maxHitPoints);
    }

    // True once the enemy has died. Other scripts check it through IsDead().

    // The enemy's collider, which gets turned off when the enemy dies.


    // Runs once when the object loads.

    public void TakeDamage(float damage)
    {
        hitPoints -= damage;
        Debug.Log("Player HP: " + hitPoints);

        if (hitPoints <= 0f)
        {
            hitPoints = 0f;
            Debug.Log("Player died");
        }
    }


    // Students add TakeDamage() in Week 15.
    // Students add Die() in Week 16.
}
