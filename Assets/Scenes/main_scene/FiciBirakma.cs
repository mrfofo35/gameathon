using UnityEngine;

public class FiciBirakma : MonoBehaviour
{
    [SerializeField] private Sprite bosFiciSprite;
    [SerializeField] private Sprite doluFiciSprite;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null && bosFiciSprite != null) sr.sprite = bosFiciSprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        HeroMovement hero = other.GetComponent<HeroMovement>();
        if (hero == null) hero = other.GetComponentInParent<HeroMovement>();
        if (hero == null || !hero.oreTutuyor) return;   // elinde ore yoksa bir şey olmaz

        hero.oreTutuyor = false;      // ore elden gider
        MadenSayaci.Ekle();           // sayaç 1 artar

        if (sr != null && doluFiciSprite != null) sr.sprite = doluFiciSprite;
    }
}