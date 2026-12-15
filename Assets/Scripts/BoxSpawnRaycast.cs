using UnityEngine;

public class BoxSpawnRaycast : MonoBehaviour
{
    public RaycastHit Raycast(Transform _direction)
    {
        RaycastHit raycastInfo; //stores information on what the ray hits
        if(Physics.Raycast(_direction.transform.position, _direction.transform.forward, out raycastInfo, 20f))
        {
            Debug.Log("Ray fired from: " + _direction.transform.position + " at angle: " + _direction.transform.forward);
            return raycastInfo;
        }
        return raycastInfo;
    }
}
