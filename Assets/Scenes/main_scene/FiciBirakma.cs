using UnityEngine;

public class FiciBirakma : MonoBehaviour
{
    [Header("Sprite'lar")]
    [SerializeField] private Sprite bosFiciSprite;
    [SerializeField] private Sprite doluFiciSprite;

    [Header("Ayarlar")]
    [SerializeField] private bool birdenFazlaBirakilabilir = false;

    private SpriteRenderer sr;
    private bool dolu;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && bosFiciSprite != null)
            sr.sprite = bosFiciSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (dolu && !birdenFazlaBirakilabilir) return;

        HeroMovement hero = other.GetComponent<HeroMovement>();
        if (hero == null)
            hero = other.GetComponentInParent<HeroMovement>();
        if (hero == null || !hero.oreTutuyor) return;

        hero.oreTutuyor = false;   // eldeki ore gider, Animator Idle'a döner
        dolu = true;

        if (sr != null && doluFiciSprite != null)
            sr.sprite = doluFiciSprite;
    }
}