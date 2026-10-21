
using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    [Header("Persecución")]
    public Transform player;
    public float velocidad = 2f;
    public float distanciaParada = 0.6f;

    [Header("Esquivar obstáculos")]
    public LayerMask obstacleLayers;
    public float distanciaDeteccion = 0.8f;

    [Header("Ataque")]
    public float danio = 10f;
    public float intervaloEntreGolpes = 1f;
    public float distanciaAtaque = 1.2f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerHealth playerHealth;

    private float siguienteGolpe = 0f;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        BuscarJugador();
    }

    void BuscarJugador()
    {
        if (player == null)
        {
            GameObject jugador =
                GameObject.FindGameObjectWithTag("Player");

            if (jugador != null)
                player = jugador.transform;
        }

        if (player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();

            if (playerHealth == null)
            {
                Debug.LogError(
                    name + ": el jugador no tiene PlayerHealth.",
                    gameObject
                );
            }
        }
    }

    void Update()
    {
        if (player == null || playerHealth == null)
            BuscarJugador();

        if (player == null)
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);

            return;
        }

        Vector2 diferencia = player.position - transform.position;
        float distancia = diferencia.magnitude;

        // El ataque se comprueba independientemente de la parada.
        if (distancia <= distanciaAtaque)
        {
            AtacarJugador();
        }

        // Si ya está cerca, no continúa avanzando.
        if (distancia <= distanciaParada)
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f);

            return;
        }

        Vector2 direccion = diferencia.normalized;
        Vector2 movimiento = direccion;

        RaycastHit2D obstaculo = Physics2D.Raycast(
            transform.position,
            direccion,
            distanciaDeteccion,
            obstacleLayers
        );

        if (obstaculo.collider != null)
        {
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
            else
            {
                movimiento = izquierda;
            }
        }

        transform.Translate(
            (Vector3)(movimiento * velocidad * Time.deltaTime),
            Space.World
        );

        if (animator != null)
            animator.SetFloat("Speed", movimiento.magnitude);

        if (spriteRenderer != null)
        {
            if (movimiento.x > 0.01f)
                spriteRenderer.flipX = false;
            else if (movimiento.x < -0.01f)
                spriteRenderer.flipX = true;
        }
    }

    void AtacarJugador()
    {
        if (!TutorialCombatManager.DanioHabilitado)
            return;

        if (playerHealth == null)
            return;

        if (Time.time >= siguienteGolpe)
        {
            playerHealth.RecibirDanio(danio);

            siguienteGolpe = Time.time + intervaloEntreGolpes;

            Debug.Log(
                name + " atacó al jugador e infligió " + danio + " de daño."
            );
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
    }
}
