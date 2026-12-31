using UnityEngine;

public class Seller : MonoBehaviour, IInteractable
{
    [SerializeField] private Pileton pileton;
    [SerializeField] private Wallet wallet;
    [SerializeField] private int listtersPerSale = 10;
    [SerializeField] private int price = 5;

    public void Interact(Bucket bucket)
    {
        if (pileton.TryTake(listtersPerSale))
        {
            wallet.Add(price);
        }

    }

}