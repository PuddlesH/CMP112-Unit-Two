using UnityEngine;
using UnityEngine.UIElements;

public class ButtonScript : MonoBehaviour
{
    private Vector3 unpressedPosition;
    private Vector3 pressedPosition;
    private bool isPressed;
    public DoorScript[] door;

    private void Start()
    {
        unpressedPosition = transform.position;
        pressedPosition = transform.position - new Vector3(0, 0.15f, 0);
    }
    private void OnCollisionEnter(Collision collision)
    {
        isPressed = true;
    }

    private void OnCollisionStay(Collision collision)
    {
        isPressed = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        isPressed = false;
    }

    private void Update()
    {
        for(int i = 0; i < door.Length; i++)
            door[i].doorIsOpen(isPressed);
    }
}
