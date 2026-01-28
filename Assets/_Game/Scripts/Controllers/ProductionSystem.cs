using UnityEngine;

public class ProductionSystem : MonoBehaviour
{
    [Header("Veri Kaynaðý")]
    //hayvanlarýn ne kadar kazandýrdýgýný ögrenmek için kütüphaneye bakmasý lazým
    [SerializeField] private GameDatabase db;

    [Header("Zaman Ayarý")]
    //hesaplama ne sýklýkla yapýlsýn? (0.2sn idealdir)
    [SerializeField] private float tickSeconds = 0.2f;
    // Pasif coin'i küçültmek için çarpan (ürün satýþlarý ana gelir olsun)
    [SerializeField, Range(0f, 1f)] private float passiveIncomeMultiplier = 0.15f;

    //DIÞARIDAN GELECEK VERÝLER
    //bu script "kimin" parasýný hesaplayacagýný bilemez.
    //gamemanager ona "al bu ahmet'in defteri(state), buna göre hesapla" diyecek
    public PlayerState State { get; private set; }

    //bu bir "emir" kanalýdýr. productionsystem parayý hesaplayýnca
    //""parayý ekle"" diye bagýrmak için bu kanalý kullanýr
    public System.Action<double> AddMoney;

    private float timer; //kronometre

    //SPS Cache (saniyedeki kazancý burada tutacaz)
    private double cachedIncomePerSec = 0;

    //BAÞLATMA DÜÞMESÝ (INIT)
    //gamemanager bu fonksiyonu çagýrarak motoru calýstýrýr.
    public void Init(PlayerState state, System.Action<double> addMoneyAction)
    {
        State = state; //defteri al
        AddMoney = addMoneyAction; //para ekleme fonksiyonunu al
        if(db != null) db.BuildCache(); //kütüphaneyi hazýrlat (hýzlý arama için)

        timer = 0f;

        //oyun açýldýgýnda bir kere hesaplama yapalým, belki kayýtlý veri vardýr
        RecalculateIncome();
    }

    //Dýþarýdan "bir þey deðiþti, tekrar hesapla" denirse burasý çalýþýr
    public void RecalculateIncome()
    {
        if(db == null || State == null)
        {
            cachedIncomePerSec = 0;
            return;
        }

        double total = 0;

        //listeyi bir kez tara ve toplam kazancý hesapla
        for(int i = 0; i < State.animals.Count; i++)
        {
            var animalState = State.animals[i];
            if(animalState.countOwned <= 0) continue;

            //database'den veriyi al
            var data = db.GetAnimal(animalState.animalId);
            if(data == null) continue;
            if (!data.includeInPassiveIncome) continue;

            double perUnit = data.passiveIncomePerUnit;
            total += perUnit * animalState.countOwned;
        }

        cachedIncomePerSec = total * passiveIncomeMultiplier;
    }

    private void Update()
    {
        //eðer defter verilmediyse veya para ekleme fonk. yoksa çalýþma
        if (State == null || AddMoney == null) return;
        if(tickSeconds <= 0f) return;

        //kronometreyi calýstýr
        timer += Time.deltaTime;

        while(timer >= tickSeconds)
        {
            timer -= tickSeconds; // kronometreyi sýfýrla (taþan süreyi koru)

            double deltaMoney = cachedIncomePerSec * tickSeconds;

            //3. eger kazanc varsa "parayý ekle" diye bagýr
            if(deltaMoney > 0 )
            {
                AddMoney(deltaMoney);
            }
        }
    }

    public double CalculateTotalIncomePerSec()
    {
        if (db == null || State == null) return 0;

        double total = 0;

        //oyuncunun defterindeki her hayvana tek tek bak
        for(int i = 0; i < State.animals.Count; i++)
        {
            var animalState = State.animals[i];

            //eðer o hayvandan elimizde yoksa hesaplama
            if(animalState.countOwned <= 0) continue;

            //kütüphaneden bu hayvanýn özelliklerini bul
            var data = db.GetAnimal(animalState.animalId);

            //eðer veri bulunamazsa atla
            if(data == null) continue;
            if (!data.includeInPassiveIncome) continue;

            //formül : tane kazancý * adet
            double perUnit = data.passiveIncomePerUnit;
            total += perUnit * animalState.countOwned;
        }

        return total * passiveIncomeMultiplier;
    }
}
