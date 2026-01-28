using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("UI Referansları")]
    [SerializeField] private TextMeshProUGUI storageText; // "5 / 50"

    [Header("Depo Ayarları")]
    public int maxCapacity = 50;

    // Depo: ürün -> adet
    private Dictionary<ProductType, int> productStocks = new Dictionary<ProductType, int>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Key'ler her zaman var kalsın (stabilite)
        productStocks[ProductType.Egg] = 0;
        productStocks[ProductType.Milk] = 0;
        productStocks[ProductType.Wool] = 0;
        // Wheat varsa şimdiden ekleyebilirsin:
        // productStocks[ProductType.Wheat] = 0;
    }

    private void Start()
    {
        UpdateUI();
    }

    public int GetTotalItemCount()
    {
        int total = 0;
        foreach (var v in productStocks.Values)
            total += v;
        return total;
    }

    public bool TryAddProduct(ProductType type, int amount)
    {
        if (amount <= 0) return true;

        if (GetTotalItemCount() + amount > maxCapacity)
            return false;

        if (productStocks.ContainsKey(type)) productStocks[type] += amount;
        else productStocks[type] = amount;

        UpdateUI();
        return true;
    }

    // Eski kodlarla uyum için kalsın
    public void AddProduct(ProductType type, int amount)
    {
        TryAddProduct(type, amount);
    }

    public int SellEverything()
    {
        int totalIncome = 0;

        foreach (var kv in productStocks)
        {
            int price = GetProductPrice(kv.Key);
            totalIncome += kv.Value * price;
        }

        // ✅ Clear yok, sadece sıfırla
        var keys = new List<ProductType>(productStocks.Keys);
        for (int i = 0; i < keys.Count; i++)
            productStocks[keys[i]] = 0;

        UpdateUI();
        return totalIncome;
    }

    int GetProductPrice(ProductType type)
    {
        switch (type)
        {
            case ProductType.Egg: return 15;
            case ProductType.Wool: return 150;
            case ProductType.Milk: return 1500;
            default: return 1;
        }
    }

    void UpdateUI()
    {
        if (storageText != null)
        {
            int current = GetTotalItemCount();
            storageText.text = current + " / " + maxCapacity;
        }
    }

    // --- SAVE / LOAD ---
    public List<ProductStack> ExportToState()
    {
        var list = new List<ProductStack>(productStocks.Count);
        foreach (var kv in productStocks)
            list.Add(new ProductStack { type = kv.Key, count = kv.Value });
        return list;
    }

    public void ImportFromState(List<ProductStack> stacks, int capacityFromSave)
    {
        maxCapacity = capacityFromSave;

        // ✅ Key'leri koru, sadece sıfırla
        var keys = new List<ProductType>(productStocks.Keys);
        for (int i = 0; i < keys.Count; i++)
            productStocks[keys[i]] = 0;

        // Save'den gelenleri uygula
        if (stacks != null)
        {
            for (int i = 0; i < stacks.Count; i++)
            {
                var s = stacks[i];
                productStocks[s.type] = Mathf.Max(0, s.count);
            }
        }

        UpdateUI();
    }
}
