using UnityEngine;

public class ShopPanelController : MonoBehaviour
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private float openY = 0f;
    [SerializeField] private float closedY = -700f;
    [SerializeField] private float speed = 1200f;

    private bool isOpen = false;

    private void Awake()
    {
        if (panel != null)
            panel.anchoredPosition = new Vector2(0, closedY);
    }

    public void Toggle()
    {
        isOpen = !isOpen;
    }

    private void Update()
    {
        if (panel == null) return;

        float targetY = isOpen ? openY : closedY;
        Vector2 pos = panel.anchoredPosition;
        pos.y = Mathf.MoveTowards(pos.y, targetY, speed * Time.deltaTime);
        panel.anchoredPosition = pos;
    }
}
