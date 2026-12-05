using UnityEngine;
using UnityEngine.UI;

/// <summary>Ekranı kısa süre renklendirir (hasar alınca kırmızı). Canvas'ı kendisi oluşturur.</summary>
public class ScreenFlash : MonoBehaviour
{
    private static ScreenFlash instance;

    private Image image;
    private Color color;
    private float duration = 0.25f;
    private float timer;

    public static void Flash(Color color, float duration = 0.25f)
    {
        if (instance == null) Create();
        instance.color = color;
        instance.duration = Mathf.Max(0.01f, duration);
        instance.timer = instance.duration;
    }

    private static void Create()
    {
        GameObject go = new GameObject("ScreenFlash");
        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        instance = go.AddComponent<ScreenFlash>();

        GameObject imgGo = new GameObject("Image");
        imgGo.transform.SetParent(go.transform, false);
        Image img = imgGo.AddComponent<Image>();
        img.raycastTarget = false;
        img.color = Color.clear;

        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        instance.image = img;
    }

    private void Update()
    {
        if (image == null) return;

        if (timer > 0f)
        {
            timer -= Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(timer / duration);
            Color c = color;
            c.a = color.a * k * k;
            image.color = c;
        }
        else if (image.color.a > 0f)
        {
            image.color = Color.clear;
        }
    }
}