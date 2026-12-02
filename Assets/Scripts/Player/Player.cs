using UnityEngine;

public class Player : MonoBehaviour
{
    public float Health { get; private set; } = 100f;

    internal void ApplyHit()
    {
        Health = Mathf.Max(0f, Health - 10f);
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.TryGetComponent<Enemy>(out _)) return;

        if (TryGetComponent<ShooterRound>(out var round))
        {
            round.HitPlayer();
        }
        else
        {
            ApplyHit();
            if (Health <= 0f) Destroy(gameObject);
        }
        Destroy(collision.gameObject);
    }
}
