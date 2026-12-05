using System.Collections;
using UnityEngine;

/// <summary>
/// Vurulma geri bildirimi: çift darbeli kırmızı flaş, sıkışıp-uzama (squash & stretch)
/// ve dokunulmazlıkta yanıp sönme. PlayerHealth ve EnemyHealth otomatik ekler.
/// </summary>
public class HitFlash : MonoBehaviour
{
    public SpriteRenderer[] renderers;
    public Color flashColor = new Color(1f, 0.1f, 0.1f, 1f);
    public float pulseDuration = 0.07f;
    public float gapDuration = 0.04f;
    public int pulses = 2;
    public float blinkInterval = 0.08f;
    [Range(0f, 1f)] public float blinkAlpha = 0.35f;

    private Coroutine flashRoutine;
    private Coroutine blinkRoutine;
    private Coroutine punchRoutine;
    private Color[] saved;
    private Vector3 punchFactor = Vector3.one;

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

    /// <summary>Vurulunca sıkışıp geri açılma. amount: 0.25 = %25.</summary>
    public void Punch(float amount = 0.25f, float duration = 0.15f)
    {
        if (!isActiveAndEnabled) return;
        if (punchRoutine != null) { StopCoroutine(punchRoutine); ApplyPunch(Vector3.one); }
        punchRoutine = StartCoroutine(PunchRoutine(amount, duration));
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
            if (renderers[i] != null) saved[i] = renderers[i].color;

        for (int p = 0; p < pulses; p++)
        {
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null) continue;
                Color c = flashColor; c.a = renderers[i].color.a;
                renderers[i].color = c;
            }
            yield return new WaitForSeconds(pulseDuration);

            if (p < pulses - 1)
            {
                Restore();
                yield return new WaitForSeconds(gapDuration);
            }
        }
        Restore();
        flashRoutine = null;
    }

    // Rengi geri verir ama o anki alpha'yı korur (ölüm sönmesi / yanıp sönme bozulmasın)
    private void Restore()
    {
        if (saved == null) return;
        for (int i = 0; i < renderers.Length && i < saved.Length; i++)
        {
            if (renderers[i] == null) continue;
            Color c = saved[i]; c.a = renderers[i].color.a;
            renderers[i].color = c;
        }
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

    private IEnumerator PunchRoutine(float amount, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Sin(Mathf.Clamp01(t / duration) * Mathf.PI);
            ApplyPunch(new Vector3(1f + amount * k, 1f - amount * k, 1f));
            yield return null;
        }
        ApplyPunch(Vector3.one);
        punchRoutine = null;
    }

    // Mevcut scale'den önceki çarpanı çıkarıp yenisini uygular (flip edilse bile bozulmaz)
    private void ApplyPunch(Vector3 factor)
    {
        Vector3 s = transform.localScale;
        Vector3 baseScale = new Vector3(s.x / punchFactor.x, s.y / punchFactor.y, s.z);
        punchFactor = factor;
        transform.localScale = new Vector3(baseScale.x * factor.x, baseScale.y * factor.y, baseScale.z);
    }
}