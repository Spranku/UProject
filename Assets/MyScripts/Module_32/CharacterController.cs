using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class CharacterController : MonoBehaviour
{
    private NavMeshAgent agent;

    [SerializeField]
    private List<GameObject> targetsArray = new List<GameObject>();

    [Header("Settings")]
    [SerializeField]
    private float searchRadius = 10f;

    [SerializeField]
    private int maxAttempts = 30;

    private Vector3 currentDestination;
    private float stuckTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        Invoke(nameof(PickNewDestination), Random.Range(0f, 1f));
    }

    void Update()
    {
        if (!agent.isOnNavMesh || targetsArray.Count == 0) return;

        /* Check distance to target */
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.5f)
        {
            PickNewDestination();
            return;
        }

        if (agent.velocity.sqrMagnitude < 0.1f)
        {
            stuckTimer += Time.deltaTime;
            if (stuckTimer > 2f)
            {
                PickNewDestination();
            }
        }
        else
        {
            stuckTimer = 0f; 
        }
    }

    private void PickNewDestination()
    {
        stuckTimer = 0f; 

        if (targetsArray.Count == 0) return;

       /* Choice random point */
        GameObject randomZone = targetsArray[Random.Range(0, targetsArray.Count)];

        Vector3 randomPoint = randomZone.transform.position;
        bool foundValidPoint = false;

        /* Find valid point */
        for (int i = 0; i < maxAttempts; i++)
        {
            /* Generate random poit in center XZ*/
            Vector2 randomCircle = Random.insideUnitCircle * searchRadius;
            Vector3 testPoint = randomZone.transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            NavMeshHit hit;
            /* Find point */
            if (NavMesh.SamplePosition(testPoint, out hit, 2f, NavMesh.AllAreas))
            {
                randomPoint = hit.position;
                foundValidPoint = true;
                break;
            }
        }

        if (foundValidPoint)
        {
            currentDestination = randomPoint;
            agent.SetDestination(currentDestination);
        }
        else
        {
            Invoke(nameof(PickNewDestination), 1f);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (targetsArray == null) return;

        Gizmos.color = Color.yellow;
        foreach (var zone in targetsArray)
        {
            if (zone != null)
            {
                Gizmos.DrawWireSphere(zone.transform.position, searchRadius);
            }
        }
    }
}