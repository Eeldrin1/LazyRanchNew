using UnityEngine;

public class Product : MonoBehaviour
{
    [Header("Ürün kimliði")]
    public ProductType type; //bu ürün ne
    public int value = 15; // deðeri ne kadar

    public bool Collect()
    {
        if (InventoryManager.Instance == null) return false;

        bool added = InventoryManager.Instance.TryAddProduct(type, 1);
        if (!added) return false;

        if (type == ProductType.Egg && EggManager.Instance != null)
            EggManager.Instance.ReturnToPool(gameObject);
        else
            Destroy(gameObject);

        return true;
    }

}
