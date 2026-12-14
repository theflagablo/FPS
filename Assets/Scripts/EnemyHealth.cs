using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] bool isWinningEnemy = false;
    [SerializeField] float menuDelay = 2f;

    public bool isDead = false;

    Collider enemyColl;
    Animator animator;

    void Awake()
    {
        enemyColl = GetComponent<Collider>();
        animator = GetComponentInChildren<Animator>(true);
    }

    public bool IsDead()
    {
        return isDead;
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        BroadcastMessage("OnDamageTaken");

        hitPoints -= damage;

        if (hitPoints <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (enemyColl != null)
            enemyColl.enabled = false;

        if (animator != null)
        {
            string deathTrigger = Random.value < 0.5f
                ? "enemyDeathforward"
                : "enemyDeathback";

            animator.SetTrigger(deathTrigger);
        }
        else
        {
            Debug.LogError("No Animator found on this enemy or its children.", this);
        }

        if (isWinningEnemy)
        {
            Invoke(nameof(ReturnToMainMenu), menuDelay);
        }
    }

    private void ReturnToMainMenu()
    {
        SceneManager.LoadScene("menu");
    }
}
