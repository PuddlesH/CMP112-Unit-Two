using UnityEngine;

public class DoorScript : MonoBehaviour
{
    public bool isReverseDoor;
    public void doorIsOpen(bool _isOpen)
    {
        if(isReverseDoor == false)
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
            if (_isOpen)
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
