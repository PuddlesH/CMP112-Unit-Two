using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public bool isReverseDoor; //can be toggled in inspector

    public void doorIsOpen(bool _isOpen) //this function is run when anything touches the doors corresponding button
    {
        if(isReverseDoor == false) //if the door is not a reverse door, it opens when the button is pressed and closes when it isnt
        {
            if (_isOpen)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
        else
        {
            if (_isOpen) //if the door is a reverse door, it opens when the button isnt pressed and closes when it is
            {
                gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

    }
}
