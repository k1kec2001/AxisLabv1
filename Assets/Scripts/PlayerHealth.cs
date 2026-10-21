
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida del jugador")]
    public float vidaMaxima = 100f;
    public float vidaActual = 100f;

    [Header("Barra de vida del HUD")]
    public Image healthFill;

    private bool muerto = false;

    void Start()
    {
        vidaActual = vidaMaxima;
        ActualizarBarra();
    }

    public void RecibirDanio(float cantidad)
    {
        if (muerto || cantidad <= 0f)
            return;

        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima);

        ActualizarBarra();

        Debug.Log("El jugador recibió daño. Vida restante: " + vidaActual);

        if (vidaActual <= 0f)
        {
            Morir();
        }
    }

    void ActualizarBarra()
    {
        if (healthFill != null)
        {
            healthFill.fillAmount = vidaActual / vidaMaxima;
        }
    }

    void Morir()
    {
        muerto = true;
        Debug.Log("¡El jugador ha muerto!");

        // Por ahora detenemos el juego al llegar a cero de vida.
        Time.timeScale = 0f;
    }
}
