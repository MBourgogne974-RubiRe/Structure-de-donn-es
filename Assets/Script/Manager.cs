using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour
{
    [SerializeField] 
    GameObject prefab;

    GameObject cible = null;

    [SerializeField]
    GameObject[] cibles;

    Queue<GameObject> targets;
    Queue<GameObject> npcs;

    private void Start()
    {
        foreach (GameObject target in cibles)
        {
            targets.Enqueue(target);
        }

        npcs = new Queue<GameObject>();

        for (int i = 0; i < 10; i++)
        {
            GameObject go = Instantiate(prefab);
            go.name = "Client" + i;
            npcs.Enqueue(go);
        }

        cible = targets.Dequeue();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject prochainClient = npcs.Dequeue();
            if (prochainClient == null) return;

            prochainClient.GetComponent<Mister_come_here>().comeHere(cible);
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            targets.Enqueue(cible);
            cible = targets.Dequeue();
        }
    }
}