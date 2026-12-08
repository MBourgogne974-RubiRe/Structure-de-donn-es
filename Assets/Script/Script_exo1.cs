using UnityEngine;

public class Script_exo1 : MonoBehaviour
{
    public GameObject[] tour = new GameObject[1337];

    public GameObject plat;

    private void Start()
    {
        for (int i = 0; i < tour.Length; i++)
        {
            tour[i] = Instantiate(plat, new Vector3(0,1*i,0), Quaternion.identity, gameObject.transform);
        }
        for (int i = 0; i < tour.Length; i++)
        {
            if (i % 2 == 0)
            {
                Destroy(tour[i]);
            }
        }
    }
}
