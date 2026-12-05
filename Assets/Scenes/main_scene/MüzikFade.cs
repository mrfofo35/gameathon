using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class MuzikFade : MonoBehaviour
{
    [SerializeField] private float hedefSes = 1.0f;
    [SerializeField] private float fadeInSuresi = 2f;
    [SerializeField] private bool sahneDegisinceDevamEt = false;

    private static MuzikFade ornek;
    private AudioSource kaynak;

    private void Awake()
    {
        if (sahneDegisinceDevamEt)
        {
            if (ornek != null) { Destroy(gameObject); return; }
            ornek = this;
            DontDestroyOnLoad(gameObject);
        }
        kaynak = GetComponent<AudioSource>();
    }

    private void Start()
    {
        kaynak.volume = 0f;
        StartCoroutine(Fade(0f, hedefSes, fadeInSuresi));
    }

    // Dışarıdan çağır: MuzikFade.Kapat(1.5f);
    public static void Kapat(float sure)
    {
        if (ornek != null) ornek.StartCoroutine(ornek.Fade(ornek.kaynak.volume, 0f, sure));
    }

    public void FadeOutBaslat(float sure)
    {
        StartCoroutine(Fade(kaynak.volume, 0f, sure));
    }

    private IEnumerator Fade(float from, float to, float sure)
    {
        float t = 0f;
        while (t < sure)
        {
            t += Time.unscaledDeltaTime;
            kaynak.volume = Mathf.Lerp(from, to, t / sure);
            yield return null;
        }
        kaynak.volume = to;
    }
}