using UnityEngine;

public class Contrôle_cam : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            gameObject.transform.rotation = Quaternion.Euler(0f, -30f, 0f);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            gameObject.transform.rotation = Quaternion.Euler(0f, 30f, 0f);
        }
        if (Input.GetKeyUp(KeyCode.LeftArrow))
        {
            gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        if (Input.GetKeyUp(KeyCode.RightArrow))
        {
            gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }
}
