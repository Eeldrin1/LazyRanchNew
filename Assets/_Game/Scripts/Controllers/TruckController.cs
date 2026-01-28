using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class TruckController : MonoBehaviour
{
    [Header("Ayarlar")]
    [SerializeField] private float moveSpeed = 5f; //kamyonun hýzý
    [SerializeField] private float waitAtMarketTime = 2f; // pazarda bekleme süresi
    [SerializeField] private Button sellButton;
    [SerializeField] private float highlightTime = 0.25f;

    [Header("Referanslar")]
    [SerializeField] private Transform startPoint; //ev
    [SerializeField] private Transform marketPoint; //pazar (sahne dýþý)
    // [SerializeField] private TextMeshProUGUI statusText; // Ýstersen ekrana "Satýlýyor..." yazdýrabiliriz

    private bool isBusy = false; //kamyon þuanda görevde mi?

    //butona baðlayacagýmýz fonk
    public void SendTruckToMarket()
    {
        //1. kamyon zaten yoldaysa emir verme
        if(isBusy) return;

        //2. depoda boþ mu kontrol et?
        if(InventoryManager.Instance.GetTotalItemCount() <= 0)
        {
            Debug.Log("Depo boþ, mazot yakmaya deðmez!");
            return;
        }

        //3. depoyu boþalt ve kazanýlan parayý hesapla
        //(parayý henüz cüzdana eklemedik. kamyon dönünce ekleyecegiz)
        int moneyToEarn = InventoryManager.Instance.SellEverything();

        //4. yolculuga basla
        StartCoroutine(TripRoutine(moneyToEarn));
    }

    IEnumerator TripRoutine(int income)
    {
        isBusy = true;

        //GÝDÝÞ 
        //Kamyon market noktasýna varana kadar döngüde kal
        while(Vector3.Distance(transform.position, marketPoint.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, marketPoint.position, moveSpeed * Time.deltaTime);
            transform.LookAt(marketPoint);// Kamyonun burnu hedefe baksýn
            yield return null;
        }

        // --- PAZARDA BEKLEME ---
        yield return new WaitForSeconds(waitAtMarketTime);

        // --- SATIÞ VE PARA KAZANMA ---
        //kamyon pazara gitti, satýþ yaptý, parayý aldý
        if(GameManager.Instance != null)
        {
            GameManager.Instance.AddMoneyActive(income);
            Debug.Log("Satýþ Baþarýlý! Kazanýlan: " + income);
        }

        // --- DÖNÜÞ ---
        // Kamyon eve dönene kadar döngüde kal
        while (Vector3.Distance(transform.position, startPoint.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, startPoint.position, moveSpeed * Time.deltaTime);
            transform.LookAt(startPoint); // Kamyonun burnu eve baksýn
            yield return null;
        }

        // Kamyon döndü, tekrar garaj pozisyonuna ve açýsýna sabitle
        transform.position = startPoint.position;
        transform.rotation = startPoint.rotation;

        isBusy = false;
    }

    // Satýþ butonunu parlatma fonksiyonu
    public void HighlightSellButton()
    {
        if (sellButton == null) return;
        StartCoroutine(HighlightRoutine());
    }

    IEnumerator HighlightRoutine()
    {
        // basit: kýsa süre scale büyüt
        Transform t = sellButton.transform;
        Vector3 baseScale = t.localScale;
        t.localScale = baseScale * 1.08f;
        yield return new WaitForSeconds(highlightTime);
        t.localScale = baseScale;
    }
}
