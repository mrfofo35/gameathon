using UnityEngine;
using System;

public class PlayerMental : MonoBehaviour
{
    [Header("Mental Ayarları")]
    public float maxMental = 100f;
    public float currentMental = 100f;
    public int toplamTeslimatHedefi = 4;

    [Header("SlowWalk / Kafayı Yeme Modu")]
    [Tooltip("SlowWalk sahnesinde işaretlersen mental sürekli yavaşça erir")]
    public bool slowWalkAktif = false;
    public float slowWalkDususHizi = 8f;

    [Header("Yavaş Azalma Hızı")]
    public float erimeHizi = 18f;

    public event Action<float, float> OnMentalChanged;

    public float MentalOrani => Mathf.Clamp01(currentMental / maxMental);
    public float Normalized => MentalOrani;

    private static int animasyonuOynatilanTeslimat = 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic()
    {
        animasyonuOynatilanTeslimat = 0;
    }

    private float hedefMental;
    private bool breakdownTetiklendi = false;

    void Start()
    {
        if (slowWalkAktif)
        {
            // SlowWalk sahnesinde mevcut mentalden (veya full/düşük seviyeden) sürekli erimeye başla
            hedefMental = 0f;
        }
        else
        {
            int baslangicTeslimat = Mathf.Clamp(animasyonuOynatilanTeslimat, 0, toplamTeslimatHedefi);
            currentMental = HesaplaHedefMental(baslangicTeslimat);

            int guncelTeslimat = Mathf.Clamp(MadenSayaci.teslimEdilen, 0, toplamTeslimatHedefi);
            hedefMental = HesaplaHedefMental(guncelTeslimat);
            animasyonuOynatilanTeslimat = guncelTeslimat;
        }

        OnMentalChanged?.Invoke(currentMental, maxMental);
    }

    void Update()
    {
        if (slowWalkAktif)
        {
            // SlowWalk sahnesinde yürürken mental sürekli sıfıra doğru erir
            if (currentMental > 0f)
            {
                currentMental = Mathf.MoveTowards(currentMental, 0f, slowWalkDususHizi * Time.deltaTime);
                OnMentalChanged?.Invoke(currentMental, maxMental);
            }
        }
        else
        {
            int guncelTeslimat = Mathf.Clamp(MadenSayaci.teslimEdilen, 0, toplamTeslimatHedefi);
            if (guncelTeslimat != animasyonuOynatilanTeslimat)
            {
                animasyonuOynatilanTeslimat = guncelTeslimat;
                hedefMental = HesaplaHedefMental(guncelTeslimat);
            }

            if (!Mathf.Approximately(currentMental, hedefMental))
            {
                currentMental = Mathf.MoveTowards(currentMental, hedefMental, erimeHizi * Time.deltaTime);
                OnMentalChanged?.Invoke(currentMental, maxMental);
            }
        }

        if (currentMental <= 0.01f && !breakdownTetiklendi)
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

    public void LoseMental(float miktar)
    {
        hedefMental = Mathf.Clamp(hedefMental - miktar, 0f, maxMental);
        if (slowWalkAktif)
            currentMental = Mathf.Clamp(currentMental - miktar, 0f, maxMental);
    }

    public void MentalArtir(float miktar)
    {
        hedefMental = Mathf.Clamp(hedefMental + miktar, 0f, maxMental);
    }

    public void TriggerBreakdown()
    {
        Debug.Log("Mental tamamen tükendi!");
    }
}