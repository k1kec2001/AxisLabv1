using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float velocidad = 2f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (player == null)
            return;

        // Dirección hacia el jugador
        Vector2 direccion = (player.position - transform.position).normalized;

        // Moverse hacia el jugador
        transform.Translate(direccion * velocidad * Time.deltaTime);

        // Activar Idle o Walking
        animator.SetFloat("Speed", direccion.magnitude);

        // Flip horizontal
        if (direccion.x > 0)
        {
            // El jugador está a la derecha
            spriteRenderer.flipX = false;
        }
        else if (direccion.x < 0)
        {
            // El jugador está a la izquierda
            spriteRenderer.flipX = true;
        }
    }
}
