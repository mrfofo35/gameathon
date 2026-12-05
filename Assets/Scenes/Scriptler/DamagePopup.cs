using TMPro;
using UnityEngine;

/// <summary>Vuruş yerinde yukarı süzülüp kaybolan hasar yazısı. Sahneye prefab gerekmez.</summary>
public class DamagePopup : MonoBehaviour
{
    private TextMeshPro tmp;
    private float life = 0.8f;
    private float timer;
    private float riseSpeed = 1.4f;
    private Color startColor;

    public static void Spawn(Vector3 position, string text, Color color, float fontSize = 3f)
    {
        GameObject go = new GameObject("DamagePopup");
        go.transform.position = position + new Vector3(Random.Range(-0.2f, 0.2f), 0f, 0f);

        DamagePopup p = go.AddComponent<DamagePopup>();
        p.tmp = go.AddComponent<TextMeshPro>();
        p.tmp.text = text;
        p.tmp.color = color;
        p.tmp.fontSize = fontSize;
        p.tmp.alignment = TextAlignmentOptions.Center;
        p.tmp.sortingOrder = 200;
        p.startColor = color;
    }

    private void Update()
    {
        timer += Time.unscaledDeltaTime;
        transform.position += Vector3.up * (riseSpeed * Time.unscaledDeltaTime);

        float k = timer / life;
        Color c = startColor; c.a = 1f - k * k;
        tmp.color = c;

        if (timer >= life) Destroy(gameObject);
    }
}