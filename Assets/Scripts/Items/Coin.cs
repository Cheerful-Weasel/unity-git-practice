using UnityEngine;

public class Coin : Item, IEffect
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable() => DestroyAfterTime();

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public override void DestroyAfterTime()
    {
        Invoke("GetOpaque", 3f);
        Destroy(gameObject, 5f);
    }

    void DestroyThis()
    {
        Destroy(gameObject);
    }

    public override void ApplyItem()
    {
        FindFirstObjectByType<GameManager>().OnEnemyDie();
        DestroyThis();
    }

    public void GetOpaque()
    {
        Color32 color = GetComponent<SpriteRenderer>().color;
        GetComponent<SpriteRenderer>().color = new Color32(color.r, color.g, color.b, 50);
    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Player"))
        {
            ApplyItem();            
        }
    }
}
