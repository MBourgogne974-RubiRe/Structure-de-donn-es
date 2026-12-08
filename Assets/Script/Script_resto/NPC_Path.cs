using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPC_Path : MonoBehaviour
{
    NavMeshAgent agent;

    public bool peckish = false;

    int file;

    private void Update()
    {
    }

    public void comeHere(GameObject cible)
    {
        if (agent == null) agent = this.gameObject.GetComponent<NavMeshAgent>();
        agent.SetDestination(cible.transform.position);
    }

    public string miam(string[] bouf, string[] gout)
    {
        string commande = gout[Random.Range(0, 2)] + " " + bouf[Random.Range(0, 2)];
        return commande;
    }
}
