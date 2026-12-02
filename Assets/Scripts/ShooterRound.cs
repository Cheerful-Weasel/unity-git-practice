using System.Collections.Generic;
using UnityEngine;


public class ShooterRound : MonoBehaviour
{
    [SerializeField] private Sprite[] enemies;
    [SerializeField] private SpriteRenderer enemyBulletPrefab;
    [SerializeField] private Sprite[] items;
    [SerializeField] private Sprite follower;
    [SerializeField] private Sprite[] explosion;


    private readonly List<StageEnemy> activeEnemies = new();
    private readonly List<Drifter> moving = new();
    private readonly Stack<SpriteRenderer> itemPool = new();
    private readonly Stack<SpriteRenderer> bulletPool = new();
    private readonly List<SpriteRenderer> helpers = new();

    private Camera view;
    private SpriteRenderer ship;
    private int stage = 1, waves, kills, score, bombs = 2;
    private float spawnAt, safeUntil, helperShotAt;
    private bool bossSpawned, victory;
    private StageEnemy boss;
    private float bannerUntil;
    private const int LastStage = 3;
    internal int Stage => stage;
    private Player player;
    internal int Score => score;
    internal bool Victory => victory;
    internal bool Finished => victory || player.Health <= 0;
    internal int Power { get; private set; }
    internal float Top => view.orthographicSize;
    internal float Width => Mathf.Max(0.1f, Top * view.aspect - 0.4f);

    private struct Drifter
    {
        public SpriteRenderer visual;
        public Vector2 velocity;
        public int item; // -1 is an enemy shot.
    }

    void Awake()
    {
        player = GetComponent<Player>();
        view = Camera.main;
        ship = GetComponent<SpriteRenderer>();
        spawnAt = Time.time + 1f;
        bannerUntil = spawnAt + 0.75f;

    }

    internal Vector3 ClampPlayer(Vector3 position) => new Vector3(
        Mathf.Clamp(position.x, -Width, Width), Mathf.Clamp(position.y, -Top + 0.5f, Top - 0.5f), 0);

