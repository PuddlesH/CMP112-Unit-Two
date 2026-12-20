using UnityEngine;

public class BoxDestroyScript : MonoBehaviour
{
    public GameObject box;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("BoxDestroyer"))
        {
            Destroy(box);
        }
    }
}
