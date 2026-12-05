using TMPro;
using UnityEngine;

/// <summary>Vuruş yerinde zıplayarak çıkıp yukarı süzülen ve kaybolan hasar yazısı.</summary>
public class DamagePopup : MonoBehaviour
{
    private TextMeshPro tmp;
    private float life = 0.85f;
    private float timer;
    private float riseSpeed = 2.2f;
    private float drift;
    private Color startColor;

    public static void Spawn(Vector3 position, string text, Color color, float fontSize = 3f)
    {
        GameObject go = new GameObject("DamagePopup");
        go.transform.position = position + new Vector3(Random.Range(-0.25f, 0.25f), 0f, 0f);

        DamagePopup p = go.AddComponent<DamagePopup>();
        p.tmp = go.AddComponent<TextMeshPro>();
        p.tmp.text = text;
        p.tmp.color = color;
        p.tmp.fontSize = fontSize;
        p.tmp.fontStyle = FontStyles.Bold;
        p.tmp.alignment = TextAlignmentOptions.Center;
        p.tmp.sortingOrder = 200;
        p.startColor = color;
        p.drift = Random.Range(-0.6f, 0.6f);
        go.transform.localScale = Vector3.one * 0.5f;
    }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        timer += dt;
        float k = Mathf.Clamp01(timer / life);

        // Yukarı süzül, giderek yavaşla
        transform.position += new Vector3(drift * dt, riseSpeed * (1f - k) * dt, 0f);

        // Pop animasyonu: küçükten büyüğe zıpla, sonra oturur
        float pop = timer < 0.1f
            ? Mathf.Lerp(0.5f, 1.35f, timer / 0.1f)
            : Mathf.Lerp(1.35f, 1f, Mathf.Clamp01((timer - 0.1f) / 0.12f));
        transform.localScale = Vector3.one * pop;

        Color c = startColor; c.a = 1f - k * k * k;
        tmp.color = c;

        if (timer >= life) Destroy(gameObject);
    }
}