using UnityEngine;
using UnityEngine.EventSystems; //UI'a tıklamayı engellemek için

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    [Header("Ayarlar")]
    [SerializeField] private LayerMask eggLayerMask;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private LayerMask animalLayer;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip animalClickSfx;
    [SerializeField] private LayerMask truckLayer;
    [SerializeField] private AudioClip truckClickSfx;


    [Header("Yumurta Toplama Asistanı")]
    [SerializeField] private float eggCollectRadius = 0.8f; //yumurta toplama yarıçapı
    [SerializeField] private int maxEggCollectPerClick = 6; //tıklama başına maksimum toplanacak yumurta

    [Header("Görsel Ayarlar")]
    [SerializeField] private int clickGain = 10; // Tıklama başı para
    [SerializeField] private string storageFullText = "DEPO DOLU"; // Uyarı mesajı
    [SerializeField] private float fullMsgCooldownSeconds = 0.4f;


    private Camera mainCamera;
    private float fullMsgCooldown;


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        // Kamerayı oyun başında bulup cebimize koyuyoruz
        mainCamera = Camera.main;

        // Ses kaynağını al
        if (sfxSource == null) sfxSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (fullMsgCooldown > 0f) fullMsgCooldown -= Time.deltaTime;
        // --- PLATFORM KONTROLÜ ---

        // A) BİLGİSAYAR / EDİTÖR KONTROLÜ
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            // Eğer mouse bir UI butonunun üzerindeyse (Market vs.) oyuna tıklama!
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            DetectClick(Input.mousePosition);
        }

        // B) MOBİL (TELEFON) KONTROLÜ
#else
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            // Sadece parmak ilk değdiğinde (Began) işlem yap
            if (touch.phase == TouchPhase.Began)
            {
                // Eğer parmak bir UI butonunun üzerindeyse tıklama!
                // Mobilde "fingerId" vermek zorunludur.
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    return;

                DetectClick(touch.position);
            }
        }
#endif
    }

    // Artık Vector2 alıyor (Hem mouse hem dokunmatik koordinatını kabul eder)
    void DetectClick(Vector2 screenPos)
    {
        if (mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit, 100f)) return;

        int layerBit = 1 << hit.collider.gameObject.layer;


        // 1) YUMURTA
        if ((eggLayerMask.value & layerBit) != 0)
        {
            CollectEggAndNearby(hit.collider);
            return;
        }

        // 2) ZEMİN / BOŞ ALAN
        if ((groundLayer.value & layerBit) != 0)
        {
            GameManager.Instance?.AddMoneyActive(clickGain);
            SpawnFloatingText(hit.point, "+" + clickGain);
            return;
        }

        // 3) Diğer objeler (tavuk, kamyon, dekor) → hiçbir şey
        // 3) Animal
        if ((animalLayer.value & layerBit) != 0)
        {
            // ses
            if (sfxSource != null && animalClickSfx != null)
                sfxSource.PlayOneShot(animalClickSfx);

            // pop anim
            var feedback = hit.collider.GetComponentInParent<AnimalFeedback>();
            if (feedback != null)
                feedback.PlayPop();

            return;
        }

        // 4) Truck
        if ((truckLayer.value & layerBit) != 0)
        {
            var truck = hit.collider.GetComponentInParent<TruckController>();
            if (truck != null)
                truck.HighlightSellButton();


            if (sfxSource != null && truckClickSfx != null)
                sfxSource.PlayOneShot(truckClickSfx);

            var feedback = hit.collider.GetComponentInParent<TruckFeedback>();
            if (feedback != null)
                feedback.PlayPop();

            // (Opsiyon) Depoda ürün varsa sat butonunu parlatacağız (bir sonraki adım)
            return;
        }




    }



    // --- HELPER FONKSİYONLAR ---

    //Artık dışarıdan metin alabiliyor
    public void SpawnFloatingText(Vector3 position, string text)
    {
        Vector3 spawnPos = position + Vector3.up * 0.5f;

        if (FloatingTextPool.Instance == null) return;

        var ft = FloatingTextPool.Instance.Spawn(spawnPos);
        ft.SetText(text);
        ft.Play();
    }

    void CollectEggAndNearby(Collider firstEggCol)
    {
        var first = firstEggCol.GetComponent<Product>();
        if (first == null) return;

        // 1) Önce tıklananı dene
        bool ok = first.Collect();

        // Depo doluysa: mesaj bas (cooldown) ve çık
        if (!ok)
        {
            ShowStorageFull(firstEggCol.transform.position);
            return;
        }

        int collected = 1;

        // 2) Yakındakiler
        Collider[] hits = Physics.OverlapSphere(firstEggCol.transform.position, eggCollectRadius, eggLayerMask);

        for (int i = 0; i < hits.Length; i++)
        {
            if (collected >= maxEggCollectPerClick) break;

            Collider col = hits[i];
            if (col == null || col == firstEggCol) continue;

            var p = col.GetComponent<Product>();
            if (p == null) continue;

            if (!p.Collect())
            {
                ShowStorageFull(col.transform.position);
                break;
            }

            collected++;
        }
    }

    void ShowStorageFull(Vector3 position)
    {
        if (fullMsgCooldown > 0f) return;
        fullMsgCooldown = fullMsgCooldownSeconds;

        SpawnFloatingText(position, storageFullText);
    }











}
