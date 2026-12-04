using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Player ("Magaralici") üzerinde durur.
/// MiniGameInteract tarafından StartMinigame() ile başlatılır.
/// </summary>
public class MiningMinigame : MonoBehaviour
{
    [Header("UI")]
    public GameObject minigamePanel;     // Canvas altındaki panel
    public TMP_Text sequenceText;        // W A S D dizisinin gösterileceği yazı
    public TMP_Text infoText;            // (Opsiyonel) bilgi/sonuç yazısı
    public Image timerBar;               // (Opsiyonel) Image Type = Filled

    [Header("QTE Ayarları")]
    public int sequenceLength = 5;
    public float timePerKey = 2f;        // Her tuş için süre
    public float resultDisplayTime = 0.6f;

    [Header("Karakter Kontrolü (Opsiyonel)")]
    public MonoBehaviour movementScript; // Minigame sırasında kapatılacak hareket scripti
    public Rigidbody2D playerRb;         // Hareketi durdurmak için

    [Header("Reflection Hedefi")]
    public MonoBehaviour statsScript;    // oreCount/weight değişkeninin bulunduğu script
    public string oreCountMemberName = "oreCount";
    public string weightMemberName = "weight";

    public bool IsActive { get; private set; }

    private static readonly KeyCode[] PossibleKeys =
        { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };

    private List<KeyCode> sequence = new List<KeyCode>();
    private int currentIndex;
    private float timer;

    private GameObject currentOre;
    private OreData currentOreData;

    private void Start()
    {
        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (playerRb == null) playerRb = GetComponent<Rigidbody2D>();
    }

    // ---------------------------------------------------------------
    // MiniGameInteract burayı çağırır
    // ---------------------------------------------------------------
    public void StartMinigame(GameObject oreObject, OreData oreData)
    {
        if (IsActive) return;

        currentOre = oreObject;
        currentOreData = oreData;

        sequence.Clear();
        for (int i = 0; i < sequenceLength; i++)
            sequence.Add(PossibleKeys[UnityEngine.Random.Range(0, PossibleKeys.Length)]);

        currentIndex = 0;
        timer = timePerKey;
        IsActive = true;

        if (movementScript != null) movementScript.enabled = false;
        if (playerRb != null) playerRb.linearVelocity = new Vector2(0f, playerRb.linearVelocity.y);

        if (minigamePanel != null) minigamePanel.SetActive(true);
        if (infoText != null) infoText.text = "Tuşlara sırayla bas!";
        RefreshSequenceUI();
    }

    private void Update()
    {
        if (!IsActive) return;

        // İptal
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            EndMinigame(false, "İptal edildi");
            return;
        }

        // Süre
        timer -= Time.deltaTime;
        if (timerBar != null) timerBar.fillAmount = Mathf.Clamp01(timer / timePerKey);

        if (timer <= 0f)
        {
            EndMinigame(false, "Süre doldu!");
            return;
        }

        // Tuş kontrolü (sadece W A S D dinlenir, E ile çakışma olmaz)
        foreach (KeyCode key in PossibleKeys)
        {
            if (!Input.GetKeyDown(key)) continue;

            if (key == sequence[currentIndex])
            {
                currentIndex++;
                timer = timePerKey;

                if (currentIndex >= sequence.Count)
                {
                    EndMinigame(true, "Maden toplandı!");
                    return;
                }
                RefreshSequenceUI();
            }
            else
            {
                // Yanlış tuş: diziyi baştan başlat
                currentIndex = 0;
                timer = timePerKey;
                if (infoText != null) infoText.text = "Yanlış tuş! Baştan başla.";
                RefreshSequenceUI();
            }
            break; // aynı karede tek tuş işle
        }
    }

    private void RefreshSequenceUI()
    {
        if (sequenceText == null) return;

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < sequence.Count; i++)
        {
            string k = sequence[i].ToString();
            if (i < currentIndex) sb.Append($"<color=#55FF55>{k}</color> ");
            else if (i == currentIndex) sb.Append($"<color=#FFD400><size=130%>{k}</size></color> ");
            else sb.Append($"<color=#AAAAAA>{k}</color> ");
        }
        sequenceText.text = sb.ToString();
    }

    private void EndMinigame(bool success, string message)
    {
        IsActive = false;
        if (infoText != null) infoText.text = message;

        if (success)
        {
            ApplyOreReward();
            if (currentOre != null) Destroy(currentOre);
        }

        // Sonuç yazısı kısa süre görünsün, sonra panel kapansın
        CancelInvoke(nameof(ClosePanel));
        Invoke(nameof(ClosePanel), resultDisplayTime);

        if (movementScript != null) movementScript.enabled = true;

        currentOre = null;
        currentOreData = null;
    }

    private void ClosePanel()
    {
        if (minigamePanel != null) minigamePanel.SetActive(false);
    }

    // ---------------------------------------------------------------
    // Reflection ile oreCount / ağırlık güncelleme
    // ---------------------------------------------------------------
    private void ApplyOreReward()
    {
        if (statsScript == null)
        {
            Debug.LogWarning("MiningMinigame: statsScript atanmadı, reflection atlandı.");
            return;
        }

        int oreAmount = currentOreData != null ? currentOreData.oreAmount : 1;
        float oreWeight = currentOreData != null ? currentOreData.weight : 0f;

        AddToMember(statsScript, oreCountMemberName, oreAmount);
        if (oreWeight != 0f) AddToMember(statsScript, weightMemberName, oreWeight);
    }

    private static void AddToMember(object target, string memberName, float amount)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        Type type = target.GetType();

        FieldInfo field = type.GetField(memberName, flags);
        if (field != null)
        {
            object current = field.GetValue(target);
            field.SetValue(target, Convert.ChangeType(Convert.ToSingle(current) + amount, field.FieldType));
            return;
        }

        PropertyInfo prop = type.GetProperty(memberName, flags);
        if (prop != null && prop.CanRead && prop.CanWrite)
        {
            object current = prop.GetValue(target);
            prop.SetValue(target, Convert.ChangeType(Convert.ToSingle(current) + amount, prop.PropertyType));
            return;
        }

        Debug.LogWarning($"MiningMinigame: '{memberName}' adlı alan/özellik {type.Name} içinde bulunamadı.");
    }
}