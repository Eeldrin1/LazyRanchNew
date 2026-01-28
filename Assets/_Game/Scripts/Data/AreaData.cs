using UnityEngine;

[CreateAssetMenu(menuName = "Game/Area Data", fileName = "AreaData_")]
public class AreaData : ScriptableObject
{
    [Header("Kimlik Bilgileri")]
    [SerializeField] private string id; //bilgisayar için kimlik örn: coop
    [SerializeField] private string displayName; //oyuncu için isim örn: kümes

    [Header("Kilit Açma")]
    //min(0) diyerek fiyatýn eksiye düþmesini engelliyoruz
    [Min(0)][SerializeField] private double unlockCost = 0; //bu alaný açmak kç para?

    [Header("Ýçerik")]
    [SerializeField] private GameObject areaPrefab; //sahneye koyulacak kümes modeli


    //EN ÖNEMLÝ KISIM
    //bu alanda hangi hayvanlar satýlacak?
    //buraya "ChickenData" dosyasýný sürükleyip býrakacaz
    [SerializeField] private AnimalData[] animalsInThisArea;

    //DIÞARIYA VERÝ ÇEKME 
    public string Id => id;
    public string DisplayName => displayName;
    public double UnlockCost => unlockCost;
    public GameObject AreaPrefab => areaPrefab;
    public AnimalData[] AnimalsInThisArea => animalsInThisArea;
}
