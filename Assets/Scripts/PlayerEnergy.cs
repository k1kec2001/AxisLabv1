
using UnityEngine;
using UnityEngine.UI;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energia del jugador")]
    public float energiaMaxima = 100f;
    public float energiaActual = 100f;
    public float costoDash = 20f;

    [Header("Barra azul")]
    public Image energyFill;

    void Start()
    {
        energiaActual = energiaMaxima;
        ActualizarBarra();
    }

    public bool UsarEnergia(float cantidad)
    {
        // No permite usar energía si no hay suficiente
        if (energiaActual < cantidad)
            return false;

        energiaActual -= cantidad;
        ActualizarBarra();

        return true;
    }

    void ActualizarBarra()
    {
        if (energyFill != null)
        {
            energyFill.fillAmount =
                energiaActual / energiaMaxima;
        }
    }
}
