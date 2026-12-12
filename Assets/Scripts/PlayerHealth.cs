using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] float maxHitPoints = 100f;
    [SerializeField] string mainMenuSceneName = "menu";

    bool isDead;

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f) return;

        hitPoints = Mathf.Min(hitPoints + amount, maxHitPoints);
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f) return;

        hitPoints = Mathf.Max(hitPoints - damage, 0f);
        Debug.Log("Player HP: " + hitPoints);

        if (hitPoints <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Player died");

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
