using UnityEngine;
using UnityEngine.AI; // Required for NavMesh

public class EnemyChaser : MonoBehaviour
{
    public Transform player;          // Drag your player here in the Inspector
    public float chaseDistance = 10f; // How close you must be for it to see you
    
    private NavMeshAgent agent;
    private Animator anim;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Calculate distance between enemy and player
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= chaseDistance)
        {
            // Only try to chase if Unity confirms the agent is on the NavMesh
            if (agent.isOnNavMesh) 
            {
                agent.SetDestination(player.position);
                anim.SetBool("isWalking", true); 
            }
        }
        else
        {
            if (agent.isOnNavMesh) 
            {
                agent.ResetPath();
            }
            anim.SetBool("isWalking", false);
        }
    }
}