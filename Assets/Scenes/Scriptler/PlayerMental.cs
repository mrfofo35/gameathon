using UnityEngine;
using System;

public class PlayerMental : MonoBehaviour
{
    [Header("Mental Ayarları")]
    public float maxMental = 100f;
    public float currentMental = 100f;
    public int toplamTeslimatHedefi = 4;

    [Header("Yavaş Azalma Hızı")]
    [Tooltip("Teslimat yapıldığında mentalin hedefe doğru ne kadar yavaş eriyeceği")]
    public float erimeHizi = 15f;

    public event Action<float, float> OnMentalChanged;

    public float MentalOrani => Mathf.Clamp01(currentMental / maxMental);
    public float Normalized => MentalOrani;

    private int sonBilinenTeslimat = -1;
    private float hedefMental;
    private bool breakdownTetiklendi = false;

    void Start()
    {
        // Sahne başlarken mevcut teslimat sayısına göre mentali ayarla
        int mevcutTeslimat = Mathf.Clamp(MadenSayaci.teslimEdilen, 0, toplamTeslimatHedefi);
        sonBilinenTeslimat = mevcutTeslimat;

        hedefMental = HesaplaHedefMental(mevcutTeslimat);
        currentMental = hedefMental;

        OnMentalChanged?.Invoke(currentMental, maxMental);
    }

    void Update()
    {
        // MadenSayaci.teslimEdilen arttığı an yeni hedefi belirle
        int guncelTeslimat = Mathf.Clamp(MadenSayaci.teslimEdilen, 0, toplamTeslimatHedefi);
        if (guncelTeslimat != sonBilinenTeslimat)
        {
            sonBilinenTeslimat = guncelTeslimat;
            hedefMental = HesaplaHedefMental(guncelTeslimat);
        }

        // Mevcut mentali hedef mentale doğru yavaş yavaş azalt
        if (!Mathf.Approximately(currentMental, hedefMental))
        {
            currentMental = Mathf.MoveTowards(currentMental, hedefMental, erimeHizi * Time.deltaTime);
            OnMentalChanged?.Invoke(currentMental, maxMental);
        }

        // 4. teslimat tamamlanıp mental 0'a indiğinde çöküşü tetikle
        if (guncelTeslimat >= toplamTeslimatHedefi && currentMental <= 0.01f && !breakdownTetiklendi)
        {
            currentMental = 0f;
            breakdownTetiklendi = true;
            TriggerBreakdown();
        }
    }

    private float HesaplaHedefMental(int teslimSayisi)
    {
        float oran = 1f - ((float)teslimSayisi / toplamTeslimatHedefi);
        return Mathf.Clamp(maxMental * oran, 0f, maxMental);
    }

    // Dışarıdan anlık zarar vermek isteyen scriptler (MentalHazard vb.) için
    public void LoseMental(float miktar)
    {
        hedefMental = Mathf.Clamp(hedefMental - miktar, 0f, maxMental);
    }

    public void MentalArtir(float miktar)
    {
        hedefMental = Mathf.Clamp(hedefMental + miktar, 0f, maxMental);
    }

    public void TriggerBreakdown()
    {
        Debug.Log("4. Maden teslim edildi, mental tamamen tükendi!");
        // Karakterin çöküş animasyonu veya bitiş sahnesi buraya gelecek
    }
}