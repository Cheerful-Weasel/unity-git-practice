using UnityEngine;

public class StageEnemy : MonoBehaviour
{
    private ShooterRound round;
    private int kind, health, volley;
    private float age, startX, nextShot = 1f;

    public int Health => health;
    internal bool IsBoss => kind == 3;

    internal void Initialize(ShooterRound owner, int type, int stage)
    {
        round = owner;
        kind = type;
        health = IsBoss ? 32 + stage * 12 : 1 + type + stage;
        startX = transform.position.x;
    }

    void Update()
    {
        if (round == null || round.Finished) return;
        age += Time.deltaTime;
        Vector3 p = transform.position;
        if (IsBoss)
        {
            p.y = Mathf.MoveTowards(p.y, round.Top - 1.3f, 2 * Time.deltaTime);
            p.x = Mathf.Sin(age) * round.Width * 0.6f;
        }
        else
        {
            p.y -= (1.2f + kind * 0.2f) * Time.deltaTime;
            p.x = Mathf.Clamp(startX + Mathf.Sin(age * 2) * kind * 0.35f, -round.Width, round.Width);
        }
        transform.position = p;
        if (p.y < -round.Top - 1) { round.Remove(this, false); return; }
        if (Vector2.Distance(p, round.transform.position) < (IsBoss ? 0.85f : 0.45f))
            round.HitPlayer();
        if (age < nextShot) return;
        nextShot = age + (IsBoss ? 1.2f : 2.2f);
        Vector2 aim = (round.transform.position - p).normalized;
        int count = IsBoss ? (volley % 2 == 0 ? 7 : 16) : 1 + kind;
        float spread = count == 16 ? 360f / count : 12f;
        for (int i = 0; i < count; i++)
            round.FireEnemy(p, Quaternion.Euler(0, 0, (i - (count - 1) * 0.5f) * spread) * aim);
        volley++;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (round == null || round.Finished || !other.TryGetComponent<Bullet>(out var bullet)) return;
        if (!bullet.gameObject.activeSelf || !gameObject.activeSelf) return;
        bullet.gameObject.SetActive(false);
        Destroy(bullet.gameObject);
        TakeDamage(1 + round.Power);
    }

    internal void TakeDamage(int damage)
    {
        if (!gameObject.activeSelf) return;
        health -= damage;
        if (health <= 0) round.Remove(this, true);
    }
}
