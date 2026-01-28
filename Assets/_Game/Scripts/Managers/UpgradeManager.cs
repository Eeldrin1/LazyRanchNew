using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance;

    [Header("Yükseltme 1: Üretim Hızı")]
    public int productionLevel = 1;
    public int maxProductionLevel = 10; //maksimum seviye
    public int productionUpgradeCost = 50; //ilk seviye ücreti
    public float currentProductionTime = 10f; //başlangıc süresi (saniye)

    [Header("Yükseltme 2: Depo Kapasitesi")]
    public int storageLevel = 1;
    public int maxStorageLevel = 15; //maksimum seviye
    public int storageUpgradeCost = 100;
    public int currentCapacity = 50; //başlangıç kapasitesi

    [Header("UI Referansları (Butonlardaki Yazılar)")]
    [SerializeField] private TextMeshProUGUI productionCostText;
    [SerializeField] private TextMeshProUGUI storageCostText;

    [Header("İstatistik UI (Bilgi Yazıları)")]
    [SerializeField] private TextMeshProUGUI productionStatsText; //örn "Level 2 - 9s"
    [SerializeField] private TextMeshProUGUI storageStatsText; //örn "Level 3 - 150 Kapasite"


    private readonly List<ChickenProduction> chickens = new List<ChickenProduction>();



    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    // --- LİSTE YÖNETİMİ (KAYIT SİSTEMİ) ---

    //Tavugun dogunca buraya haber versir: "ben geldim listeye ekle"
    public void RegisterChicken(ChickenProduction c)
    {
        if (c != null && !chickens.Contains(c))
        {
            chickens.Add(c);
            // ✅ Yeni doğan tavuk da mevcut upgrade hızını alsın
            c.UpdateProductionSpeed(currentProductionTime);
        }
    }


    // Tavuk ölünce/havuza gidince: "Ben gidiyorum, beni sil"
    public void UnregisterChicken(ChickenProduction c)
    {
        if(c != null)
        {
            chickens.Remove(c);
        }
    }

    // --- BUTON FONKSİYONLARI ---

    // 1. BUTON: Hız Yükseltme (BuyProductionUpgrade)
    public void BuyProductionUpgrade()
    {
        // Maksimum seviye kontrolü
        if (productionLevel >= maxProductionLevel) return;

        // Para kontrolü
        if (GameManager.Instance.GetPlayerState().money >= productionUpgradeCost)
        {
            // Parayı harca
            GameManager.Instance.SpendCoin(productionUpgradeCost);

            // Leveli ve Maliyeti artır
            productionLevel++;
            productionUpgradeCost = Mathf.RoundToInt(productionUpgradeCost * 1.5f);

            // Üretim süresini %10 kısalt (Örnek mantık)
            currentProductionTime *= 0.9f;

            // Sahnedeki MEVCUT tavukları güncelle (Listeden çekerek - HIZLI)
            for (int i = 0; i < chickens.Count; i++)
            {
                if (chickens[i] != null)
                    chickens[i].UpdateProductionSpeed(currentProductionTime);
            }

            UpdateUI();
            Debug.Log("Hız Yükseltildi! Yeni Süre: " + currentProductionTime);
        }
        else
        {
            Debug.Log("Yetersiz Bakiye (Hız)!");
        }
    }

    // 2. BUTON: Depo Yükseltme (UpgradeStorage)
    public void UpgradeStorage()
    {
        if (storageLevel >= maxStorageLevel) return;

        if (GameManager.Instance.GetPlayerState().money >= storageUpgradeCost)
        {
            GameManager.Instance.SpendCoin(storageUpgradeCost);

            storageLevel++;
            storageUpgradeCost = Mathf.RoundToInt(storageUpgradeCost * 1.5f);

            // Kapasiteyi artır
            currentCapacity += 50;
            InventoryManager.Instance.maxCapacity = currentCapacity;

            UpdateUI();
            Debug.Log("Depo Büyütüldü! Yeni Kapasite: " + currentCapacity);
        }
        else
        {
            Debug.Log("Yetersiz Bakiye (Depo)!");
        }
    }


    public void ExportToState(PlayerState state)
    {
        state.productionLevel = productionLevel;
        state.currentProductionTime = currentProductionTime;
        state.productionUpgradeCost = productionUpgradeCost;

        state.storageLevel = storageLevel;
        state.currentCapacity = currentCapacity;
        state.storageUpgradeCost = storageUpgradeCost;
    }

    public void ImportFromState(PlayerState state)
    {
        productionLevel = state.productionLevel;
        currentProductionTime = state.currentProductionTime;
        productionUpgradeCost = state.productionUpgradeCost;

        storageLevel = state.storageLevel;
        currentCapacity = state.currentCapacity;
        storageUpgradeCost = state.storageUpgradeCost;

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.maxCapacity = currentCapacity;

        // ✅ Load edilen üretim süresini mevcut tavuklara uygula (upgrade satın alma yok!)
        for (int i = 0; i < chickens.Count; i++)
        {
            if (chickens[i] != null)
                chickens[i].UpdateProductionSpeed(currentProductionTime);
        }

        UpdateUI();
    }







    // --- UI GÜNCELLEME ---

    public void UpdateUI()
    {
        // 1. Hız Butonu
        if (productionCostText != null)
        {
            if (productionLevel >= maxProductionLevel)
            {
                productionCostText.text = "MAX";
                productionCostText.color = Color.green;
            }
            else
            {
                productionCostText.text = "Speed Upgrade\n(" + productionUpgradeCost + " Coin)";
            }
        }

        // 2. Depo Butonu
        if (storageCostText != null)
        {
            if (storageLevel >= maxStorageLevel)
            {
                storageCostText.text = "MAX";
                storageCostText.color = Color.green;
            }
            else
            {
                storageCostText.text = "Storage Upgrade\n(" + storageUpgradeCost + " Coin)";
            }
        }

        // İstatistikler
        if (productionStatsText != null)
            productionStatsText.text = "Lvl " + productionLevel + " - " + currentProductionTime.ToString("F1") + "s";

        if (storageStatsText != null)
            storageStatsText.text = "Lvl " + storageLevel + " - " + currentCapacity + " Cap";
    }
}
