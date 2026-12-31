using NUnit.Framework;
using System;
using UnityEngine;

public class Pileton : MonoBehaviour, IInteractable
{
    [SerializeField] private int capacity = 100;
    public event Action changed; //evento que se dispara cuando cambia la cantidad de agua del pileton
    public int litters { get; private set; }
    public int Capacity => capacity;

    public void Interact(Bucket bucket)
    {
        int amount = bucket.Pour(capacity - litters); // saca el agua del balde y la pone en el pileton

        if (amount <= 0) return;
        litters += amount;
        changed?.Invoke();
    }

    //saca litros solo si hay suficientes
    public bool TryTake(int amount)
    {
        if (litters < amount) return false;
        {
            litters -= amount;
            changed?.Invoke();
            return true;
        }
    }
}
