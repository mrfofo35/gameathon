using UnityEngine;
using TMPro;

public class MiningMinigame : MonoBehaviour
{
    [Header("UI Referansları")]
    public GameObject minigamePanel;
    public TextMeshProUGUI keyText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI statusText;

    [Header("Envanter ve Skor Ayarları")]
    public int maxCapacity = 3;
    private int currentOresScore = 0; // Çantadaki madenlerin toplam puan değeri
    private int currentOreCount = 0;   // Çantadaki toplam maden adedi
    private int totalDeliveredScore = 0;

    [Header("Upgrade Maliyetleri")]
    public int speedUpgradeCost = 5;

    private bool nearMaden = false;
    private bool nearTeslimat = false;
    private bool isPlayingMinigame = false;

    private OreData activeOre; // Şu an kazılmakta olan maden

    private string[] keys = { "W", "A", "S", "D" };
    private string currentKey = "";
    private float gameTimer = 3f;
    private int requiredSuccess = 3;
    private int currentSuccess = 0;

    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        if (minigamePanel != null) minigamePanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (!isPlayingMinigame)
        {
            if (nearMaden && currentOreCount < maxCapacity && Input.GetKeyDown(KeyCode.E) && activeOre != null)
            {
                StartMinigame(activeOre);
            }
            else if (nearTeslimat && currentOreCount > 0 && Input.GetKeyDown(KeyCode.E))
            {
                DeliverMaden();
            }
            else if (nearTeslimat && Input.GetKeyDown(KeyCode.Alpha1))
            {
                BuySpeedUpgrade();
            }
        }
        else
        {
            gameTimer -= Time.deltaTime;
            if (timerText != null) timerText.text = gameTimer.ToString("F1");

            if (Input.GetKeyDown(KeyCode.W) && currentKey == "W") SuccessKey();
            else if (Input.GetKeyDown(KeyCode.A) && currentKey == "A") SuccessKey();
            else if (Input.GetKeyDown(KeyCode.S) && currentKey == "S") SuccessKey();
            else if (Input.GetKeyDown(KeyCode.D) && currentKey == "D") SuccessKey();

            if (gameTimer <= 0f)
            {
                FailMinigame();
            }
        }
    }

    void StartMinigame(OreData ore)
    {
        isPlayingMinigame = true;
        currentSuccess = 0;
        gameTimer = ore.timeLimit;
        requiredSuccess = ore.requiredSuccess;

        if (minigamePanel != null) minigamePanel.SetActive(true);
        SetNewRandomKey();
    }

    void SetNewRandomKey()
    {
        int randIndex = Random.Range(0, keys.Length);
        currentKey = keys[randIndex];
        if (keyText != null) keyText.text = currentKey;
    }

    void SuccessKey()
    {
        currentSuccess++;
        if (currentSuccess >= requiredSuccess)
        {
            currentOreCount++;
            if (activeOre != null)
                currentOresScore += activeOre.scoreValue;

            isPlayingMinigame = false;
            if (minigamePanel != null) minigamePanel.SetActive(false);
            
            if (playerMovement != null)
                playerMovement.SetOreCount(currentOreCount);

            UpdateUI();
        }
        else
        {
            if (activeOre != null) gameTimer = activeOre.timeLimit;
            SetNewRandomKey();
        }
    }

    void FailMinigame()
    {
        isPlayingMinigame = false;
        if (minigamePanel != null) minigamePanel.SetActive(false);
        if (statusText != null) statusText.text = "Kazı Başarısız! [E] ile tekrar dene.";
    }

    void DeliverMaden()
    {
        totalDeliveredScore += currentOresScore;
        currentOreCount = 0;
        currentOresScore = 0;

        if (playerMovement != null)
            playerMovement.SetOreCount(0);

        UpdateUI();
    }

    void BuySpeedUpgrade()
    {
        if (totalDeliveredScore >= speedUpgradeCost)
        {
            totalDeliveredScore -= speedUpgradeCost;
            if (playerMovement != null) playerMovement.baseSpeed += 1.5f;
            if (statusText != null) statusText.text = "Hız Yükseltildi! ⚡";
            UpdateUI();
        }
        else
        {
            if (statusText != null) statusText.text = $"Yetersiz Skor! Gerekli: {speedUpgradeCost}";
        }
    }

    void UpdateUI()
    {
        if (statusText == null) return;

        if (nearMaden && activeOre != null)
        {
            if (currentOreCount >= maxCapacity)
                statusText.text = "Çanta Dolu! Gemiye götür.";
            else
                statusText.text = $"{activeOre.rarity} Maden çıkar: [E] (Değer: {activeOre.scoreValue} Puan)";
        }
        else if (nearTeslimat)
        {
            statusText.text = $"Skor: {totalDeliveredScore} | Çantadaki Maden Değeri: {currentOresScore}\n[E] Madenleri Bırak | [1] Hız Artır ({speedUpgradeCost} Skor)";
        }
        else
        {
            statusText.text = $"Skor: {totalDeliveredScore} | Çanta: {currentOreCount}/{maxCapacity}";
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Maden"))
        {
            nearMaden = true;
            activeOre = collision.GetComponent<OreData>();
            UpdateUI();
        }
        else if (collision.CompareTag("Teslimat"))
        {
            nearTeslimat = true;
            UpdateUI();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Maden"))
        {
            nearMaden = false;
            activeOre = null;
            UpdateUI();
        }
        else if (collision.CompareTag("Teslimat"))
        {
            nearTeslimat = false;
            UpdateUI();
        }
    }
}