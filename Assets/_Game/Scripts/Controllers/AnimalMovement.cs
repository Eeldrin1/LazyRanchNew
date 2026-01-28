using UnityEngine;
using System.Collections;

public class AnimalMovement : MonoBehaviour
{
    [Header("Hareket Ayarlarý")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float rotateSpeed = 8f;
    [SerializeField] private float waitTimeMin = 2f;
    [SerializeField] private float waitTimeMax = 5f;

    [Header("Animasyon (Opsiyonel)")]
    [SerializeField] private Animator animator; //varsa yürüme animasyonu için

    // Hedefe 25cm kala yavaþlamaya baþla
    private const float SLOW_RADIUS = 0.5f;
    // Hedefe 5cm kala hareketi bitir
    private const float STOP_DISTANCE = 0.05f;

    //hayvanýn gezebilecegi sýnýrlarý - dýþarýdan verecegiz
    private Bounds wanderBounds;
    private Vector3 targetPosition;
    private bool isMoving = false;
    private Coroutine movementRoutine;

    //bu fonksiyonu hayvan doðarken çagýracagýz: senin sýnýrlarýn burasý
    public void SetWanderArea(Bounds areaBounds)
    {
        wanderBounds = areaBounds;
        PickNewTarget(); //doðar dogmaz bir hedef seç
        
        if(movementRoutine != null) StopCoroutine(movementRoutine);
        movementRoutine = StartCoroutine(MovementRoutine());
    }

    private void OnDisable()
    {
        // Havuza girerken (kapanýrken) yürümeyi durdur
        if (movementRoutine != null) StopCoroutine(movementRoutine);
        movementRoutine = null;
    }

    //hayvanýn ana döngüsü (düþünme yetisi)
    IEnumerator MovementRoutine()
    {
        //baþlangýcta animasyonu sýfýrla
        SetAnimSpeed(0f);


        while (true)
        {
            //1.BEKLEME MODU (IDLE)
            isMoving = false;
            // Beklemeye geçince hýzý sýfýra çek (Yumuþakça)
            SetAnimSpeed(0f);

            //rastgele bir süre bekle (otlanýyor gibi)
            float waitTime = Random.Range(waitTimeMin, waitTimeMax);
            yield return new WaitForSeconds(waitTime);

            //2. YENÝ HEDEF SEÇ
            PickNewTarget();

            //3. YÜRÜME MODU (WALK)
            isMoving = true;
            // Burda "SetAnimSpeed(1)" demiyoruz, çünkü MoveTowardsTarget fonksiyonu
            // hýzý mesafeye göre her kare zaten ayarlayacak.

            //hedefe varana kadar döngüde kal
            while (isMoving)
            {
                float distance = Vector3.Distance(transform.position, targetPosition);

                //Eðer hedefe çok yaklaþtýysa (STOP_DISTANCE)
                if(distance <= STOP_DISTANCE)
                {
                    // 2. Döngüyü kýr ve hareket modundan çýk
                    isMoving = false;

                    // 3. ANIMASYONU ANINDA DURDUR
                    // Döngüden çýkmayý beklemeden, hemen þimdi durma komutu ver.
                    // Durduðumuz an hýzý 0 yap
                    SetAnimSpeed(0f);
                }
                else
                {
                    //hala uzaktayýz yürümeye devam
                    MoveTowardsTarget(distance);
                }

                yield return null; // bir sonraki kareyi bekle
            }
        }
    }

    void PickNewTarget()
    {
        //kutunun (bounds) içinde rastgele bir x ve z noktasý seç
        float randomX = Random.Range(wanderBounds.min.x, wanderBounds.max.x);
        float randomZ = Random.Range(wanderBounds.min.z, wanderBounds.max.z);

        //yükseklik deðiþmesin ,yerde kalsýn
        targetPosition = new Vector3(randomX, transform.position.y, randomZ);
    }

    void MoveTowardsTarget(float currentDistance)
    {
        Vector3 toTarget = targetPosition - transform.position;
        toTarget.y = 0f; // Yükseklik farkýný yoksay

        // Çok küçük mesafe hatalarýný yoksay
        if (currentDistance < 0.0001f) return;

        // --- YÖN VE DÖNÜÞ ---
        Vector3 direction = toTarget.normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotateSpeed);
        }

        // --- HIZ HESAPLAMA (Adým 1 ve 2) ---

        // 1. Mesafe faktörü (Uzaktaysa 1, yaklaþtýkça 0)
        float t = Mathf.Clamp01(currentDistance / SLOW_RADIUS);

        // 2. SmoothStep ile doðal eðri (Robotik deðil, organik yavaþlama)
        float speedFactor = Mathf.SmoothStep(0f, 1f, t);

        // 3. Final Hýz (Adým 2: Minimum hýz limiti YOK, 0'a kadar düþebilir)
        float finalSpeed = moveSpeed * speedFactor;

        // 4. Pozisyonu güncelle
        Vector3 targetPosGround = new Vector3(targetPosition.x, transform.position.y, targetPosition.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosGround, finalSpeed * Time.deltaTime);

        // 5. Animasyonu güncelle (Adým 1: SetFloat kullanýyoruz)
        SetAnimSpeed(speedFactor);
    }

    // Animasyon hýzýný yumuþakça (Damp) deðiþtiren fonksiyon
    void SetAnimSpeed(float targetSpeed)
    {
        if (animator == null) return;

        // 0.1f saniyelik gecikme (dampTime) ile hýzý deðiþtir
        // Bu, ani takýlmalarý engeller.
        animator.SetFloat("Speed", targetSpeed, 0.1f, Time.deltaTime);
    }
}
