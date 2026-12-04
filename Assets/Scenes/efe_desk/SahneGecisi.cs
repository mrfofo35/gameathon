using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SahneGecisi : MonoBehaviour
{
    public string sahneAdi = "MagaraIci";
    public float sure = 1f;

    bool basladi;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (basladi || !other.CompareTag("Player")) return;
        basladi = true;

        // Karakteri durdur
        var hareket = other.GetComponent<HeroMovement>();
        if (hareket != null) hareket.enabled = false;
        other.attachedRigidbody.linearVelocity = Vector2.zero;
        var anim = other.GetComponent<Animator>();
        if (anim != null) anim.SetBool("yuruyor", false);

        StartCoroutine(Gecis());
    }

    IEnumerator Gecis()
    {
        // Siyah ekran
        var perde = new GameObject("Perde", typeof(Canvas), typeof(CanvasGroup), typeof(Image));
        var canvas = perde.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        perde.GetComponent<Image>().color = Color.black;
        var grup = perde.GetComponent<CanvasGroup>();
        grup.alpha = 0;

        DontDestroyOnLoad(perde);
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        GetComponent<Collider2D>().enabled = false;

        for (float t = 0; t < sure; t += Time.deltaTime)   // kararma
        {
            grup.alpha = t / sure;
            yield return null;
        }
        grup.alpha = 1;

        yield return SceneManager.LoadSceneAsync(sahneAdi);

        for (float t = 0; t < sure; t += Time.deltaTime)   // açılma
        {
            grup.alpha = 1 - t / sure;
            yield return null;
        }

        Destroy(perde);
        Destroy(gameObject);
    }
}