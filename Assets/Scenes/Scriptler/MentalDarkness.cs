using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mental çöküşünde ekranı karartır; karakterin etrafında küçük bir ışık dairesi kalır.
/// Mental düştükçe daire daralır. Objeye eklemene gerek yok, PlayerMental kendisi oluşturur.
/// </summary>
public class MentalDarkness : MonoBehaviour
{
    private static MentalDarkness instance;

    private PlayerMental mental;
    private RawImage image;
    private RectTransform rt;
    private float intensity;          // 0 = aydınlık, 1 = tam karanlık
    private float fadeTime = 2.5f;

    public static void Enable(PlayerMental m, bool instant)
    {
        if (instance == null) Create();
        instance.mental = m;
        if (instant) instance.intensity = 1f;
    }

    private static void Create()
    {
        GameObject go = new GameObject("MentalDarkness");
        DontDestroyOnLoad(go);
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -50;            // UI'nin (healthbar, mentalbar) altında kalsın
        instance = go.AddComponent<MentalDarkness>();

        GameObject imgGo = new GameObject("Dark");
        imgGo.transform.SetParent(go.transform, false);
        RawImage img = imgGo.AddComponent<RawImage>();
        img.raycastTarget = false;
        img.texture = BuildTexture();
        img.color = new Color(0f, 0f, 0f, 0f);

        instance.image = img;
        instance.rt = img.rectTransform;
        instance.rt.anchorMin = instance.rt.anchorMax = new Vector2(0.5f, 0.5f);
    }

    private static Texture2D BuildTexture()
    {
        const int n = 512;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        Color[] px = new Color[n * n];
        float half = n * 0.5f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.06f, 0.20f, r));
                px[y * n + x] = new Color(0f, 0f, 0f, a);
            }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }

    private void Update()
    {
        if (mental == null || image == null) return;

        intensity = Mathf.MoveTowards(intensity, 1f, Time.unscaledDeltaTime / fadeTime);
        image.color = new Color(0f, 0f, 0f, 0.96f * intensity);

        Camera cam = Camera.main;
        if (cam == null) return;

        // Işık dairesi yarıçapı (piksel): mental azaldıkça küçülür, hafif titrer
        float h = Screen.height;
        float radius = Mathf.Lerp(0.28f, 0.50f, mental.Normalized) * h;
        radius *= 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 6f) + 0.015f * Mathf.Sin(Time.unscaledTime * 17f);
        radius = Mathf.Lerp(radius * 3f, radius, intensity);   // kararırken daire kapanır

        float diag = Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height);
        float size = Mathf.Max(radius * 2f / 0.13f, diag * 2.1f);
        rt.sizeDelta = new Vector2(size, size);

        Vector3 sp = cam.WorldToScreenPoint(mental.transform.position + Vector3.up * 0.5f);
        rt.anchoredPosition = new Vector2(sp.x - Screen.width * 0.5f, sp.y - Screen.height * 0.5f);
    }
}