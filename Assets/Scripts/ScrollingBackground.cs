using UnityEngine;

[RequireComponent(typeof(Camera))]
public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] layers;
    [SerializeField] private float scrollSpeed = 1.5f;
    private Camera view;
    private SpriteRenderer[] copies;
    private float[] offsets;

    void Awake()
    {
        view = GetComponent<Camera>();
        copies = new SpriteRenderer[layers.Length];
        offsets = new float[layers.Length];
        for (int i = 0; i < layers.Length; i++)
            copies[i] = Instantiate(layers[i], layers[i].transform.parent);
    }

    void LateUpdate()
    {
        float height = 2f * view.orthographicSize;
        float width = height * view.aspect;
        for (int i = 0; i < layers.Length; i++)
        {
            var layer = layers[i];
            var bounds = layer.sprite.bounds;
            float scale = Mathf.Max(width / bounds.size.x, height / bounds.size.y);
            float tileHeight = bounds.size.y * scale;
            offsets[i] = Mathf.Repeat(offsets[i] + scrollSpeed * (1f + i * 0.35f) * Time.deltaTime, tileHeight);
            Vector3 position = new Vector3(transform.position.x,
                transform.position.y - height / 2f + tileHeight / 2f - offsets[i], layer.transform.position.z);
            position.x -= bounds.center.x * scale;
            position.y -= bounds.center.y * scale;
            layer.transform.localScale = copies[i].transform.localScale = new Vector3(scale, scale, 1);
            layer.transform.position = position;
            copies[i].transform.position = position + Vector3.up * tileHeight;
        }
    }
}
