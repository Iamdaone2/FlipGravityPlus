using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool orbCollected = false;

    void Awake()
    {
        // Reset orb status at the start of every scene
        orbCollected = false;
    }
}
