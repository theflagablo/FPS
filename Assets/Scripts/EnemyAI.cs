using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] Transform target;

    [SerializeField] float chaseRange = 5.0f;

    [SerializeField] float turnSpeed = 5.0f;

    [SerializeField] float attackDamage = 10f;
    [SerializeField] float attackCooldown = 1f;

    float nextAttackTime;


    float distanceToTarget = Mathf.Infinity;

    private bool isProvoked = false;

    NavMeshAgent nma;

    EnemyHealth health;

    Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        nma = GetComponent<NavMeshAgent>();
        health = GetComponent<EnemyHealth>();
        animator = GetComponentInChildren<Animator>();

        if (target == null)
        {
            PlayerHealth player = FindAnyObjectByType<PlayerHealth>();
            if (player != null)
                target = player.transform;
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (health == null || nma == null || target == null || animator == null)
            return;

        if (health.isDead)
        {
            enabled = false;

            nma.enabled = false;

            return;
        }

        distanceToTarget = Vector3.Distance(target.position, transform.position);

        if(isProvoked)
        {
            EngageTarget(); 
        }
        else if(distanceToTarget <= chaseRange)
        {
            isProvoked = true;        
        }     
    }

    private void EngageTarget()
    {
        FaceTarget();
        if(distanceToTarget >= nma.stoppingDistance)
        {
            ChaseTarget(); 
        }

        if(distanceToTarget <= nma.stoppingDistance)
        {
            AttackTarget(); 
        }
    }

    private void ChaseTarget()
    {
        animator.SetBool("attack", false);

        animator.SetTrigger("run");

        nma.SetDestination(target.position);
    }

    private void AttackTarget()
    {
        animator.SetBool("attack", true);

        if (Time.time < nextAttackTime)
            return;

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            Debug.LogError("Couldn't find PlayerHealth on the target.", this);
            return;
        }

        playerHealth.TakeDamage(attackDamage);
        nextAttackTime = Time.time + attackCooldown;
    }


    private void FaceTarget()
    {
        Vector3 direction = (target.position - transform.position).normalized;

        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));

        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * turnSpeed);
    }

    private void OnDamageTaken()
    {
        isProvoked = true;
    }

    void OnDrawGizmosSelected()
    {
        //display the chase radius when selected
        Gizmos.color = Color.red; //just choose a color, could be anything
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }


}
