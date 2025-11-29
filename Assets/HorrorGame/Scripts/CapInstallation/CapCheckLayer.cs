using UnityEngine;

public class CapCheckLayer : MonoBehaviour
{
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.tag == "PlaceForCap")
        {
            transform.position = collision.transform.position;
            Debug.Log("CapInstalled");
        }
    }
}
