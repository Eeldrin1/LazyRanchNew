using System; //[Serializable] komutunu kullanmak için gerekli
using System.Collections.Generic; // Listeleri kullanmak için gerekli


//[Serializable] ETİKETİ ÇOK ÖNEMLİ!!!
//bu etiket unity'e der ki bu sınıfın içindeki verileri diske kaydedilebilir hale getir.
//bunu yapmazsak save sistemi çalışmaz ve ınpector'da bu verileri göremeyiz

[Serializable]
public class PlayerState
{
    //cebimizdeki para
    public double money;

    //satın aldıgımız hayvanların listesi
    //örn "chicken" -> 5 tane,
    public List<AnimalState> animals = new();

    //kilidi açılmamıs bölgelerin listesi 
    public List<string> unlockedAreas = new();

    //oyundan cıktıgımız zaman buraya kaydedecegiz (offline kazanc için)
    public long lastUtcTicks;

    // ✅ INVENTORY (kasadaki ürünler)
    public List<ProductStack> inventory = new(); // JsonUtility için Dictionary yerine List

    // ✅ UPGRADES
    public int productionLevel = 1;
    public float currentProductionTime = 10f;
    public int productionUpgradeCost = 50;

    public int storageLevel = 1;
    public int currentCapacity = 50;
    public int storageUpgradeCost = 100;

    public double pendingOfflineEarnings;
    public double pendingOfflineSeconds;
}

//bu da her bir hayvanın durumunu tutan küçük bir alt sınıf
[Serializable]
public class AnimalState
{
    public string animalId; //hangi hayvan?
    public int countOwned; //kaç tane var?
    public int level = 1; // seviyesi kaç?
}

[Serializable]
public class ProductStack
{
    public ProductType type;
    public int count;
}
