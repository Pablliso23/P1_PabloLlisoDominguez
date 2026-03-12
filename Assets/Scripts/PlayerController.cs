using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 5f;
    public float sprintMultiplier = 1.5f;
    public float jumpForce = 10f;
    public int doubleJump = 2;

    private Rigidbody rb;
    private Vector3 movement;
    private Vector3 startPosition;
    private bool keydown = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        // IMPORTANTE: Guardamos la posición inicial para el Respawn
        startPosition = transform.position;
    }

    void Update()
    {
        float h = 0f;

        // Movimiento (Tu lógica original WASD + Flechas)
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1;

        // Lógica del Salto corregida
        if (!Keyboard.current.spaceKey.isPressed)
        {
            keydown = false;
        }

        if (Keyboard.current.spaceKey.isPressed && !keydown && doubleJump > 0)
        {
            // Resetear la velocidad vertical antes de saltar para que el segundo salto 
            // siempre tenga la misma fuerza, sin importar si vas cayendo.
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

            // Usamos ForceMode.Impulse para que sea instantáneo
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            doubleJump--;
            keydown = true;
        }

        movement = new Vector3(h, 0, 0).normalized;

        if (movement.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(movement);
        }
    }

    void FixedUpdate()
    {
        float speed = moveSpeed;

        if (Keyboard.current.leftShiftKey.isPressed)
        {
            speed *= sprintMultiplier;
        }

        // Aplicamos movimiento manteniendo la Y del Rigidbody
        rb.linearVelocity = new Vector3(
            movement.x * speed,
            rb.linearVelocity.y,
            0
        );
    }

    // El método que llamará el GameManager cuando perdamos una vida
    public void Respawn()
    {
        transform.position = startPosition;
        rb.linearVelocity = Vector3.zero; // Frenazo total al reaparecer
        rb.angularVelocity = Vector3.zero;
        doubleJump = 2; // Reset de saltos al morir
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Al tocar cualquier suelo, reseteamos saltos
        doubleJump = 2;
    }
}