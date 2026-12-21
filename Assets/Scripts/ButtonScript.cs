using UnityEngine;
using UnityEngine.UIElements;

public class ButtonScript : MonoBehaviour
{
    private bool isPressed; 
    public DoorScript[] door; //door objects can be added to each button via inspector. Is an array to allow each button to control multiple doors

    private void OnCollisionEnter(Collision collision) //triggers when anything hits the button initially
    {
        isPressed = true;
    }

    private void OnCollisionStay(Collision collision) //triggers when something remains in contact with the button
    {
        isPressed = true;
    }

    private void OnCollisionExit(Collision collision) //triggers when the object leaves contact
    {
        isPressed = false;
    }

    private void Update() //constantly sets corresponding doors to open or closed dependant on if the button is pressed
    {
        for(int i = 0; i < door.Length; i++)
            door[i].doorIsOpen(isPressed);
    }
}
