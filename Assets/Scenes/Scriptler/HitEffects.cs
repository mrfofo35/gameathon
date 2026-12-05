using UnityEngine;

/// <summary>
/// Vuruş efektleri: yanlardan fırlayan kalpler ve kıvılcımlar.
/// Sprite'lar kodla çizilir (pixel art), ekstra dosya/prefab gerekmez.
/// </summary>
public static class HitEffects
{
    private static Sprite heartSprite;
    private static Sprite dotSprite;

    /// <summary>Objenin iki yanından yukarı doğru küçük kalpler fırlatır.</summary>
    public static void Hearts(Vector3 center, float halfWidth, int count,
                              SpriteRenderer reference = null, float sizeMul = 1f)
    {
        Sprite s = Heart();
        for (int i = 0; i < count; i++)
        {
            float side = count == 1 ? (Random.value < 0.5f ? -1f : 1f) : (i % 2 == 0 ? -1f : 1f);
            Vector3 pos = center + new Vector3(side * halfWidth, Random.Range(-0.2f, 0.4f), 0f);
            Vector2 vel = new Vector2(side * Random.Range(1.2f, 3.2f), Random.Range(3f, 5.5f));
            float size = Random.Range(0.9f, 1.4f) * sizeMul;
            HitParticle.Spawn(s, pos, vel, 9f, Random.Range(0.6f, 0.95f), size,
                              Color.white, Random.Range(-90f, 90f), reference, false);
        }
    }

    /// <summary>Vuruş noktasından saçılan kıvılcımlar. away: kıvılcımların gideceği ana yön.</summary>
    public static void Sparks(Vector3 position, Vector2 away, int count, Color color,
                              SpriteRenderer reference = null)
    {
        Sprite s = Dot();
        Vector2 dir = away.sqrMagnitude < 0.001f ? Vector2.up : away.normalized;
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(-50f, 50f) * Mathf.Deg2Rad;
            Vector2 d = new Vector2(
                dir.x * Mathf.Cos(angle) - dir.y * Mathf.Sin(angle),
                dir.x * Mathf.Sin(angle) + dir.y * Mathf.Cos(angle));
            Vector2 vel = d * Random.Range(4f, 9f);
            HitParticle.Spawn(s, position, vel, 14f, Random.Range(0.2f, 0.4f),
                              Random.Range(0.07f, 0.14f), color, 0f, reference, true);
        }
    }

    private static Sprite Heart()
    {
        if (heartSprite != null) return heartSprite;

        string[] rows =
        {
            ".#h.##.",
            "#hh####",
            "#######",
            ".#####.",
            "..###..",
            "...#..."
        };
        int w = 7, h = 6;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;

        Color red = new Color(0.92f, 0.13f, 0.22f, 1f);
        Color pink = new Color(1f, 0.65f, 0.72f, 1f);
        Color clear = new Color(0f, 0f, 0f, 0f);

        for (int y = 0; y < h; y++)
        {
            string row = rows[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                char c = row[x];
                tex.SetPixel(x, y, c == '#' ? red : c == 'h' ? pink : clear);
            }
        }
        tex.Apply();
        heartSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
        return heartSprite;
    }

    private static Sprite Dot()
    {
        if (dotSprite != null) return dotSprite;
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        dotSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        return dotSprite;
    }
}