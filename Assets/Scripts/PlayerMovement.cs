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
    private bool haciendoDash = false;
    private Vector2 movimiento;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        movimiento = Vector2.zero;

        // Movimiento vertical
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
            movimiento.y += 1;

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            movimiento.y -= 1;

        // Movimiento horizontal
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            movimiento.x -= 1;

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            movimiento.x += 1;

        // Evita que el movimiento diagonal sea más rápido
        movimiento = movimiento.normalized;

        // Flip horizontal
        if (movimiento.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movimiento.x < 0)
        {
            spriteRenderer.flipX = false;
        }

        // Movimiento normal
        if (!haciendoDash)
        {
            transform.Translate(movimiento * velocidad * Time.deltaTime);
        }

        // Idle / Walking
        animator.SetFloat("Speed", movimiento.magnitude);

        // Dash
        if ((Keyboard.current.leftShiftKey.wasPressedThisFrame ||
             Keyboard.current.rightShiftKey.wasPressedThisFrame) &&
             !haciendoDash &&
             movimiento != Vector2.zero)
        {
            StartCoroutine(Dash());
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
            transform.Translate(direccion * fuerzaDash * Time.deltaTime);

            tiempo += Time.deltaTime;
            yield return null;
        }

        haciendoDash = false;
    }
}