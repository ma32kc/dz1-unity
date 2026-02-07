using UnityEngine;

public class Coin3D : MonoBehaviour
{
    public int value = 1;
    private bool _collected;

    public void Collect()
    {
        if (_collected)
        {
            return;
        }

        _collected = true;
        if (GameSession.Instance != null)
        {
            GameSession.Instance.AddCoins(value);
        }

        Destroy(gameObject);
    }
}
