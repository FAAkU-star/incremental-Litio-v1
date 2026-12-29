using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private InputAction interacAction;
    private IInteractable current; //lo que tiene cerca

    private void OnEnable() => interacAction.Enable();
    private void OnDisable() => interacAction.Disable();
    private Bucket bucket;


    private void Awake() => bucket = GetComponent<Bucket>();
    private void Update()
    {
        if (current != null && interacAction.WasPressedThisFrame())
            current.Interact(bucket);
    }

    //Detectar colisiones con el trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable found = other.GetComponentInParent<IInteractable>();

        if (found != null)
            current = found;
    }

    //y cuando se salga del trigger, dejar de interactuar
    private void OnTriggerExit2D(Collider2D other)
    {
        IInteractable found = other.GetComponentInParent<IInteractable>();

        if (found != null && found == current)
            current = null;
    }
}
