using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class MiniGameInteract : MonoBehaviour
{
    [Header("Yazı Ayarları")]
    [SerializeField] private string promptText = "Etkileşim için E";
    [SerializeField] private Color textColor = Color.white;
    [SerializeField] private float textSize = 4f;
    [Tooltip("Objenin merkezinden dünya biriminde ne kadar yukarıda dursun")]
    [SerializeField] private float heightOffset = 1.5f;
    [SerializeField] private int sortingOrder = 100;

    [Header("Fade Ayarları")]
    [SerializeField] private float fadeInDuration = 0.6f;
    [SerializeField] private float fadeOutDuration = 0.3f;

    [Header("Ayarlar")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Etkileşim")]
    [Tooltip("Şimdilik boş. Sonra minigame'i buraya bağlarsın.")]
    public UnityEvent onInteract;

    private TextMeshPro promptText_TMP;
    private float currentAlpha;
    private float targetAlpha;
    private bool playerInRange;

    private void Start()
    {
        CreatePrompt();
    }

    private void CreatePrompt()
    {
        GameObject promptObject = new GameObject("InteractPrompt");
        promptObject.transform.SetParent(transform, false);

        // Dünya pozisyonunu ayarla (parent scale'inden etkilenmesin)
        promptObject.transform.position = transform.position + Vector3.up * heightOffset;

        // Parent scale'ini ters orantıyla iptal et, yazı normal boyutta kalsın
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

        // Başta tamamen saydam
        currentAlpha = 0f;
        targetAlpha = 0f;
        ApplyAlpha();
    }

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            onInteract?.Invoke();
        }

        UpdateFade();
    }

    private void UpdateFade()
    {
        if (promptText_TMP == null || Mathf.Approximately(currentAlpha, targetAlpha)) return;

        float duration = targetAlpha > currentAlpha ? fadeInDuration : fadeOutDuration;
        float speed = duration > 0f ? 1f / duration : float.MaxValue;

        // Mevcut alfadan devam eder, ileri geri girişte titreme olmaz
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