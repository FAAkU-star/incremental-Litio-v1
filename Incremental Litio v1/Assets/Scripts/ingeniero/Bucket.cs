using Unity.VisualScripting;
using UnityEngine;

public class Bucket : MonoBehaviour
{
    [SerializeField] private int capacity = 10;

    public int litters { get; private set; } // otros scripts pueden leerlo pero no modificarlo
    public bool IsFull => litters >= capacity; 

    public void Fill()
    {
        if(!IsFull) litters++;
    }
    //saca el agua del balde y devuelve la cantidad de agua que habia

    public int Pour(int MaxAmount)
    {
        int Amount = Mathf.Min(litters, MaxAmount);
        litters -= Amount;
        return Amount;
    }
}
