using UnityEngine;

public class Pileton : MonoBehaviour, IInteractable
{
    [SerializeField] private int capacity = 100;
    private int litters;

    public void Interact(Bucket bucket)
    {
        litters += bucket.Pour(capacity - litters); // saca el agua del balde y la pone en el pileton
        Debug.Log($"Pileton: {litters}/{capacity}- Balde: {bucket.litters}");
    }
}
