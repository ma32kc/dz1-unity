using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float hitCooldown = 0.5f;

    private float _lastHitTime;

    public void TakeDamage(int amount)
    {
        if (Time.time - _lastHitTime < hitCooldown)
        {
            return;
        }

        _lastHitTime = Time.time;

        if (GameSession.Instance != null)
        {
            GameSession.Instance.Damage(amount);
        }
    }
}
