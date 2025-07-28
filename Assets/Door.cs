using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isOpen = false;

    public void Open()
    {
        isOpen = true;
        gameObject.SetActive(false); // Hides the door
    }

    public void Close()
    {
        isOpen = false;
        gameObject.SetActive(true); // Shows the door
    }
}
