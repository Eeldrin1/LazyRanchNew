using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(menuName = "Game/Game Database", fileName = "GameDatabase")]
public class GameDatabase : ScriptableObject
{
    [Header("Veri Listeleri")]
    //Buraya unity editöründe elle sürükleyip býrakacagýz
    [SerializeField] private AnimalData[] animals;
    [SerializeField] private AreaData[] areas;

    //Bilgisayar için hýzlý eriþim - Sözlük
    //Dictionary : Anahtar kelimeyi (string) veri karþýlýgýný (data) al.
    private Dictionary<string, AnimalData> animalById;
    private Dictionary<string,  AreaData> areaById;

    //Dýþarýda sadece okuma izni vermek için (Listeyi deðiþtiremesinler)
    public IReadOnlyList<AnimalData> Animals => animals;
    public IReadOnlyList<AreaData> Areas => areas;

    //oyuna baþlarken bu fonksiyon çalýþýp listeyi -> sözlüge cevirecek
    public void BuildCache()
    {
        //1. hayvan sözlüðünü kur
        animalById = new Dictionary<string, AnimalData>(animals.Length);
        foreach(var a in animals)
        {
            //eðer boþluk var ise ID yazýlmamýþ ise atla
            if(a == null || string.IsNullOrWhiteSpace(a.Id)) continue;

            //sözlüðe ekle: ["chicken"] = TavukDosyasý
            animalById[a.Id] = a;
        }

        //2.bölge sözlügü kur
        areaById = new Dictionary<string, AreaData>(areas.Length);
        foreach(var ar in areas)
        {
            if(ar == null || string.IsNullOrWhiteSpace(ar.Id)) continue;
            areaById[ar.Id] = ar;
        }
    }


    //ARAMA FONKSÝYONLARI

    //bana 'chicken' verisini getir dedigimiz yer
    public AnimalData GetAnimal(string id)
    {
        //eðer sözlük henüz kurulmadýysa kuruyoruz
        if (animalById == null) BuildCache();

        //sözlükte bu ID var mý? varsa 'a' deðiþkenine koy ve gönder.
        animalById.TryGetValue(id, out var a);
        return a;
    }

    public AreaData GetArea(string id)
    {
        if(areaById == null) BuildCache();
        areaById.TryGetValue(id, out var ar);
        return ar;
    }
}
