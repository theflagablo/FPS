using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    PlayerHealth target;
    [SerializeField] float damage = 40f;

    void Start()
    {
        target = FindAnyObjectByType<PlayerHealth>();
    }
    public void AttackHitEvent()
    {
        // First line inside AttackHitEvent()
        Debug.Log("AttackHitEvent fired on " + gameObject.name);

        if (target == null)
        {
            return;
        }
        target.TakeDamage(damage);
        //print("Ouch!");
        target.GetComponent<DisplayDamage>().ShowDamageImpact();
    }
}
