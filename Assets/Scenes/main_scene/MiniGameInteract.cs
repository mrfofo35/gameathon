using UnityEngine;
using UnityEngine.Events;
using TMPro;
using System.Collections;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MiniGameInteract : MonoBehaviour
{
    [Header("Yazı Ayarları")]
    [SerializeField] private string promptText = "Etkileşim için E";
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private float textSize = 4f;
    [SerializeField] private float heightOffset = 1.5f;
    [SerializeField] private int sortingOrder = 100;

    [Header("Fade Ayarları")]
    [SerializeField] private float fadeInDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    [Header("Tool ve Animasyon Ayarları")]
    [SerializeField] private GameObject toolObjesi;
    [SerializeField] private Sprite toolSprite;
    [SerializeField] private AnimationClip kazmaAnimasyonu;
    [SerializeField] private string kazmaParametresi = "kaziyor";
    [SerializeField] private bool triggerOlarakCalistir = false;
    [SerializeField] private bool minigameBitinceDurdur = true; // EKLENDİ
    [SerializeField] private float kazmaSuresi = 1.0f;

    [Header("Etkileşim")]
    public UnityEvent onInteract;

    private TextMeshPro promptText_TMP;
    private float currentAlpha;
    private float targetAlpha;
    private bool playerInRange;
    private Animator cachedPlayerAnimator;
    private Coroutine kazmaCoroutine;
    private bool minigameAktif;
    private int sonBitisFrame = -1;

    private void Start()
    {
        CreatePrompt();

        if (toolObjesi != null)
        {
            if (toolSprite != null)
            {
                SpriteRenderer toolSr = toolObjesi.GetComponent<SpriteRenderer>();
                if (toolSr != null)
                    toolSr.sprite = toolSprite;
            }
            toolObjesi.SetActive(false);
        }
    }

    private void CreatePrompt()
    {
        GameObject promptObject = new GameObject("InteractPrompt");
        promptObject.transform.SetParent(transform, false);
        promptObject.transform.position = transform.position + Vector3.up * heightOffset;

        Vector3 parentScale = transform.lossyScale;
        promptObject.transform.localScale = new Vector3(
            1f / Mathf.Max(0.0001f, Mathf.Abs(parentScale.x)),
            1f / Mathf.Max(0.0001f, Mathf.Abs(parentScale.y)),
            1f);

        promptText_TMP = promptObject.AddComponent<TextMeshPro>();
        promptText_TMP.text = promptText;
        promptText_TMP.fontSize = textSize;
        promptText_TMP.alignment = TextAlignmentOptions.Center;
        promptText_TMP.sortingOrder = sortingOrder;

        currentAlpha = 0f;
        targetAlpha = 0f;
        ApplyAlpha();
    }

    private void Update()
    {
        bool eBasildi = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            eBasildi = true;
#else
        if (Input.GetKeyDown(KeyCode.E))
            eBasildi = true;
#endif

        if (playerInRange && eBasildi && !minigameAktif && Time.frameCount != sonBitisFrame)
        {
            KazmaBaslat();
            onInteract?.Invoke();
        }

        UpdateFade();
    }

    public void KazmaBaslat()
    {
        minigameAktif = true;
        if (kazmaCoroutine != null)
        {
            StopCoroutine(kazmaCoroutine);
            kazmaCoroutine = null;
        }

        if (toolObjesi != null)
        {
            if (toolSprite != null)
            {
                SpriteRenderer toolSr = toolObjesi.GetComponent<SpriteRenderer>();
                if (toolSr != null)
                    toolSr.sprite = toolSprite;
            }
            toolObjesi.SetActive(true);
        }

        Animator anim = PlayerAnimatorGetir();
        if (anim != null)
        {
            if (!string.IsNullOrEmpty(kazmaParametresi))
            {
                if (triggerOlarakCalistir)
                    anim.SetTrigger(kazmaParametresi);
                else
                    anim.SetBool(kazmaParametresi, true);
            }

            if (kazmaAnimasyonu != null)
                anim.Play(kazmaAnimasyonu.name);
        }

        // Minigame bitince durdurulacaksa sabit süreyle kapatma; aksi halde süre bitince kapat
        if (!minigameBitinceDurdur)
        {
            float sure = kazmaAnimasyonu != null && kazmaSuresi <= 0f
                ? kazmaAnimasyonu.length
                : kazmaSuresi;

            kazmaCoroutine = StartCoroutine(KazmaBitirRoutine(anim, sure));
        }
    }

    public void KazmaBitir() // EKLENDİ: Minigame bittiğinde dışarıdan çağrılır
    {
        minigameAktif = false;
        sonBitisFrame = Time.frameCount;
        if (kazmaCoroutine != null)
        {
            StopCoroutine(kazmaCoroutine);
            kazmaCoroutine = null;
        }

        Animator anim = PlayerAnimatorGetir();
        if (!triggerOlarakCalistir && anim != null && !string.IsNullOrEmpty(kazmaParametresi))
            anim.SetBool(kazmaParametresi, false);

        if (toolObjesi != null)
            toolObjesi.SetActive(false);
    }

    private IEnumerator KazmaBitirRoutine(Animator anim, float sure)
    {
        yield return new WaitForSeconds(Mathf.Max(0f, sure));

        if (!triggerOlarakCalistir && anim != null && !string.IsNullOrEmpty(kazmaParametresi))
            anim.SetBool(kazmaParametresi, false);

        if (toolObjesi != null)
            toolObjesi.SetActive(false);
        minigameAktif = false;
        kazmaCoroutine = null;
    }

    private Animator PlayerAnimatorGetir()
    {
        if (cachedPlayerAnimator != null)
            return cachedPlayerAnimator;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            cachedPlayerAnimator = player.GetComponent<Animator>();
            if (cachedPlayerAnimator == null)
                cachedPlayerAnimator = player.GetComponentInChildren<Animator>();
        }

        return cachedPlayerAnimator;
    }

    private void UpdateFade()
    {
        if (promptText_TMP == null || Mathf.Approximately(currentAlpha, targetAlpha)) return;

        float duration = targetAlpha > currentAlpha ? fadeInDuration : fadeOutDuration;
        float speed = duration > 0f ? 1f / duration : float.MaxValue;

        currentAlpha = Mathf.MoveTowards(currentAlpha, targetAlpha, speed * Time.deltaTime);
        ApplyAlpha();
    }

    private void ApplyAlpha()
    {
        Color c = textColor;
        c.a = textColor.a * currentAlpha;
        promptText_TMP.color = c;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        targetAlpha = 1f;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        targetAlpha = 0f;
    }
}