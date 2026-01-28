using UnityEngine;
using System.Collections.Generic;

public class FloatingTextPool : MonoBehaviour
{
    public static FloatingTextPool Instance;

    [Header("Pool Settings")]
    [SerializeField] private FloatingText floatingTextPrefab;
    [SerializeField] private int prewarmCount = 30;

    private readonly Queue<FloatingText> pool = new();

    private void Awake()
    {
        if(Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        //havuzu doldur
        for (int i = 0; i < prewarmCount; i++)
        {
            CreateNewPoolItem();
        }
    }

    private void CreateNewPoolItem()
    {
        if (floatingTextPrefab == null) return;
        var ft = Instantiate(floatingTextPrefab, transform);
        ft.gameObject.SetActive(false);
        ft.SetPool(this);
        pool.Enqueue(ft);
    }

    public FloatingText Spawn(Vector3 position)
    {
        if (pool.Count == 0) CreateNewPoolItem(); // havuz biterse yeni üret
        FloatingText ft = pool.Dequeue();

        ft.gameObject.SetActive(true);
        ft.transform.position = position;
        ft.SetPool(this);
        return ft;
    }


    public void Despawn(FloatingText ft)
    {
        ft.gameObject.SetActive(false);
        ft.transform.SetParent(transform);
        pool.Enqueue(ft);
    }
}
