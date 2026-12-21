using TMPro;
using UnityEngine;

public class BoxUIScript : MonoBehaviour
{
    public TMP_Text boxCountText; //stores the text box this is changing
    private int boxCount;

    public void updateBoxCount(int _boxCount) //constantly updates to however many boxes the player has
    {
        boxCount = _boxCount;
    }

    // Update is called once per frame
    void Update() //consistantly updates the UI element
    {
        boxCountText.text = "x " + boxCount;
    }
}
