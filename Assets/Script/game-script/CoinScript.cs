using UnityEngine;

public class CoinScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddCoin(); // Increase coin count
            CoinSpawner.Instance.SpawnCoins(1);
            Destroy(gameObject); // Remove the coin
        }
    }
}
