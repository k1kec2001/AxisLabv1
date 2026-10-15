
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaDash = 12f;
    public float duracionDash = 0.15f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerEnergy playerEnergy;

    private bool haciendoDash = false;
    private Vector2 movimiento;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerEnergy = GetComponent<PlayerEnergy>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        movimiento = Vector2.zero;

        // Movimiento vertical
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movimiento.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movimiento.y -= 1;

        // Movimiento horizontal
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movimiento.x -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movimiento.x += 1;

        movimiento = movimiento.normalized;

        // Girar el personaje
        if (movimiento.x > 0)
            spriteRenderer.flipX = true;
        else if (movimiento.x < 0)
            spriteRenderer.flipX = false;

        // Movimiento normal
        if (!haciendoDash)
        {
            transform.Translate(
                movimiento * velocidad * Time.deltaTime
            );
        }

        // Idle / Walking
        animator.SetFloat("Speed", movimiento.magnitude);

        // Dash con SHIFT y consumo de energía
        if ((Keyboard.current.leftShiftKey.wasPressedThisFrame ||
             Keyboard.current.rightShiftKey.wasPressedThisFrame) &&
            !haciendoDash &&
            movimiento != Vector2.zero)
        {
            if (playerEnergy != null &&
                playerEnergy.UsarEnergia(playerEnergy.costoDash))
            {
                StartCoroutine(Dash());
            }
        }

        // Ataque con ESPACIO
        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            !haciendoDash)
        {
            animator.SetTrigger("Attack");
        }
    }

    IEnumerator Dash()
    {
        haciendoDash = true;

        animator.SetTrigger("Dash");

        Vector2 direccion = movimiento;
        float tiempo = 0f;

        while (tiempo < duracionDash)
        {
            transform.Translate(
                direccion * fuerzaDash * Time.deltaTime
            );

            tiempo += Time.deltaTime;
            yield return null;
        }

        haciendoDash = false;
    }
}
