using UnityEngine;
using TMPro;
using System.Collections.Generic;

// Satın alma modlarını tanımlıyoruz (Seçenekler)
public enum BuyMode
{
    X1,
    X10,
    MAX
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("System References")]
    [SerializeField] private GameDatabase gameDatabase; // Tüm verilerin olduğu dosya kütüphanemiz
    [SerializeField] private ProductionSystem productionSystem; // Para hesaplayan motorumuz

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI coinText; // Ekrandaki para yazısı
    [SerializeField] private TextMeshProUGUI buyModeText; // Ekranda "x1" yazan butonun yazısı
    [SerializeField] private TMP_Text passiveRateText; // Ekranda pasif gelir yazısı
    [SerializeField] private OfflineEarningsPopup offlinePopup; // Offline kazanç popup'ı

    [Header("Shop UI")]
    [SerializeField] private Transform shopContent; // Listenin content objesi (Kutuların dizileceği yer)
    [SerializeField] private GameObject shopItemPrefab; // ShopItem prefab (Kalıbımız)
    [SerializeField] private float shopRefreshInterval = 1f;

    // Oluşturulan dükkan satırlarını burada tutalım ki güncelleyebilelim
    private readonly List<ShopItem> shopItemList = new List<ShopItem>();

    // ID'den direkt hayvan durumuna erişim için sözlük
    private Dictionary<string, AnimalState> animalStateById = new Dictionary<string, AnimalState>();

    // Şuanki modumuz (Varsayılan x1)
    public BuyMode CurrentBuyMode { get; private set; } = BuyMode.X1;

    // Oyuncunun hafıza defteri (Save edilecek kısım burası)
    private PlayerState playerState;

    // Hayvan sayısı değiştiğinde haber vermek için event (AreaManager dinleyecek)
    public System.Action<string> OnAnimalCountChanged;

    // Shop refresh heartbeat (hafif)
    private float shopRefreshTimer = 0f;
    private double lastMoneyForShopRefresh = -1;

    private const double OFFLINE_CAP_SECONDS = 12 * 60 * 60; // 12 saat



    private void Awake()
    {
        // Singleton yapısı (Tek patron)
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        // Oyun durumunu kur (Load varsa yükle)
        InitializeGame();

        // Production system'i başlat
        // Pasif gelir marketi yormasın diye AddMoneyPassive veriyoruz.
        if (productionSystem != null)
        {
            productionSystem.Init(playerState, AddMoneyPassive);
        }

        // UI
        UpdateBuyModeUI();
        UpdateCoinDisplayOnly();
        RefreshShopUI();
    }

    private void Start()
    {
        ApplyLoadedStateToManagers();
    }


    private void Update()
    {
        if (playerState == null) return;

        shopRefreshTimer += Time.deltaTime;
        if (shopRefreshTimer < shopRefreshInterval) return;

        shopRefreshTimer = 0f;

        // Para değişmediyse hiç dokunma
        if (playerState.money == lastMoneyForShopRefresh) return;

        lastMoneyForShopRefresh = playerState.money;
        RefreshShopUI();
    }

    // --- SAVE/LOAD HOOKS ---
    private void OnApplicationPause(bool pause)
    {
        if (pause) SaveGame();
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }

    void ApplyLoadedStateToManagers()
    {
        if (playerState == null) return;

        // Upgrades uygula
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.ImportFromState(playerState);

        // Inventory uygula
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.ImportFromState(playerState.inventory, playerState.currentCapacity);

        // Pasif gelir cache’i güncel olsun
        if (productionSystem != null)
            productionSystem.RecalculateIncome();

        UpdateCoinDisplayOnly();
        RefreshShopUI();
        ApplyOfflineEarnings();
    }



    public void SaveGame()
    {
        if (playerState == null) return;

        // ✅ inventory -> state
        if (InventoryManager.Instance != null)
            playerState.inventory = InventoryManager.Instance.ExportToState();

        // ✅ upgrades -> state
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.ExportToState(playerState);

        // Offline kazanç için çıkış zamanı
        playerState.lastUtcTicks = System.DateTime.UtcNow.Ticks;
        SaveSystem.Save(playerState);
    }



    // --- INIT ---
    void InitializeGame()
    {
        // 1) DB hazırla
        if (gameDatabase != null)
        {
            gameDatabase.BuildCache();
        }

        // 2) Load dene
        playerState = SaveSystem.Load();

        // 3) Save yoksa yeni oyun
        if (playerState == null)
        {
            playerState = new PlayerState
            {
                money = 0,
                animals = new List<AnimalState>(),
                unlockedAreas = new List<string>()
            };
        }
        else
        {
            // null güvenliği
            playerState.animals ??= new List<AnimalState>();
            playerState.unlockedAreas ??= new List<string>();
        }

        // 4) DB'de olup save'de olmayan hayvanları ekle (ileride yeni hayvan eklersen kırılmasın)
        EnsureAllAnimalsExistInState();

        // 5) Dictionary cache rebuild (ShopItem hızlı erişsin)
        RebuildAnimalCache();

        // 6) Shop UI oluştur
        CreateShopUI();

        // 7) İlk shop refresh için baseline
        lastMoneyForShopRefresh = playerState.money;
        shopRefreshTimer = 0f;
    }

    void EnsureAllAnimalsExistInState()
    {
        if (gameDatabase == null) return;

        // Save'deki hayvanları set olarak topla
        var existing = new HashSet<string>();
        for (int i = 0; i < playerState.animals.Count; i++)
        {
            var st = playerState.animals[i];
            if (st != null && !string.IsNullOrWhiteSpace(st.animalId))
                existing.Add(st.animalId);
        }

        int animalCount = gameDatabase.Animals.Count;

        // Kapasiteyi ayarla (performans)
        if (playerState.animals.Capacity < animalCount)
            playerState.animals.Capacity = animalCount;

        for (int i = 0; i < animalCount; i++)
        {
            var animalData = gameDatabase.Animals[i];
            if (animalData == null) continue;

            if (existing.Contains(animalData.Id)) continue;

            playerState.animals.Add(new AnimalState
            {
                animalId = animalData.Id,
                countOwned = 0,
                level = 1
            });
        }
    }

    void RebuildAnimalCache()
    {
        int count = playerState.animals.Count;
        animalStateById = new Dictionary<string, AnimalState>(count);

        for (int i = 0; i < count; i++)
        {
            var st = playerState.animals[i];
            if (st == null || string.IsNullOrWhiteSpace(st.animalId)) continue;

            animalStateById[st.animalId] = st;
        }
    }

    public AnimalState GetAnimalState(string animalId)
    {
        if (animalStateById != null && animalStateById.TryGetValue(animalId, out var state))
            return state;
        return null;
    }

    // --- PARA YÖNETİMİ (OPTİMİZE) ---

    // PASİF GELİR: Tavuklar, otomatik üretim vs. (Market refresh yok)
    public void AddMoneyPassive(double amount)
    {
        if (playerState == null) return;

        playerState.money += amount;
        UpdateCoinDisplayOnly();
        // Save yok (pasif tick her an yazmasın)
    }

    // AKTİF GELİR: Tıklama, Kamyon Satışı vs. (Market refresh var)
    public void AddMoneyActive(double amount)
    {
        if (playerState == null) return;

        playerState.money += amount;
        UpdateCoinDisplayOnly();
        RefreshShopUI();

        // active değişimde Update tarafı boşuna tekrar refresh etmesin
        lastMoneyForShopRefresh = playerState.money;
        shopRefreshTimer = 0f;

        // Aktif etkileşim sonrası kaydet (disk spam olmasın diye çok sık olmayan aksiyonlar)
        SaveGame();
    }

    // Bu fonksiyonu "x1" butonuna bağlayacağız.
    public void ToggleBuyMode()
    {
        switch (CurrentBuyMode)
        {
            case BuyMode.X1: CurrentBuyMode = BuyMode.X10; break;
            case BuyMode.X10: CurrentBuyMode = BuyMode.MAX; break;
            case BuyMode.MAX: CurrentBuyMode = BuyMode.X1; break;
        }
        UpdateBuyModeUI();
        RefreshShopUI();
    }

    // Satın Alma Sistemi
    public void BuyAnimal(string animalId)
    {
        if (playerState == null || gameDatabase == null) return;

        if (animalStateById.TryGetValue(animalId, out var animalState))
        {
            var animalData = gameDatabase.GetAnimal(animalId);
            if (animalData == null) return;

            // Kaç tane alacağız?
            int amountToBuy = 0;

            switch (CurrentBuyMode)
            {
                case BuyMode.X1: amountToBuy = 1; break;
                case BuyMode.X10: amountToBuy = 10; break;
                case BuyMode.MAX:
                    amountToBuy = animalData.GetMaxAffordable(playerState.money, animalState.countOwned);
                    break;
            }

            if (amountToBuy <= 0) return;

            double totalCost = animalData.GetBulkCost(animalState.countOwned, amountToBuy);

            if (playerState.money >= totalCost)
            {
                playerState.money -= totalCost;
                animalState.countOwned += amountToBuy;

                OnAnimalCountChanged?.Invoke(animalId);

                if (productionSystem != null)
                    productionSystem.RecalculateIncome();

                UpdateCoinDisplayOnly();
                RefreshShopUI();

                // Satın alma sonrası kaydet
                SaveGame();

                Debug.Log($"{amountToBuy} adet {animalId} alındı! Mod: {CurrentBuyMode}");
            }
            else
            {
                Debug.Log("Para yetersiz!");
            }
        }
    }

    // Tıklama butonu (Active Gelir kullanır)
    public void ClickButton()
    {
        AddMoneyActive(10);
    }

    // Kamyon satış vb. için (Active Gelir kullanır)
    public void AddCoin(int amount)
    {
        AddMoneyActive(amount);
    }

    public void SpendCoin(int amount)
    {
        if (playerState == null) return;

        if (playerState.money >= amount)
        {
            playerState.money -= amount;
            UpdateCoinDisplayOnly();
            RefreshShopUI();

            // Harcama sonrası kaydet
            SaveGame();
        }
    }

    // --- UI ---
    private void UpdateCoinDisplayOnly()
    {
        if (coinText != null && playerState != null)
        {
            coinText.text = "Coins: " + System.Math.Floor(playerState.money).ToString("N0");

            if (passiveRateText != null && productionSystem != null)
            {
                double rate = productionSystem.CalculateTotalIncomePerSec();
                passiveRateText.text = "+" + rate.ToString("N2") + " /sn";
            }

        }
    }

    public void RefreshShopUI()
    {
        for (int i = 0; i < shopItemList.Count; i++)
        {
            if (shopItemList[i] != null)
                shopItemList[i].RefreshUI();
        }
    }

    public void UpdateBuyModeUI()
    {
        if (buyModeText != null)
            buyModeText.text = "Buy: " + CurrentBuyMode.ToString();
    }

    // Getters
    public PlayerState GetPlayerState() => playerState;
    public GameDatabase GetGameDatabase() => gameDatabase;

    void CreateShopUI()
    {
        foreach (Transform child in shopContent) Destroy(child.gameObject);
        shopItemList.Clear();

        if (gameDatabase == null || shopItemPrefab == null) return;

        // shop satır sayısı kadar capacity aç (küçük optimize)
        int count = gameDatabase.Animals.Count;
        if (shopItemList.Capacity < count) shopItemList.Capacity = count;

        foreach (var animal in gameDatabase.Animals)
        {
            GameObject newItemObj = Instantiate(shopItemPrefab, shopContent);
            ShopItem itemScript = newItemObj.GetComponent<ShopItem>();

            if (itemScript != null)
            {
                itemScript.Initialize(animal, playerState);
                shopItemList.Add(itemScript);
            }
        }
    }

    private void ApplyOfflineEarnings()
    {
        if (playerState == null) return;

        // 1) Claim edilmemiş offline kazanç varsa, süreyi üstüne ekleyerek büyüt (12 saat total cap ile)
        if (playerState.pendingOfflineEarnings > 0)
        {
            if (productionSystem != null)
            {
                long last = playerState.lastUtcTicks;
                if (last > 0)
                {
                    long now = System.DateTime.UtcNow.Ticks;
                    long diff = now - last;

                    if (diff > 0)
                    {
                        double addSeconds = diff / (double)System.TimeSpan.TicksPerSecond;

                        // Toplam pending süre 12 saati geçmesin
                        double remaining = OFFLINE_CAP_SECONDS - playerState.pendingOfflineSeconds;
                        if (remaining < 0) remaining = 0;

                        if (addSeconds > remaining) addSeconds = remaining;

                        if (addSeconds > 0)
                        {
                            double perSec = productionSystem.CalculateTotalIncomePerSec();
                            if (perSec > 0)
                            {
                                double addEarned = perSec * addSeconds;
                                if (addEarned > 0)
                                {
                                    playerState.pendingOfflineEarnings += addEarned;
                                    playerState.pendingOfflineSeconds += addSeconds;
                                }
                            }
                        }
                    }
                }
            }

            if (offlinePopup != null)
                offlinePopup.Show(playerState.pendingOfflineEarnings, playerState.pendingOfflineSeconds);

            return;
        }

        // 2) Pending yoksa: lastUtcTicks'ten bugüne kadar hesapla ve pending oluştur
        long lastTicks = playerState.lastUtcTicks;
        if (lastTicks <= 0)
        {
            // İlk giriş: referans zamanı kur
            playerState.lastUtcTicks = System.DateTime.UtcNow.Ticks;
            return;
        }

        long nowTicks = System.DateTime.UtcNow.Ticks;
        long diffTicks = nowTicks - lastTicks;
        if (diffTicks <= 0) return;

        if (productionSystem == null) return;

        double seconds = diffTicks / (double)System.TimeSpan.TicksPerSecond;

        // 12 saat cap
        if (seconds > OFFLINE_CAP_SECONDS) seconds = OFFLINE_CAP_SECONDS;

        double perSecNow = productionSystem.CalculateTotalIncomePerSec();
        if (perSecNow <= 0) return;

        double earned = perSecNow * seconds;
        if (earned <= 0) return;

        playerState.pendingOfflineEarnings = earned;
        playerState.pendingOfflineSeconds = seconds;

        if (offlinePopup != null)
            offlinePopup.Show(earned, seconds);
        else
            AddMoneyPassive(earned); // popup yoksa boşa gitmesin (nadiren)
    }


    public void ResetSave()
    {
        Debug.Log("[SAVE] Resetleniyor...");

        SaveSystem.Delete();

        // Sahneyi baştan yükle
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

}
