using UnityEngine;

public class Tableau : MonoBehaviour
{
    int[] id = new int[4];
    string[] pseudo = new string[4];
    string[] role = new string[4];
    int[] bug_crushed = new int[4];

    private void Start()
    {
        for (int i=0; i<id.Length; i++)
        {
            id[i] = i; 
        }

        pseudo[0] = "LOst";
        pseudo[1] = "SOl";
        pseudo[2] = "POl";
        pseudo[1] = "LOl";

        bug_crushed[0] = 1025;
        bug_crushed[1] = 1000;
        bug_crushed[2] = 1100;
        bug_crushed[3] = 2725;


        foreach(int i in id)
        {
            Debug.Log(pseudo[i] + " a écrasé " + bug_crushed[i] + " insecte !!!");
        }
    }
}
