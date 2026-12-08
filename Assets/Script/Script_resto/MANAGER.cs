using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MANAGER : MonoBehaviour
{
    [SerializeField] GameObject client;
    bool new_client = true;
    bool next_client = false;

    string commande;

    string[] nouri = new string[3];
    string[] parfum = new string[3];

    public GameObject entree;
    public GameObject accueil;

    Queue<GameObject> file = new Queue<GameObject>();

    private void Start()
    {
        nouri[0] = "Cube";
        nouri[1] = "Sphere";
        nouri[2] = "Cylindre";

        parfum[0] = "rouge";
        parfum[1] = "bleu";
        parfum[2] = "vert";
    }

    private void Update()
    {
        if (new_client)
        {
            Debug.Log(entree);
            StartCoroutine(Nouveaux_clients());
            next_client = true;
        }
        if (next_client)
        {
            next_client = false;
            GameObject custom = file.Dequeue();
            custom.GetComponent<NPC_Path>().comeHere(accueil);
            custom.GetComponent<NPC_Path>().peckish = true;
            string ask_for = custom.GetComponent<NPC_Path>().miam(nouri, parfum);
            while (custom.GetComponent<NPC_Path>().peckish)
            {

            }

        }
    }

    IEnumerator Nouveaux_clients()
    {
        new_client = false;
        yield return new WaitForSeconds(Random.Range(5, 30));
        GameObject customer = Instantiate(client, gameObject.transform.position, Quaternion.identity);
        customer.GetComponent<NPC_Path>().comeHere(entree);
        new_client = true;
        file.Enqueue(customer);
    }
}
