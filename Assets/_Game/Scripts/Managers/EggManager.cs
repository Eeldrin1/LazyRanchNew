using UnityEngine;
using System.Collections.Generic;

public class EggManager : MonoBehaviour
{
    public static EggManager Instance;

    [Header("Pool Ayarlarý")]
    [SerializeField] private GameObject eggPrefab;
    [SerializeField] private int initialPoolSize = 50; // baþlangýcta hazýr bekleyen yumurta sayýsý
    [SerializeField] private int maxActiveEgg = 100; // sahne performansý için limit

    private Queue<GameObject> eggPool = new Queue<GameObject>();
    private int activeEggCount = 0;


    private void Awake()
    {
        //singleton yapýsý
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        //havuzu doldur
        InitializePool();
    }

    void InitializePool()
    {
        for(int i = 0; i < initialPoolSize; i++)
        {
            GameObject egg = Instantiate(eggPrefab, transform);
            egg.SetActive(false); //gizle
            eggPool.Enqueue(egg);
        }
    }

    //Tavuklar bu fonku çaðýrýp yumurta isteyecek
    public void SpawnEgg(Vector3 position, Quaternion rotation)
    {
        //limit kontrolü (ekran yumurta dolup kasmasýn)
        if (activeEggCount >= maxActiveEgg) return;

        GameObject eggToSpawn;

        if(eggPool.Count > 0)
        {
            eggToSpawn = eggPool.Dequeue(); //havuzdan çek
        }
        else
        {
            eggToSpawn = Instantiate(eggPrefab, transform); //havuz boþ ise yeni üret
        }

        eggToSpawn.transform.position = position;
        eggToSpawn.transform.rotation = rotation;
        eggToSpawn.SetActive(true); // görünür yap

        activeEggCount++;
    }

    //yumurta toplanýnca havuza geri gönder
    public void ReturnToPool(GameObject egg)
    {
        egg.SetActive(false);
        eggPool.Enqueue(egg); //havuza geri koyduk
        activeEggCount--;
    }
}
