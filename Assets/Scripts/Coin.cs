using UnityEngine;

public class Coin : MonoBehaviour
{
    public int value = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (GameSession.Instance != null)
        {
            GameSession.Instance.AddCoins(value);
        }

        Destroy(gameObject);
    }
}
