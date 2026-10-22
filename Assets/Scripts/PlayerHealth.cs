using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Salud del Jugador")]
    public float vidaMaxima = 100f;
    public float vidaActual = 100f;
    public Image healthFill;

    [Header("UI de Muerte")]
    public GameObject panelMuerte;
    public TMP_Text textoMuerte;
    public Button botonReintentar;

    [Header("Configuración de Respawn")]
    public Transform puntoRespawn; // Posición de reaparición (opcional)
    public float tiempoInmunidadRespawn = 3f; // Tiempo en el que no recibe daño al revivir

    private Vector3 posicionInicial;
    private bool estaMuerto = false;
    private Collider2D playerCollider;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        vidaActual = vidaMaxima;
        posicionInicial = transform.position;
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (panelMuerte != null)
            panelMuerte.SetActive(false);

        // Conectar el botón de reintentar por código si se asignó en el Inspector
        if (botonReintentar != null)
        {
            botonReintentar.onClick.RemoveListener(Respawnear);
            botonReintentar.onClick.AddListener(Respawnear);
        }

        ActualizarBarra();
    }

    public void RecibirDanio(float cantidad)
    {
        if (estaMuerto) return;

        // Si el daño global está desactivado (ej: durante respawn o tutorial), ignora el golpe
        if (!TutorialCombatManager.DanioHabilitado) return;

        vidaActual -= cantidad;
        ActualizarBarra();

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        estaMuerto = true;

        // 1. Mostrar Panel de Muerte con el mensaje
        if (panelMuerte != null)
        {
            panelMuerte.SetActive(true);
            
            if (textoMuerte != null)
            {
                textoMuerte.text = "Casi lo tienes. Recuerda esquivar, atacar y retroceder para evitar morir.";
            }
        }

        // 2. Desactivar daño global de enemigos inmediatamente
        TutorialCombatManager.DanioHabilitado = false;

        // 3. Desactivar colisiones del jugador temporalmente
        if (playerCollider != null) playerCollider.enabled = false;

        // Pausar el juego para que el jugador lea el mensaje
        Time.timeScale = 0f;
    }

    public void Respawnear()
    {
        // Despausar el tiempo
        Time.timeScale = 1f;

        // Ocultar panel de muerte
        if (panelMuerte != null)
            panelMuerte.SetActive(false);

        // Mover al jugador al punto inicial o de respawn
        transform.position = (puntoRespawn != null) ? puntoRespawn.position : posicionInicial;

        // Restaurar salud
        vidaActual = vidaMaxima;
        ActualizarBarra();

        // Iniciar estado de reaparición sin daño
        StartCoroutine(RutinaInmunidadRespawn());
    }

    IEnumerator RutinaInmunidadRespawn()
    {
        // Reactivar colisionador
        if (playerCollider != null) playerCollider.enabled = true;

        // Efecto visual: parpadeo suave durante el tiempo de inmunidad
        float tiempo = 0f;
        while (tiempo < tiempoInmunidadRespawn)
        {
            if (spriteRenderer != null)
                spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(0.15f);
            tiempo += 0.15f;
        }

        // Asegurar que el Sprite quede visible al finalizar
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        // Reactivar el daño global para los enemigos
        TutorialCombatManager.DanioHabilitado = true;
        estaMuerto = false;
    }

    void ActualizarBarra()
    {
        if (healthFill != null)
        {
            healthFill.fillAmount = vidaActual / vidaMaxima;
        }
    }
}