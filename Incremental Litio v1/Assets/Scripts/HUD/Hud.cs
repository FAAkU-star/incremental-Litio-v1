using UnityEngine;
using TMPro;

public class Hud : MonoBehaviour
{
    [SerializeField] private Bucket bucket;
    [SerializeField] private Pileton pileton;
    [SerializeField] private TMP_Text bucketText;
    [SerializeField] private TMP_Text piletonText;

    private void OnEnable()
    {
        bucket.Changed += Refresh; //me suscribo al evento Changed
        pileton.changed += Refresh;
    }
    
    private void OnDisable()
    {
        bucket.Changed -= Refresh; //me desuscribo del evento Changed
        pileton.changed -= Refresh;
    }

    private void Start() => Refresh(); 

    private void Refresh()
    {
        bucketText.text = $"Balde: {bucket.litters}/{bucket.Capacity}L";
        piletonText.text = $"Pileton: {pileton.litters}/{pileton.Capacity}L";
    }
}
