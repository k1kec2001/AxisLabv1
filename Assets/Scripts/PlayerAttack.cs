using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Configuración de Ataque")]
    public Transform attackPoint;      
    public float attackRange = 0.5f;   
    public LayerMask enemyLayers;      
    public int attackDamage = 20;      
    public float attackOffset = 0.6f; // Distancia del ataque desde el centro del Player

    [Header("Tiempo entre Ataques")]
    public float attackRate = 2f;      
    private float nextAttackTime = 0f;

    [Header("Componentes")]
    public Animator animator;          

    // Dirección hacia la que mira el personaje (por defecto a la derecha: 1, 0)
    private Vector2 attackDirection = Vector2.right; 

    void Update()
    {
        // 1. Capturar la dirección del jugador según las teclas de movimiento
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Si el jugador se está moviendo, actualizamos la última dirección de dirección
        if (moveX != 0 || moveY != 0)
        {
            attackDirection = new Vector2(moveX, moveY).normalized;
            UpdateAttackPointPosition();
        }

        // 2. Control de disparo del ataque
        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    void UpdateAttackPointPosition()
    {
        if (attackPoint != null)
        {
            // Mueve el AttackPoint dinámicamente alrededor del Player en la dirección actual
            attackPoint.localPosition = attackDirection * attackOffset;
        }
    }

    void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack"); 
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(attackDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}