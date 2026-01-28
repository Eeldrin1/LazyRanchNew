using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    [Header("UI Baglantýlarý")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI priceText; // buttonun içindeki yazý
    [SerializeField] private TextMeshProUGUI countText; // "x5" gibi sahip olunan sayý
    [SerializeField] private Button buyButton;


    //bu satýr hangi hayvana ait
    private AnimalData _data;
    private PlayerState _playerState;
    private AnimalState _animalState;

    //bu fonksiyonu gamemanager cagýrýp kutuyu dolduracak
    public void Initialize(AnimalData data, PlayerState playerState)
    {
        _data = data;
        _playerState = playerState;

        //GameManager'da kendi durumumu bir kere sorup öðreniyorum
        // artýk her yenilemede tekrar sormama gerek yok
        if(GameManager.Instance != null)
        {
            _animalState = GameManager.Instance.GetAnimalState(_data.Id);
        }

        //görselleri ayarla
        if (iconImage != null) iconImage.sprite = data.Icon;
        if (nameText != null) nameText.text = data.DisplayName;

        //buttona týklayýnca satýn alma iþlemini yap
        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyClicked);
        }
        else
        {
            Debug.LogError($"[ShopItem] buyButton is NULL on prefab: {gameObject.name}");
        }


        //ilk ekraný çiz
        RefreshUI();
    }

    //her karede veya olayda burasý çalýþýp metinleri güncelleyecek
    public void RefreshUI()
    {
        //veri eksikse iþlem yapma
        if (_data == null || _playerState == null || _animalState == null) return;

        int owned = _animalState.countOwned;
        double money = _playerState.money;
        var mode = GameManager.Instance.CurrentBuyMode; // modu ögreniyoruz

        //2. mode göre kaç tane alacagýmýzý hesapla
        int amountToBuy = 0;

        switch (mode)
        {
            case BuyMode.X1: amountToBuy = 1; break;
            case BuyMode.X10: amountToBuy = 10; break;
            case BuyMode.MAX: amountToBuy = _data.GetMaxAffordable(money, owned); break;
        }

        //3.fiyatý hesapla
        double currentCost = 0;
        if (amountToBuy > 0)
        {
            currentCost = _data.GetBulkCost(owned, amountToBuy);
        }

        //UI GÜNCELLEME

        //1. sahip olunan miktar
        if (countText != null) countText.text = "Owned: " + owned;

        //2. fiyat ve buton durumu
        if (mode == BuyMode.MAX && amountToBuy == 0)
        {
            //para hiç yetmiyorsa
            if(priceText != null) priceText.text = "Can't Afford";
            if(buyButton != null) buyButton.interactable = false;
        }
        else
        {
            //Normal durum
            if(priceText != null) 
                // Örn: "Buy 10\n 500 Gold"
                priceText.text = $"Buy {amountToBuy}\n<color=#FFD700>{currentCost:N0}</color>";


            if(buyButton != null) 
                //para yetiyor mu kontrolü
                buyButton.interactable = (money >= currentCost);
        }
    }

    void OnBuyClicked()
    {
        //gamemanager'daki fonk. çaðýr (artýk hesap yapmasýna gerek yok, biz yaptýk)
        if(GameManager.Instance != null)
        {
            GameManager.Instance.BuyAnimal(_data.Id);
        }
    }

}

