using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference Movement;
    [SerializeField] private float walkSpeed = 1f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); //Inicializar rigidbody 2D
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked; //Ocultar ratón
        Movement.action.Enable();
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None; //Mostrar ratón
        Movement.action.Disable();
    }

    private void Update()
    {
        Vector2 movementInput = Movement.action.ReadValue<Vector2>(); //Lee el valor (que sorpresa)

        //Este if else hará que un eje tenga prioridad sobre el otro en vez de dejar que se mueva en ambos ejes
        if (movementInput.x != 0)
        {
            rb.linearVelocity = new Vector2(walkSpeed * movementInput.x, 0); //Recordar poner el vector2 para un futuro
        }
        else if (movementInput.y != 0)
        {
            rb.linearVelocity = new Vector2(0, walkSpeed * movementInput.y);
        }
        else rb.linearVelocity = Vector2.zero; //Esto hace que no se mueva después de saltar
    }
}