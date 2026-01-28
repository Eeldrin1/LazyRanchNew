using UnityEngine;
using System.Collections;
using TMPro;

public class FloatingText : MonoBehaviour
{
    [Header("Motion")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float lifeTime = 1f;

    [Header("UI")]
    [SerializeField] private TextMeshPro textMesh; // 3D TextMeshPro kullanýyoruz

    private FloatingTextPool pool;
    private Coroutine lifeRoutine;

    
    public void SetPool(FloatingTextPool p) => pool = p;

    public void SetText(string text)
    {
        if(textMesh != null) textMesh.text = text;
    }

    public void Play()
    {
        if (lifeRoutine != null) StopCoroutine(lifeRoutine);
        lifeRoutine = StartCoroutine(LifeLoop());
    }

    private IEnumerator LifeLoop()
    {
        float t = 0f;
        var cam = Camera.main;

        //her seferinde kameraya dönmesi için rotasyonu güncelle
        if(cam != null)
            transform.rotation = Quaternion.LookRotation(transform.position - cam.transform.position);

        while (t < lifeTime)
        {
            t += Time.deltaTime;
            transform.position += Vector3.up * (moveSpeed * Time.deltaTime);
            yield return null;
        }

        if (pool != null) pool.Despawn(this);
        else gameObject.SetActive(false);
    }
}
