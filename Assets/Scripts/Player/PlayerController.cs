using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 0.1f;
    public GameObject BulletPrefab;
    public float BulletSpeed;

    private ShooterRound round;
    private int finger = -1;
    private float reload;

    void Start() { round = GetComponent<ShooterRound>(); }

    void Update()
    {
        if (round != null && round.Finished) return;
        var axes = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        transform.Translate(axes.normalized * (speed * 90f * Time.deltaTime));
        bool touchFire = false;
        for (int i = 0; i < Input.touchCount; i++)
        {
            var touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && finger == -1 &&
                (round == null || !round.OverBomb(touch.position))) finger = touch.fingerId;
            if (touch.fingerId != finger) continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                finger = -1;
                continue;
            }
            var view = Camera.main;
            transform.position += view.ScreenToWorldPoint(touch.position) -
                view.ScreenToWorldPoint(touch.position - touch.deltaPosition);
            touchFire = true;
        }
        if (round != null) transform.position = round.ClampPlayer(transform.position);
        reload -= Time.deltaTime;
        if ((Input.GetKey(KeyCode.Space) || touchFire) && reload <= 0)
        {
            reload = 0.22f;
            for (int i = 0; i < 3; i++)
            {

                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f * i;
                if (round != null) bulletPos.x += (i - 1) * 0.15f * round.Power;
                FireBullet(bulletPos);
            }
        }
    }

    internal void FireBullet(Vector3 position)
    {
        var bullet = Instantiate(BulletPrefab, position, Quaternion.identity);
        var collider = bullet.GetComponent<Collider2D>();
        collider.isTrigger = true;
        Physics2D.IgnoreCollision(collider, GetComponent<Collider2D>());
        bullet.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);
    }
}