using UnityEngine;

/// <summary>Hasar alabilen her şey (oyuncu, düşman, kırılabilir obje...) bunu uygular.</summary>
public interface IDamageable
{
    bool IsDead { get; }
    /// <param name="hitSource">Vuruşun geldiği dünya konumu (geri tepme yönü için).</param>
    void TakeDamage(float amount, Vector2 hitSource);
}