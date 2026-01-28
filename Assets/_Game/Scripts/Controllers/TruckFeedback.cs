using UnityEngine;
using System.Collections;

public class TruckFeedback : MonoBehaviour
{
    [Header("Click Feedback")]
    [SerializeField] private Transform visualRoot;
    [SerializeField] private float popScale = 1.05f;
    [SerializeField] private float popTime = 0.07f;

    private Vector3 baseSclae;
    private Coroutine popRoutine;

    private void Awake()
    {
        if (visualRoot == null) visualRoot = transform;
        baseSclae = visualRoot.localScale;
    }

    public void PlayPop()
    {
        if (popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = StartCoroutine(PopCoroutine());
    }

    IEnumerator PopCoroutine()
    {
        float t = 0f;
        Vector3 target = baseSclae * popScale;

        while(t < popTime)
        {
            t += Time.deltaTime;
            visualRoot.localScale = Vector3.Lerp(baseSclae, target, t / popTime);
            yield return null;
        }

        t = 0f;
        while (t < popTime)
        {
            t += Time.deltaTime;
            visualRoot.localScale = Vector3.Lerp(target, baseSclae, t / popTime);
            yield return null;
        }

        visualRoot.localScale = baseSclae;
        popRoutine = null;
    }


    private void OnDisable()
    {
        if (visualRoot != null) visualRoot.localScale = baseSclae;
        if(popRoutine != null) StopCoroutine(popRoutine);
        popRoutine = null;
    }







}
