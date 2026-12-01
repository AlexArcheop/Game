using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public Transform[] patrolPoints;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float sightRange = 15f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.5f;
    public int damage = 25;

    NavMeshAgent agent;
    Animator anim;
    int patrolIndex;
    float nextAttack;
    bool chasing;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (player == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc) player = pc.transform;
        }

        GoToNextPoint();
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        bool canSee = dist < sightRange && HasLineOfSight();

        if (canSee) chasing = true;
        else if (dist > sightRange * 1.5f) chasing = false;

        if (chasing)
        {
            agent.speed = chaseSpeed;

            if (dist <= attackRange)
            {
                agent.isStopped = true;
                FacePlayer();

                if (Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackCooldown;
                    if (anim) anim.SetTrigger("Attack");

                    var health = player.GetComponent<PlayerHealth>();
                    if (health) health.TakeDamage(damage);
                }
            }
            else
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            agent.isStopped = false;
            agent.speed = patrolSpeed;

            if (patrolPoints.Length > 0 && !agent.pathPending && agent.remainingDistance < 0.8f)
                GoToNextPoint();
        }

        if (anim)
        {
            anim.SetFloat("Speed", agent.velocity.magnitude);
            anim.speed = chasing ? 1f : 0.6f;   // Camina más lento al patrullar
        }
    }

    void FacePlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(dir), 8f * Time.deltaTime);
    }

    void GoToNextPoint()
    {
        if (patrolPoints.Length == 0) return;
        agent.SetDestination(patrolPoints[patrolIndex].position);
        patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
    }

    bool HasLineOfSight()
    {
        Vector3 from = transform.position + Vector3.up * 1.5f;
        Vector3 to = player.position + Vector3.up * 1.2f;

        if (Physics.Linecast(from, to, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            return hit.transform.root == player.root;

        return true;
    }
}