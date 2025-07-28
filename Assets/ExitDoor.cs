using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    public string nextSceneName;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.orbCollected)
            {
                Debug.Log("✅ Orb collected! Loading next level...");
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.Log("❌ You must collect the orb first!");
                // You can add sound or screen flash here too
            }
        }
    }
}
