using System.Collections;
using UnityEngine;

/// <summary>
/// Vurulunca sprite'ı renklendirir (flash) ve dokunulmazlıkta yanıp söndürür (blink).
/// PlayerHealth ve EnemyHealth bunu otomatik ekler, elle eklemen gerekmez.
/// </summary>
public class HitFlash : MonoBehaviour
{
    public SpriteRenderer[] renderers;
    public Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    public float flashDuration = 0.1f;
    public float blinkInterval = 0.08f;
    [Range(0f, 1f)] public float blinkAlpha = 0.35f;

    private Coroutine flashRoutine;
    private Coroutine blinkRoutine;
    private Color[] saved;

    private void Awake()
    {
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    public void Flash()
    {
        if (!isActiveAndEnabled || renderers.Length == 0) return;
        if (flashRoutine != null) { StopCoroutine(flashRoutine); Restore(); }
        flashRoutine = StartCoroutine(FlashRoutine());
    }

    public void Blink(float totalTime)
    {
        if (!isActiveAndEnabled || renderers.Length == 0) return;
        if (blinkRoutine != null) { StopCoroutine(blinkRoutine); SetAlpha(1f); }
        blinkRoutine = StartCoroutine(BlinkRoutine(totalTime));
    }

    public void SetAlpha(float a)
    {
        foreach (var r in renderers)
        {
            if (r == null) continue;
            Color c = r.color; c.a = a; r.color = c;
        }
    }

    private IEnumerator FlashRoutine()
    {
        saved = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            saved[i] = renderers[i].color;
            Color c = flashColor; c.a = saved[i].a;
            renderers[i].color = c;
        }
        yield return new WaitForSeconds(flashDuration);
        Restore();
        flashRoutine = null;
    }

    private void Restore()
    {
        if (saved == null) return;
        for (int i = 0; i < renderers.Length && i < saved.Length; i++)
            if (renderers[i] != null) renderers[i].color = saved[i];
    }

    private IEnumerator BlinkRoutine(float total)
    {
        float t = 0f;
        bool low = true;
        while (t < total)
        {
            SetAlpha(low ? blinkAlpha : 1f);
            low = !low;
            yield return new WaitForSeconds(blinkInterval);
            t += blinkInterval;
        }
        SetAlpha(1f);
        blinkRoutine = null;
    }
}