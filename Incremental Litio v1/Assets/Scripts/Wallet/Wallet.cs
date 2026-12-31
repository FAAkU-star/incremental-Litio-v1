using System;
using System.Reflection.Emit;
using TMPro;
using UnityEngine;

public class Wallet : MonoBehaviour
{
    public event Action Changed;
    public int Money { get; private set; }

    public void Add (int amount)
    {
        Money += amount;
        Changed?.Invoke();
    }

    public bool TrySpend (int amount)
    {
        if (Money < amount) return false;
        Money -= amount;
        Changed?.Invoke();
        return true;
    }
}
