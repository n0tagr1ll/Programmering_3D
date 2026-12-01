using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour
{
  public float stoppingDistance = 1.5f;

  private Transform player;
  private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        else
        {
            Debug.LogError("Player object not found. Make sure the player has the 'Player' tag.");
        }
    }

    private void Update()
    {
        if (player == null || agent == null)
            return;

        if (!agent.isOnNavMesh)
            return;

        agent.stoppingDistance = stoppingDistance;

        agent.SetDestination(player.position);


    }
}