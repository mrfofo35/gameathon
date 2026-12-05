using UnityEngine;

/// <summary>
/// Kamera sarsıntısı. Kameraya elle eklemene gerek yok:
/// CameraShake.Shake(0.1f, 0.15f); çağrılınca ana kameraya kendini ekler.
/// Kamera takip script'iyle çakışmaz (önceki sarsıntıyı her karede geri alır).
/// </summary>
[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    private static CameraShake instance;

    private float amplitude;
    private float timeLeft;
    private float total;
    private Vector3 lastOffset;

    public static void Shake(float amount = 0.1f, float duration = 0.15f)
    {
        if (instance == null)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            instance = cam.GetComponent<CameraShake>();
            if (instance == null) instance = cam.gameObject.AddComponent<CameraShake>();
        }
        if (amount >= instance.amplitude * (instance.timeLeft / Mathf.Max(0.01f, instance.total)))
        {
            instance.amplitude = amount;
            instance.total = duration;
            instance.timeLeft = duration;
        }
    }

    private void Update()
    {
        // Takip script'i LateUpdate'te çalışmadan önce sarsıntıyı geri al
        transform.position -= lastOffset;
        lastOffset = Vector3.zero;
    }

    private void LateUpdate()
    {
        if (timeLeft <= 0f) return;

        timeLeft -= Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(timeLeft / Mathf.Max(0.01f, total));
        Vector2 r = Random.insideUnitCircle * (amplitude * k);
        lastOffset = new Vector3(r.x, r.y, 0f);
        transform.position += lastOffset;

        if (timeLeft <= 0f) amplitude = 0f;
    }
}