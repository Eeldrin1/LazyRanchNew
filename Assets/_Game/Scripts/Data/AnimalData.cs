using UnityEngine;


[CreateAssetMenu(menuName = "Game/Animal Data", fileName = "AnimalData_")]
public class AnimalData : ScriptableObject
{
    [Header("Identify")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;

    [Header("Visuals")]
    [SerializeField] private Sprite icon;
    [SerializeField] private GameObject prefab;

    [Header("Economy")]
    [Min(0)][SerializeField] private double baseCost = 10;
    [Min(0)][SerializeField] private double baseIncomePerSec = 1;
    public bool includeInPassiveIncome = true;

    [Header("Passive Coin")]
    public double passiveIncomePerUnit = 0;

    [Tooltip("Her satýn alýmda fiyat ne kadar artacak? (1.15 = %15 zam)")]
    [SerializeField] private double costGrowth = 1.15;

    [Tooltip("Seviye atlayýnca gelir ne kadar artacak? (1.07 = %7 zam)")]
    [SerializeField] private double incomeGrowth = 1.07;



    //Dýþarýdan verilere ulaþmak için güvenli kapýlarýmýz
    public string Id => id;
    public string DisplayName => displayName;
    public Sprite Icon => icon;
    public GameObject Prefab => prefab;
    public double BaseCost => baseCost;
    public double BaseIncomePerSec => baseIncomePerSec;
    public double CostGrowth => costGrowth;
    public double IncomeGrowth => incomeGrowth;





    //TEMEL MATEMATÝK

    // Seviyesine göre ne kadar kazandýrdýðýný hesaplayan formül
    public double GetIncomePerUnit(int level)
    {
        if (level < 1) level = 1;
        return baseIncomePerSec * System.Math.Pow(incomeGrowth, level - 1);
    }

    //TOPLU ALIM MATEMATÝÐÝ 
    //soru elimde 5 tane var, 10 tane daha alýrsam kaç para tutar
    public double GetBulkCost(int startowned, int amount)
    {
        if(startowned < 0) startowned = 0;
        if (amount <= 0) return 0;

        double g = costGrowth;

        //eðer büyüme oraný 1 ise (fiyat sabit ise) düz çarpma yap
        //(1e-12 matematikte "neredeyse sýfýr" demektir, güvenli karþýlastýrma için)
        if(System.Math.Abs(g - 1.0) < 1e-12)
            return baseCost * amount; 

        //geometrik seri formülü
        double startFactor = System.Math.Pow(g, startowned);
        double bulkFactor = (System.Math.Pow(g, amount) - 1.0) / (g - 1.0);

        return baseCost * startFactor * bulkFactor;
    }

    //soru "cebimde 500 lira var, elimde 3 tavuk var. en fazla kac tane daha alabilirim?"
    //cevap binary search (akýllý tahmin) ile bulur
    public int GetMaxAffordable(double money, int startOwned, int hardCap = 1000000)
    {
        if (money <= 0) return 0;
        if(startOwned < 0) startOwned = 0;

        //1.adým: üst sýnýrý bul (exponential search)
        //1,2,4,8,16 diye katlayarak gidip yetmedigi yeri bulur
        int lo = 0;
        int hi = 1;

        while (hi < hardCap && GetBulkCost(startOwned, hi) <= money)
        {
            lo = hi;
            hi *= 2;
        }
        if(hi > hardCap) hi = hardCap;

        //2.adým: tam sayýyý bul (binary search)
        //alt sýnýr ile üst sýnýr arasýný ikiye bölerek tam sayýyý bulur
        while(lo < hi)
        {
            int mid = lo + (hi - lo + 1) / 2;
            double cost = GetBulkCost(startOwned, mid);

            if (cost <= money) lo = mid; // para yetiyor, daha yukarý bak
            else hi = mid - 1; //para yetmiyor asagý in
        }

        return lo;
    }

    
}
