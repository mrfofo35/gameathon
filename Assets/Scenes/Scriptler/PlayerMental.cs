using System;
using UnityEngine;

// Oyuncunun (hero) üzerine ekle.
public class PlayerMental : MonoBehaviour
{
    public float maxMental = 100f;
    public float CurrentMental { get; private set; }

    // UI bu event'i dinler: (şimdiki, maksimum)
    public event Action<float, float> OnMentalChanged;

    void Awake() => CurrentMental = maxMental;

    void Start() => OnMentalChanged?.Invoke(CurrentMental, maxMental);

    public void LoseMental(float amount)
    {
        CurrentMental = Mathf.Clamp(CurrentMental - amount, 0f, maxMental);
        OnMentalChanged?.Invoke(CurrentMental, maxMental);

        if (CurrentMental <= 0f)
            Debug.Log("Mental bitti!"); // buraya ölüm / delirme efekti ekleyebilirsin
    }

    public void RestoreMental(float amount) => LoseMental(-amount);
}