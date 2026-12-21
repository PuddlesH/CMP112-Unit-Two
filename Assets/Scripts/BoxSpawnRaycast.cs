using UnityEngine;

public class BoxSpawnRaycast : MonoBehaviour
{
    public RaycastHit Raycast(Transform _direction)
    {
        RaycastHit raycastInfo; //stores information on what the ray hits
        if(Physics.Raycast(_direction.transform.position, _direction.transform.forward, out raycastInfo, 20f)) //checks if the raycast is within range
        {
            return raycastInfo;
        }
        return raycastInfo;
    }
}
