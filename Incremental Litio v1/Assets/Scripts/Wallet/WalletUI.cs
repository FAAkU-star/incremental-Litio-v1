using TMPro;
using UnityEngine;

public class WalletUI : MonoBehaviour
{
    [SerializeField] private Wallet wallet;
    [SerializeField] private TMP_Text moneyText;

    private void OnEnable()
    {
        if (wallet != null)
            wallet.Changed += Refresh;
    }

    private void OnDisable()
    {
        if (wallet != null)
            wallet.Changed -= Refresh;
    }

    private void Start()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (wallet == null || moneyText == null) return;
        moneyText.text = $"${wallet.Money}";
    }
}
