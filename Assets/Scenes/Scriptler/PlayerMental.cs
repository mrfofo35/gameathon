using System;
using UnityEngine;

/// <summary>
/// hero'ya eklenir. Mental sağlığı tutar. 3. madende TriggerBreakdown() ile "çöküş" başlar:
/// mental düşer, ekran kararır, saldırı gücü azalır. Değerler sahneler arası PlayerSession'da saklanır.
/// </summary>
public class PlayerMental : MonoBehaviour
{
    public float maxMental = 100f;

    [Header("Çöküş")]
    public float breakdownDamage = 50f;                       // Çöküşte düşecek mental
    [Range(0.05f, 1f)] public float minAttackMultiplier = 0.35f;  // Mental 0 iken saldırı çarpanı
    [Range(0.1f, 1f)] public float maxHitFractionWhenBroken = 0.34f; // Tek vuruş düşmanın canının en fazla bu kadarını alır (tek atamazsın)
    public bool darknessOnBreakdown = true;

    public float CurrentMental { get; private set; }
    public bool IsBroken { get; private set; }
    public float Normalized => maxMental > 0f ? CurrentMental / maxMental : 0f;

    // Çöküş yaşandıysa saldırı gücü mentalle birlikte düşer
    public float AttackMultiplier => IsBroken ? Mathf.Lerp(minAttackMultiplier, 1f, Normalized) : 1f;

    // UI bu event'i dinler: (şimdiki, maksimum)
    public event Action<float, float> OnMentalChanged;

    const string KeyMental = "mental";
    const string KeyBroken = "mentalBroken";

    void Awake()
    {
        CurrentMental = PlayerSession.TryGetValue(KeyMental, out float m) ? Mathf.Clamp(m, 0f, maxMental) : maxMental;
        IsBroken = PlayerSession.TryGetValue(KeyBroken, out float b) && b > 0.5f;
    }

    void Start()
    {
        OnMentalChanged?.Invoke(CurrentMental, maxMental);
        if (IsBroken && darknessOnBreakdown) MentalDarkness.Enable(this, true);
    }

    public void LoseMental(float amount)
    {
        CurrentMental = Mathf.Clamp(CurrentMental - amount, 0f, maxMental);
        PlayerSession.SetValue(KeyMental, CurrentMental);
        OnMentalChanged?.Invoke(CurrentMental, maxMental);

        if (CurrentMental <= 0f) Debug.Log("Mental bitti!");
    }

    public void RestoreMental(float amount) => LoseMental(-amount);

    /// <summary>3. madenden sonra çağrılır. Bir kez çalışır.</summary>
    public void TriggerBreakdown()
    {
        if (IsBroken) return;
        IsBroken = true;
        PlayerSession.SetValue(KeyBroken, 1f);

        LoseMental(breakdownDamage);
        ScreenFlash.Flash(new Color(0.35f, 0.05f, 0.5f, 0.8f), 0.8f);
        CameraShake.Shake(0.25f, 0.7f);
        if (darknessOnBreakdown) MentalDarkness.Enable(this, false);
    }
}