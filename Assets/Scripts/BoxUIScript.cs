using TMPro;
using UnityEngine;

public class BoxUIScript : MonoBehaviour
{
    public TMP_Text boxCountText;
    private int boxCount;

    public void updateBoxCount(int _boxCount)
    {
        boxCount = _boxCount;
    }

    // Update is called once per frame
    void Update()
    {
        boxCountText.text = "x " + boxCount;
    }
}
