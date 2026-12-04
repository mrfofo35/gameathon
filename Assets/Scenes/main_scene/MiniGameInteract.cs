using UnityEngine;
using UnityEngine.Events;
using TMPro;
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

    [Header("Etkileşim")]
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

        if (playerInRange && eBasildi)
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