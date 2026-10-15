
using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float velocidad = 2f;
    public float distanciaParada = 0.6f;

    [Header("Esquivar obstaculos")]
    public LayerMask obstacleLayers;
    public float distanciaDeteccion = 0.8f;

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
        {
            animator.SetFloat("Speed", 0f);
            return;
        }

        Vector2 diferencia = player.position - transform.position;
        float distancia = diferencia.magnitude;

        // Si esta cerca del jugador, se detiene
        if (distancia <= distanciaParada)
        {
            animator.SetFloat("Speed", 0f);
            return;
        }

        Vector2 direccion = diferencia.normalized;
        Vector2 movimiento = direccion;

        // Detectar un obstaculo delante
        RaycastHit2D obstaculo = Physics2D.Raycast(
            transform.position,
            direccion,
            distanciaDeteccion,
            obstacleLayers
        );

        if (obstaculo.collider != null)
        {
            // Direcciones laterales para rodear el obstaculo
            Vector2 izquierda = new Vector2(-direccion.y, direccion.x);
            Vector2 derecha = -izquierda;

            RaycastHit2D bloqueoIzq = Physics2D.Raycast(
                transform.position,
                izquierda,
                distanciaDeteccion,
                obstacleLayers
            );

            RaycastHit2D bloqueoDer = Physics2D.Raycast(
                transform.position,
                derecha,
                distanciaDeteccion,
                obstacleLayers
            );

            if (bloqueoIzq.collider == null &&
                bloqueoDer.collider != null)
            {
                movimiento = izquierda;
            }
            else if (bloqueoDer.collider == null &&
                     bloqueoIzq.collider != null)
            {
                movimiento = derecha;
            }
            else if (bloqueoIzq.collider == null &&
                     bloqueoDer.collider == null)
            {
                // Si ambos lados estan libres, elegir uno
                movimiento = izquierda;
            }
            else
            {
                // Si ambos lados estan bloqueados, intentar avanzar
                // lateralmente hacia el lado menos despejado
                movimiento = izquierda;
            }
        }

        // Mover al enemigo
        transform.Translate(
            (Vector3)(movimiento * velocidad * Time.deltaTime),
            Space.World
        );

        // Idle / Walking segun el movimiento real
        animator.SetFloat("Speed", movimiento.magnitude);

        // El sprite original mira hacia la derecha
        if (movimiento.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (movimiento.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(
            transform.position,
            (player != null
                ? (player.position - transform.position).normalized
                : Vector3.right) * distanciaDeteccion
        );
    }
}
