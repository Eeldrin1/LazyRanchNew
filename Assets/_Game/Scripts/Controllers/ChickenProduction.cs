using System.Collections;
using UnityEngine;

public class ChickenProduction : MonoBehaviour
{
    [Header("Üretim Ayarlarý")]
    [SerializeField] private float productionTime = 10f; // kaç saniyede bir yumurta?
    [SerializeField] private Vector3 spawnOffset = new Vector3(0, 0.2f, 0); //yumurta tavugun tam neresinde cýksýn?

    // Coroutine referansýný tutuyoruz ki hýz deðiþirse yeniden baþlatabilelim
    private Coroutine loopRoutine;


    private void OnEnable()
    {
        // OPTÝMÝZASYON: Tavuk sahneye çýktýðý an kendini Müdür'e (UpgradeManager) kaydettirir.
        // Böylece Müdür her seferinde sahneyi taramak zorunda kalmaz.
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.RegisterChicken(this);
    }

    private void OnDisable()
    {
        // OPTÝMÝZASYON: Tavuk sahneden çýktýðýnda kendini Müdür'den (UpgradeManager) kaydýný sildirir.
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.UnregisterChicken(this);
    }

    private void Start()
    {
        // Baþlarken güncel üretim hýzýný Müdürden öðrenir
        if (UpgradeManager.Instance != null)
            productionTime = UpgradeManager.Instance.currentProductionTime;

        StartLoop();
    }

    private void StartLoop()
    {
        //Eski üretim döngüsü varsa durdur 
        if (loopRoutine != null)
            StopCoroutine(loopRoutine);

        //Yeni üretim döngüsünü baþlat
        loopRoutine = StartCoroutine(ProduceLoop());
    }

    private IEnumerator ProduceLoop()
    {
        while (true)
        {
            //Hata önleyicisi: Süre 0.05'in altýna inerse oyun donmasýn
            float wait =  Mathf.Max(0.05f, productionTime);

            //belirlenen süre kadar bekle (Unity burada bu objeyi uyutur)
            yield return new WaitForSeconds(wait);

            //uyan ve yumurta üret
            ProduceEgg();
        }
    }

    void ProduceEgg()
    {
        //direkt ýnstantiate yerine manageri kullanýyoruz
        if(EggManager.Instance != null)
        {
            //yumurta tavugun biraz arkasýnda cýkar.
            //transform.position: tavugun oldugu yer
            //transform.rotation: tavugun baktýgý yön (yumurtada o yöne baksýn)
            Vector3 spawnPos = transform.position - (transform.forward * 0.2f) + spawnOffset;
            EggManager.Instance.SpawnEgg(spawnPos, transform.rotation);
        }
    }

    //UpgradeManager bu fonksiyonu çaðýrýp hýzý deðiþtirecek
    public void UpdateProductionSpeed(float newTime)
    {
        productionTime = newTime;

        // Hýz deðiþtiði için sayacý sýfýrlayýp yeni hýzla baþlatýyoruz
        StartLoop();
    }




}
