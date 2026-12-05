using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Reflection;

public class OrePickup : MonoBehaviour
{
    [Header("Envanter Ayarları")]
    public int maxCapacity = 3;
    public List<OreRarity> collectedOres = new List<OreRarity>();

    [Header("Mental Çöküşü")]
    public int breakdownAtOreCount = 3;   // Bu kadar maden toplanınca çöküş başlar

    [Header("UI Bağlantıları")]
    public TextMeshProUGUI statusText;    
    public TextMeshProUGUI inventoryText; 

    private bool nearOre = false;
    private GameObject currentOreObj;     
    private MonoBehaviour heroMovementScript;
    private PlayerMental mental;

    void Start()
    {
        mental = GetComponent<PlayerMental>();
        // Hero Movement scriptini bileşen olarak alıyoruz
        Component movementComp = GetComponent("HeroMovement");
        if (movementComp != null)
        {
            heroMovementScript = movementComp as MonoBehaviour;
        }

        UpdateUI();
    }

    void Update()
    {
        if (nearOre && currentOreObj != null && Input.GetKeyDown(KeyCode.E))
        {
            if (collectedOres.Count < maxCapacity)
            {
                PickUpOre();
            }
            else if (statusText != null)
            {
                statusText.text = "Çanta Dolu!";
            }
        }
    }

    void PickUpOre()
    {
        OreData oreData = currentOreObj.GetComponent<OreData>();
        OreRarity rarity = (oreData != null) ? oreData.rarity : OreRarity.Normal;

        collectedOres.Add(rarity);

        // Hero Movement scriptindeki oreCount değerini yansıma ile güvenle güncelliyoruz
        UpdateHeroOreCount(collectedOres.Count);

        Destroy(currentOreObj);
        nearOre = false;
        currentOreObj = null;

        UpdateUI();

        // 3. maden: mental çöküşü (sadece bir kez çalışır)
        if (mental != null && collectedOres.Count >= breakdownAtOreCount)
            mental.TriggerBreakdown();
    }

    void UpdateHeroOreCount(int count)
    {
        if (heroMovementScript != null)
        {
            FieldInfo field = heroMovementScript.GetType().GetField("oreCount");
            if (field != null)
            {
                field.SetValue(heroMovementScript, count);
            }
        }
    }

    void UpdateUI()
    {
        if (inventoryText != null)
        {
            if (collectedOres.Count == 0)
            {
                inventoryText.text = $"Çanta: Boş (0/{maxCapacity})";
            }
            else
            {
                string items = "Çanta: ";
                foreach (var ore in collectedOres)
                {
                    items += $"[{ore}] ";
                }
                inventoryText.text = $"{items}({collectedOres.Count}/{maxCapacity})";
            }
        }

        if (statusText != null)
        {
            if (nearOre && currentOreObj != null)
            {
                statusText.text = (collectedOres.Count >= maxCapacity) ? "Çanta Dolu!" : "[E] Madeni Al";
            }
            else
            {
                statusText.text = "";
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Maden"))
        {
            nearOre = true;
            currentOreObj = collision.gameObject;
            UpdateUI();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Maden"))
        {
            nearOre = false;
            currentOreObj = null;
            UpdateUI();
        }
    }
}