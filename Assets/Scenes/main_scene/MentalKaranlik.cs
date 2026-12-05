using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Çöküşte ekranı karartır, karakterin etrafında titreyen küçük bir ışık dairesi bırakır.
/// MentalSistemi kendisi oluşturur, elle bir objeye eklemen gerekmez.
/// Not: Ana Canvas "Screen Space - Overlay" olmalı ki barlar karanlığın üstünde kalsın.
/// </summary>
public class MentalKaranlik : MonoBehaviour
{
    private MentalSistemi sistem;
    private RawImage img;
    private RectTransform rt;
    private float yogunluk;   // 0 = aydınlık, 1 = tam karanlık
    private float hedef;

    private static Texture2D tex;

    public static MentalKaranlik Olustur(MentalSistemi sistem)
    {
        GameObject root = new GameObject("MentalKaranlik");
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -50;                       // UI'nin altında

        MentalKaranlik k = root.AddComponent<MentalKaranlik>();
        k.sistem = sistem;

        GameObject imgGo = new GameObject("Karanlik");
        imgGo.transform.SetParent(root.transform, false);
        k.img = imgGo.AddComponent<RawImage>();
        k.img.raycastTarget = false;
        k.img.texture = Doku();
        k.img.color = Color.clear;

        k.rt = k.img.rectTransform;
        k.rt.anchorMin = k.rt.anchorMax = new Vector2(0.5f, 0.5f);
        return k;
    }

    public void Ac(bool aninda)
    {
        hedef = 1f;
        if (aninda) yogunluk = 1f;
    }

    public void Kapat() { hedef = 0f; }

    private static Texture2D Doku()
    {
        if (tex != null) return tex;

        const int n = 512;
        tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color[] px = new Color[n * n];
        float half = n * 0.5f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = Mathf.Sqrt((x - half) * (x - half) + (y - half) * (y - half)) / half;
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.06f, 0.20f, r));
                px[y * n + x] = new Color(1f, 1f, 1f, a);   // rengi RawImage.color verir
            }
        tex.SetPixels(px);
        tex.Apply();
        return tex;
    }

    private void Update()
    {
        if (sistem == null) { Destroy(gameObject); return; }

        float sure = Mathf.Max(0.01f, sistem.karanlikGecisSuresi);
        yogunluk = Mathf.MoveTowards(yogunluk, hedef, Time.unscaledDeltaTime / sure);
        float e = Mathf.SmoothStep(0f, 1f, yogunluk);

        Color c = sistem.karanlikRengi;
        c.a = sistem.karanlikSiddeti * e;
        img.color = c;

        Camera cam = Camera.main;
        if (cam == null) return;

        // Işık dairesi: mental azaldıkça küçülür, düşük mentalde daha çok titrer
        float n = sistem.Normalized;
        float h = Screen.height;
        float r = Mathf.Lerp(sistem.isikYaricapiMin, sistem.isikYaricapiMax, n) * h;

        float t = Time.unscaledTime;
        float titreme = Mathf.Lerp(0.012f, 0.05f, 1f - n);
        r *= 1f + 0.025f * Mathf.Sin(t * 5f) + 0.012f * Mathf.Sin(t * 13.7f) + titreme * Mathf.Sin(t * 31f);
        r = Mathf.Lerp(r * 3f, r, e);                    // kararırken daire kapanır

        // Texture'da ışık deliği ~0.13'lük kısım; ekranı tamamen kaplaması için alt sınır koy
        float diag = Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height);
        float size = Mathf.Max(r * 2f / 0.13f, diag * 2.1f);
        rt.sizeDelta = new Vector2(size, size);

        Vector3 sp = cam.WorldToScreenPoint(sistem.transform.position + Vector3.up * 0.5f);
        rt.anchoredPosition = new Vector2(sp.x - Screen.width * 0.5f, sp.y - Screen.height * 0.5f);
    }
}