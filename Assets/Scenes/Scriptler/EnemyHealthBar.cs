using UnityEngine;

/// <summary>
/// Düşmanın kafasında küçük can barı. Prefab/Canvas gerektirmez, kodla çizilir.
/// EnemyHealth otomatik ekler. Hasar alınca görünür, birkaç sn sonra gizlenir.
/// Düşman sola/sağa flip olsa da bar ters dönmez.
/// </summary>
[RequireComponent(typeof(EnemyHealth))]
public class EnemyHealthBar : MonoBehaviour
{
    public float width = 1.6f;
    public float height = 0.2f;
    public bool autoOffset = true;          // Collider'ın üstüne otomatik yerleştir
    public float yOffset = 1.2f;            // autoOffset kapalıysa kullanılır
    public bool alwaysVisible = false;
    public float hideAfter = 3f;
    public Color backColor = new Color(0f, 0f, 0f, 0.7f);
    public Color fullColor = new Color(0.3f, 0.9f, 0.3f);
    public Color emptyColor = new Color(0.95f, 0.2f, 0.2f);
    public float smooth = 10f;

    private EnemyHealth health;
    private Transform root;
    private Transform fill;
    private SpriteRenderer fillRenderer;
    private float shownFill = 1f;
    private float visibleTimer;
    private float offset;
    private static Sprite whiteSprite;

    private void Awake()
    {
        health = GetComponent<EnemyHealth>();
        Build();
    }

    private void OnEnable() { health.OnHealthChanged += OnChanged; }
    private void OnDisable() { if (health != null) health.OnHealthChanged -= OnChanged; }

    private void Build()
    {
        if (whiteSprite == null)
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            tex.filterMode = FilterMode.Point;
            whiteSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        }

        SpriteRenderer reference = GetComponentInChildren<SpriteRenderer>();
        int layerId = reference != null ? reference.sortingLayerID : 0;
        int order = reference != null ? reference.sortingOrder + 20 : 120;

        root = new GameObject("HealthBar").transform;
        root.SetParent(transform, false);

        SpriteRenderer back = CreatePart("Back", backColor, layerId, order);
        back.transform.localScale = new Vector3(width + 0.06f, height + 0.06f, 1f);
        back.transform.localPosition = new Vector3(-(width + 0.06f) / 2f, 0f, 0f);

        fillRenderer = CreatePart("Fill", fullColor, layerId, order + 1);
        fill = fillRenderer.transform;
        fill.localPosition = new Vector3(-width / 2f, 0f, 0f);
        fill.localScale = new Vector3(width, height, 1f);

        offset = yOffset;
        if (autoOffset)
        {
            Collider2D col = GetComponentInChildren<Collider2D>();
            if (col != null) offset = col.bounds.max.y - transform.position.y + 0.2f;
        }

        root.gameObject.SetActive(alwaysVisible);
    }

    private SpriteRenderer CreatePart(string name, Color color, int layerId, int order)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(root, false);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = whiteSprite;
        sr.color = color;
        sr.sortingLayerID = layerId;
        sr.sortingOrder = order;
        return sr;
    }

    private void OnChanged(float current, float max)
    {
        visibleTimer = hideAfter;
        if (root != null && !health.IsDead) root.gameObject.SetActive(true);
    }

    private void LateUpdate()
    {
        if (root == null) return;

        if (health.IsDead) { root.gameObject.SetActive(false); return; }

        if (!alwaysVisible)
        {
            visibleTimer -= Time.deltaTime;
            if (visibleTimer <= 0f) { root.gameObject.SetActive(false); return; }
        }

        // Düşmanın scale/flip'inden etkilenmesin
        Vector3 s = transform.lossyScale;
        root.position = transform.position + Vector3.up * offset;
        root.rotation = Quaternion.identity;
        root.localScale = new Vector3(s.x != 0f ? 1f / s.x : 1f, s.y != 0f ? 1f / s.y : 1f, 1f);

        float target = health.Normalized;
        shownFill = Mathf.Lerp(shownFill, target, Time.deltaTime * smooth);
        fill.localScale = new Vector3(width * shownFill, height, 1f);
        fillRenderer.color = Color.Lerp(emptyColor, fullColor, shownFill);
    }
}