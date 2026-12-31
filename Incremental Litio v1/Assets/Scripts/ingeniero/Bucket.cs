using System;
using Unity.VisualScripting;
using UnityEngine;

public class Bucket : MonoBehaviour
{
    [SerializeField] private int capacity = 10;

    public event Action Changed; //evento que se dispara cuando cambia la cantidad de agua del balde
    public int litters { get; private set; } // otros scripts pueden leerlo pero no modificarlo
    public int Capacity => capacity; // otros scripts pueden leerlo pero no modificarlo
    public bool IsFull => litters >= capacity; 

    public void Fill()
    {
        if(IsFull) return;
        litters++;
        Changed?.Invoke(); //dispara el evento Changed si hay suscriptores
    }

    public void Upgrade(int extra)
    {
        capacity += extra;
        Changed?.Invoke();
    }

    //saca el agua del balde y devuelve la cantidad de agua que habia
    public int Pour(int MaxAmount)
    {
        int Amount = Mathf.Min(litters, MaxAmount);
        litters -= Amount;
        Changed?.Invoke(); 
        return Amount;
    }


}
