using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 15f;
    [SerializeField] private InputAction moveAction;
    private Rigidbody2D body;
    private float direction;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        direction = moveAction.ReadValue<Vector2>().x;
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void FixedUpdate()
    {
        body.linearVelocity = new Vector2 (direction * speed, body.linearVelocity.y);
    }
}
