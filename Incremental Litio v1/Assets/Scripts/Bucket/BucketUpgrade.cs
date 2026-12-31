using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BucketUpgrade : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private Bucket bucket;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;
    [SerializeField] private int baseCost = 10;
    private int level;

    private int Cost => Mathf.RoundToInt(baseCost * Mathf.Pow(1.5f, level));

    private void OnEnable() => wallet.Changed += Refresh;
    private void OnDisable() => wallet.Changed -= Refresh;
    private void Start() => Refresh();

    public void Buy()
    {
        if (!wallet.TrySpend(Cost)) return;
        level++;
        bucket.Upgrade(5);
        Refresh();
    }

    private void Refresh()
    {
        label.text = $"Balde +5 (${Cost}) Plata: ${wallet.Money}";
        button.interactable = wallet.Money >= Cost;
    }
}
