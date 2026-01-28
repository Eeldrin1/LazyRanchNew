using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rt;
    private Rect lastSafeArea = new Rect(0, 0, 0, 0);
    private Vector2Int lastScreen = Vector2Int.zero;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    private void Update()
    {
        // ekran/cihaz deðiþince (simulator device change, rotate vs.) tekrar uygula
        if (lastSafeArea != Screen.safeArea || lastScreen.x != Screen.width || lastScreen.y != Screen.height)
            ApplySafeArea();
    }

    private void ApplySafeArea()
    {
        Rect sa = Screen.safeArea;
        lastSafeArea = sa;
        lastScreen = new Vector2Int(Screen.width, Screen.height);

        Vector2 anchorMin = sa.position;
        Vector2 anchorMax = sa.position + sa.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
