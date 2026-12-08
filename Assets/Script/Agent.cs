using UnityEngine;
using UnityEngine.AI;

public class Agent : MonoBehaviour
{
    [SerializeField] GameObject cible;
    NavMeshAgent agent;
    private void Start()
    {
        agent = this.gameObject.GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        agent.SetDestination(cible.transform.position);
    }
}
