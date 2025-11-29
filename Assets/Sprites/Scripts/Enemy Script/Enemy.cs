using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private Transform player;

    private NavMeshAgent agent;

    private Player playerScript;


    void Start()
    {
        playerScript = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        agent = GetComponent<NavMeshAgent>();
    }


    void Update()
    {
        if (player != null && playerScript.isGameStart)
        {
            agent.SetDestination(player.position);
        }
    }
}
