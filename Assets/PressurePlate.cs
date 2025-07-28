using UnityEngine;

public class PressurePlate : MonoBehaviour
{
    public GameObject door;
    private int objectsOnPlate = 0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<Crate>() != null)
        {
            objectsOnPlate++;
            UpdateDoorState();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<Crate>() != null)
        {
            objectsOnPlate--;
            UpdateDoorState();
        }
    }

    private void UpdateDoorState()
    {
        door.SetActive(objectsOnPlate <= 0); // true = door closed, false = open
    }
}
