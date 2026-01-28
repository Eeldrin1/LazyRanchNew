using System.Collections;
using UnityEngine;

public class AnimalFeedback : MonoBehaviour
{
    [Header("Click Feedback")]
    [SerializeField] private Transform visualRoot; // modelin root’u (boþ býrakýlýrsa self)
    [SerializeField] private float popScale = 1.08f; // ne kadar þiþsin
    [SerializeField] private float popTime = 0.08f;  // çýkýþ süresi

    private Vector3 baseScale;
    private Coroutine popRoutine;

    private void Awake()
    {
        if (visualRoot == null) visualRoot = transform;
        baseScale = visualRoot.localScale;
    }

    public void PlayPop()
    {
        if (popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = StartCoroutine(PopRoutine());
    }

    private IEnumerator PopRoutine()
    {
        // hýzlý büyüt
        float t = 0f;
        Vector3 target = baseScale * popScale;

        while (t < popTime)
        {
            t += Time.deltaTime;
            float k = t / popTime;
            visualRoot.localScale = Vector3.Lerp(baseScale, target, k);
            yield return null;
        }

        // hýzlý geri dön
        t = 0f;
        while (t < popTime)
        {
            t += Time.deltaTime;
            float k = t / popTime;
            visualRoot.localScale = Vector3.Lerp(target, baseScale, k);
            yield return null;
        }

        visualRoot.localScale = baseScale;
        popRoutine = null;
    }

    private void OnDisable()
    {
        // Pool ile disable olursa scale sapýtmasýn
        if (visualRoot != null) visualRoot.localScale = baseScale;
        if (popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = null;
    }
}
