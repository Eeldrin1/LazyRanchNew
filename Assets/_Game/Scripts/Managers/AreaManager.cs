using System.Collections.Generic;
using UnityEngine;

public class AreaManager : MonoBehaviour
{
    [Header("Ayarlar")]
    public string animalId; // Bu alanda hangi hayvan var? (Inspector'dan girilecek: "Chicken" vs.)
    public int maxVisualCount = 20; // Ekranda en fazla kaç tane gözüksün?
    [SerializeField] private BoxCollider wanderArea; // Tavuklarýn gezeceði alan

    // AKTÝF olan hayvanlar (Sahnede gezenler)
    private List<GameObject> activeAnimals = new List<GameObject>();

    // HAVUZ (Yedekte bekleyenler)
    private Queue<GameObject> pool = new Queue<GameObject>();
    private bool poolInitialized = false;

    private void OnEnable()
    {
        // GameManager'ýn haber sistemine abone ol
        if (GameManager.Instance != null)
            GameManager.Instance.OnAnimalCountChanged += HandleAnimalCountChanged;
    }

    private void OnDisable()
    {
        // Abonelikten çýk (Hata olmasýn)
        if (GameManager.Instance != null)
            GameManager.Instance.OnAnimalCountChanged -= HandleAnimalCountChanged;
    }

    private void Start()
    {
        InitializePoolIfNeeded();
        UpdateVisuals(); // Oyun açýlýnca 1 kere çalýþtýr
    }

    // Sadece bizim hayvan türümüz deðiþtiyse çalýþýr
    private void HandleAnimalCountChanged(string changedAnimalId)
    {
        if (changedAnimalId == animalId)
        {
            UpdateVisuals();
        }
    }

    // Havuzu önceden doldur (Oyun açýlýrken kasmasýn)
    private void InitializePoolIfNeeded()
    {
        if (poolInitialized) return;
        if (GameManager.Instance == null) return;

        var db = GameManager.Instance.GetGameDatabase(); // Database eriþimi
        if (db == null) return;

        var data = db.GetAnimal(animalId);
        if (data == null || data.Prefab == null) return;

        // Havuzu max limit kadar dolduralým
        for (int i = 0; i < maxVisualCount; i++)
        {
            GameObject a = Instantiate(data.Prefab, transform);
            a.SetActive(false); // Gizli baþlat
            pool.Enqueue(a);
        }

        poolInitialized = true;
    }

    // Görsel sayýsýný güncelleme mantýðý
    public void UpdateVisuals()
    {
        if (GameManager.Instance == null) return;

        // 1. Gerçekte kaç hayvanýmýz var?
        var state = GameManager.Instance.GetAnimalState(animalId);
        if (state == null) return;

        int realCount = state.countOwned;

        // 2. Ekranda kaç tane göstermeliyiz? (Max limiti aþma)
        int targetVisualCount = Mathf.Min(realCount, maxVisualCount);

        // 3. Þu an kaç tane var?
        int currentVisualCount = activeAnimals.Count;

        // EKSÝKSE -> Havuzdan Çek
        if (currentVisualCount < targetVisualCount)
        {
            SpawnAnimals(targetVisualCount - currentVisualCount);
        }
        // FAZLAYSA -> Havuza Gönder
        else if (currentVisualCount > targetVisualCount)
        {
            RemoveAnimals(currentVisualCount - targetVisualCount);
        }
    }

    // Havuzdan hayvan çaðýrma
    private void SpawnAnimals(int count)
    {
        InitializePoolIfNeeded(); // Garanti olsun

        for (int i = 0; i < count; i++)
        {
            GameObject animal = null;

            // Havuzda eleman var mý?
            if (pool.Count > 0)
            {
                animal = pool.Dequeue();
            }
            else
            {
                // Havuz boþsa mecburen yeni yarat (Çok nadir olur)
                var db = GameManager.Instance.GetGameDatabase();
                var data = db.GetAnimal(animalId);
                if (data != null && data.Prefab != null)
                    animal = Instantiate(data.Prefab, transform);
            }

            if (animal != null)
            {
                animal.SetActive(true);
                animal.transform.SetParent(transform);

                // Rastgele pozisyona koy
                animal.transform.position = GetRandomPointInBounds();
                animal.transform.rotation = Quaternion.identity;

                // Yürüme scriptini ayarla
                var movement = animal.GetComponent<AnimalMovement>();
                if (movement != null && wanderArea != null)
                {
                    movement.SetWanderArea(wanderArea.bounds);
                }

                activeAnimals.Add(animal);
            }
        }
    }

    // Hayvaný havuza geri gönderme
    private void RemoveAnimals(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (activeAnimals.Count == 0) break;

            // Listenin sonundakini al
            int lastIndex = activeAnimals.Count - 1;
            GameObject animal = activeAnimals[lastIndex];
            activeAnimals.RemoveAt(lastIndex);

            // Gizle ve havuza koy
            if (animal != null)
            {
                animal.SetActive(false);
                pool.Enqueue(animal);
            }
        }
    }

    private Vector3 GetRandomPointInBounds()
    {
        if (wanderArea == null) return transform.position;

        Bounds b = wanderArea.bounds;
        float x = Random.Range(b.min.x, b.max.x);
        float z = Random.Range(b.min.z, b.max.z);
        return new Vector3(x, transform.position.y, z);
    }
}