    void Update()
    {
        if (Finished) return;

        ship.enabled = Time.time >= safeUntil || Mathf.Repeat(Time.time * 10, 1) < 0.55f;
        if (Input.GetKeyDown(KeyCode.X)) Bomb();
        for (int i = 0; i < Input.touchCount; i++)
        {
            var touch = Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began && OverBomb(touch.position)) Bomb();
        }
        if (!bossSpawned && Time.time >= spawnAt)
        {
            int limit = 6 + stage * 2;
            if (waves < limit)
            {
                int kind = (waves + stage - 1) % 3;
                float lane = Mathf.Sin((waves + stage) * 2.4f) * Width;
                Spawn(kind, lane);
                if (stage > 1 && waves % 3 == 0) Spawn((kind + 1) % 3, -lane);
                waves++;
                spawnAt = Time.time + 1.1f;
            }
            else if (activeEnemies.Count == 0)
            {
                Spawn(3, 0);
                bossSpawned = true;
            }
        }
        MoveDrifters();
        UpdateHelpers();
    }

    void Spawn(int kind, float x)
    {
        var go = new GameObject(kind == 3 ? "Boss" : "Enemy");
        go.transform.position = new Vector3(x, Top + 0.45f, 0);
        go.AddComponent<SpriteRenderer>().sprite = enemies[kind];
        var collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = kind == 3 ? 0.85f : 0.32f;
        var enemy = go.AddComponent<StageEnemy>();
        enemy.Initialize(this, kind, stage);
        activeEnemies.Add(enemy);
        if (enemy.IsBoss) boss = enemy;
    }

    internal void Remove(StageEnemy enemy, bool defeated)
    {
        if (!activeEnemies.Remove(enemy)) return;
        var position = enemy.transform.position;
        enemy.gameObject.SetActive(false);
        Destroy(enemy.gameObject);
        if (!defeated) return;
        StartCoroutine(ShowExplosion(position));
        score += enemy.IsBoss ? 2000 : 100;
        if (enemy.IsBoss)
        {
            ClearDrifters();
            if (stage == LastStage) victory = true;
            else { stage++;
                waves = 0;
                bossSpawned = false;
                spawnAt = Time.time + 2;
                bannerUntil = spawnAt; }
        }
        else if (++kills % 2 == 0)
        {
            int item = ((kills / 2) - 1) % items.Length;
            AddDrifter(items[item], position, Vector2.down * 1.6f, item);
        }
    }

    private System.Collections.IEnumerator ShowExplosion(Vector3 position)
    {
        var visual = new GameObject("Explosion").AddComponent<SpriteRenderer>();
        visual.transform.position = position;
        visual.sortingOrder = 3;
        foreach (var frame in explosion)
        {
            visual.sprite = frame;
            yield return new WaitForSeconds(0.055f);
        }
        Destroy(visual.gameObject);
    }

    internal void FireEnemy(Vector3 position, Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.000001f) return;
        var visual = bulletPool.Count > 0 ? bulletPool.Pop() : Instantiate(enemyBulletPrefab);
        direction.Normalize();
        float angle = Vector2.SignedAngle(Vector2.up, direction);
        visual.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward) * enemyBulletPrefab.transform.localRotation;
        ActivateDrifter(visual, position, direction * (2.3f + stage * 0.35f), -1);
    }

    void AddDrifter(Sprite sprite, Vector3 position, Vector2 velocity, int item)
    {
        var visual = itemPool.Count > 0 ? itemPool.Pop() : new GameObject("Item").AddComponent<SpriteRenderer>();
        visual.sprite = sprite;
        visual.sortingOrder = 2;
        ActivateDrifter(visual, position, velocity, item);
    }

    void ActivateDrifter(SpriteRenderer visual, Vector3 position, Vector2 velocity, int item)
    {
        visual.transform.position = position;
        visual.gameObject.SetActive(true);
        moving.Add(new Drifter { visual = visual, velocity = velocity, item = item });
    }

    void MoveDrifters()
    {
        for (int i = moving.Count - 1; i >= 0; i--)
        {
            var obj = moving[i];
            var t = obj.visual.transform;
            t.position += (Vector3)(obj.velocity * Time.deltaTime);
            if (Vector2.Distance(t.position, transform.position) <= (obj.item < 0 ? 0.24f : 0.55f))
            {
                switch (obj.item)
                {
                    case -1: HitPlayer(); break;
                    case 0: Power = Mathf.Min(2, Power + 1); break;
                    case 1: bombs++; break;
                    case 2: score += 500; break;
                    case 3:
                        if (helpers.Count < 2)
                        {
                            var helper = new GameObject("Follower").AddComponent<SpriteRenderer>();
                            helper.sprite = follower;
                            helper.transform.position = transform.position;
                            helpers.Add(helper);
                        }
                        break;
                }
                Recycle(i);
                if (Finished) return;
            }
            else if (Mathf.Abs(t.position.y) > Top + 1 || Mathf.Abs(t.position.x) > Width + 1) Recycle(i);
        }
    }

    void UpdateHelpers()
    {
        bool fire = Time.time >= helperShotAt && (Input.GetKey(KeyCode.Space) || Input.touchCount > 0);
        for (int i = 0; i < helpers.Count; i++)
        {
            var helper = helpers[i].transform;
            var target = transform.position + new Vector3(i == 0 ? -0.5f : 0.5f, -0.35f, 0);
            helper.position = Vector3.Lerp(helper.position, target, 8 * Time.deltaTime);
            if (fire) GetComponent<PlayerController>().FireBullet(helper.position);
        }
        if (fire) helperShotAt = Time.time + 0.45f;
    }

    void Recycle(int index)
    {
        var visual = moving[index].visual;
        visual.gameObject.SetActive(false);
        var pool = moving[index].item < 0 ? bulletPool : itemPool;
        pool.Push(visual);
        moving.RemoveAt(index);
    }

    void ClearDrifters()
    {
        while (moving.Count > 0) Recycle(moving.Count - 1);
    }

    internal void HitPlayer()
    {
        if (Finished || Time.time < safeUntil) return;
        player.ApplyHit();
        safeUntil = Time.time + 2f;
        Power = Mathf.Max(0, Power - 1);

        ship.enabled = player.Health > 0;
    }

    void Bomb()
    {
        if (Finished || bombs <= 0) return;
        bombs--;
        for (int i = moving.Count - 1; i >= 0; i--)
            if (moving[i].item < 0) Recycle(i);
        for (int i = activeEnemies.Count - 1; i >= 0; i--) activeEnemies[i].TakeDamage(12);
    }

    float UiScale => Mathf.Max(0.6f, Mathf.Min(Screen.width / 360f, Screen.height / 500f));
    Rect BombRect => new Rect(Screen.width / UiScale - 80, Screen.height / UiScale - 72, 72, 64);
    internal bool OverBomb(Vector2 point) =>
        BombRect.Contains(new Vector2(point.x, Screen.height - point.y) / UiScale);

    void OnGUI()
    {
        float scale = UiScale;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (Finished) return;
        float center = Screen.width / (2f * scale);
        if (boss != null && boss.gameObject.activeSelf)
            GUI.Box(new Rect(center - 65, 36, 130, 26), $"BOSS   HP {boss.Health}");
        else if (Time.time < bannerUntil)
            GUI.Box(new Rect(center - 65, 36, 130, 26), $"STAGE {stage} / {LastStage}");
        GUI.Box(BombRect, $"BOMB [X]\n{bombs}");
        if (Input.touchCount == 0 && Event.current.type == EventType.MouseDown &&
            BombRect.Contains(Event.current.mousePosition)) Bomb();
    }
}