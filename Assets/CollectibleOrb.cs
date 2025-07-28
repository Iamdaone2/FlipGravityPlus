using UnityEngine;

public class CollectibleOrb : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.orbCollected = true;
            Debug.Log("✅ Orb collected!");
            Destroy(gameObject);
        }
    }
}
