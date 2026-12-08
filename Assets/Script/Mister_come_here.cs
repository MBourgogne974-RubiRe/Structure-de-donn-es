using UnityEngine;
using UnityEngine.AI;

public class Mister_come_here : MonoBehaviour
{
    NavMeshAgent agent;

    private void Start()
    {
        agent = this.gameObject.GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
    }

    public void comeHere(GameObject cible)
    {
        agent.SetDestination(cible.transform.position);
    }
}
