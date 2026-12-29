using System;
using UnityEngine;

public class Pump : MonoBehaviour, IInteractable
{
    //[SerializeField] private int MaxLitters = 10;
    //[SerializeField] int litters;
    [SerializeField] private float cooldown = 1.5f;
    private float nextInteractionTime = 0f;

    public void Interact (Bucket bucket)
    {
        if (Time.time < nextInteractionTime)
        {
            Debug.Log("Bomba en cooldown");
            return;
        }

        if (bucket.IsFull)
        {
            Debug.Log("Balde lleno");
            return;
        } 
        bucket.Fill();
        nextInteractionTime = Time.time + cooldown;
        Debug.Log($"Balde: {bucket.litters}");
        //litters++;
       // Debug.Log($"balde: {litters}/{MaxLitters}");
    }
}
