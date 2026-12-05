using UnityEngine;

public class YavaslatmaAlani : MonoBehaviour
{
    [Range(0.05f, 1f)]
    [SerializeField] private float hizCarpani = 0.5f;
    [SerializeField] private bool ziplamayiDaYavaslat = false;
    [SerializeField] private string yorguParametresi = "yorgun";

    private static int icindeOlunanAlan;
    private static float orijinalHiz, orijinalKosu, orijinalZipla;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Sifirla() { icindeOlunanAlan = 0; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        HeroMovement hero = HeroBul(other);
        if (hero == null) return;

        if (icindeOlunanAlan == 0)
        {
            orijinalHiz = hero.speed;
            orijinalKosu = hero.runSpeed;
            orijinalZipla = hero.jumpForce;

            hero.speed = orijinalHiz * hizCarpani;
            hero.runSpeed = orijinalKosu * hizCarpani;
            if (ziplamayiDaYavaslat) hero.jumpForce = orijinalZipla * hizCarpani;

            YorguAyarla(hero, true);
        }
        icindeOlunanAlan++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        HeroMovement hero = HeroBul(other);
        if (hero == null) return;

        icindeOlunanAlan = Mathf.Max(0, icindeOlunanAlan - 1);
        if (icindeOlunanAlan == 0)
        {
            hero.speed = orijinalHiz;
            hero.runSpeed = orijinalKosu;
            hero.jumpForce = orijinalZipla;

            YorguAyarla(hero, false);
        }
    }

    private void YorguAyarla(HeroMovement hero, bool yorgun)
    {
        if (string.IsNullOrEmpty(yorguParametresi)) return;
        Animator anim = hero.GetComponent<Animator>();
        if (anim == null) anim = hero.GetComponentInChildren<Animator>();
        if (anim != null) anim.SetBool(yorguParametresi, yorgun);
    }

    private HeroMovement HeroBul(Collider2D other)
    {
        HeroMovement h = other.GetComponent<HeroMovement>();
        return h != null ? h : other.GetComponentInParent<HeroMovement>();
    }
}