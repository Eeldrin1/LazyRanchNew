using UnityEngine;
using TMPro;

public class OfflineEarningsPopup : MonoBehaviour
{
    [SerializeField] private GameObject root;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI detailText;


    private void Awake()
    {
        if (root != null) root.SetActive(false);
    }

    public void Show(double earned, double seconds)
    {
        if (root == null) return;
        root.SetActive(true);

        if (titleText != null) titleText.text = "Hoþ geldin!";

        if (detailText != null)
        {
            detailText.text =
                $"{FormatTime(seconds)} offline kaldýn.\n" +
                $"+{System.Math.Floor(earned).ToString("N0")} coin kazandýn.";
        }
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
    }

    private string FormatTime(double seconds)
    {
        if (seconds < 60) return $"{Mathf.FloorToInt((float)seconds)} sn";
        if (seconds < 3600) return $"{Mathf.FloorToInt((float)(seconds / 60f))} dk";
        int h = Mathf.FloorToInt((float)(seconds / 3600f));
        int m = Mathf.FloorToInt((float)((seconds - h * 3600) / 60f));
        return $"{h} sa {m} dk";
    }

    public void Claim()
    {
        var gm = GameManager.Instance;
        if (gm == null) { Hide(); return; }

        var state = gm.GetPlayerState();
        if (state != null && state.pendingOfflineEarnings > 0)
        {
            gm.AddMoneyPassive(state.pendingOfflineEarnings);

            state.pendingOfflineEarnings = 0;
            state.pendingOfflineSeconds = 0;

            // Claim anýný yeni baþlangýç kabul et
            state.lastUtcTicks = System.DateTime.UtcNow.Ticks;

            gm.SaveGame();
        }

        Hide();
    }



}
