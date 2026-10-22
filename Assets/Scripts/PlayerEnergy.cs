using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energia del jugador")]
    public float energiaMaxima = 100f;
    public float energiaActual = 100f;
    public float costoDash = 20f;

    [Header("Regeneración de Energía")]
    public float tasaRegeneracion = 10f;
    public float delayRegeneracion = 5f;
    private float timerRegeneracion = 0f;

    [Header("Barra azul")]
    public Image energyFill;

    [Header("Feedback por Código")]
    public Color colorNormal = Color.cyan;
    public Color colorSinEnergia = Color.red;
    private bool estaParpadeando = false;

    void Start()
    {
        energiaActual = energiaMaxima;
        if (energyFill != null) energyFill.color = colorNormal;
        ActualizarBarra();
    }

    void Update()
    {
        if (timerRegeneracion > 0f)
        {
            timerRegeneracion -= Time.deltaTime;
        }
        else if (energiaActual < energiaMaxima)
        {
            energiaActual += tasaRegeneracion * Time.deltaTime;
            energiaActual = Mathf.Min(energiaActual, energiaMaxima);
            ActualizarBarra();
        }
    }

    public bool UsarEnergia(float cantidad)
    {
        if (energiaActual < cantidad)
        {
            // Pestañeo rápido si no hay suficiente energía
            if (!estaParpadeando && energyFill != null)
            {
                StartCoroutine(ParpadearRojo());
            }
            return false;
        }

        energiaActual -= cantidad;
        timerRegeneracion = delayRegeneracion;
        ActualizarBarra();
        return true;
    }

    // Corrutina para cambiar el color por 0.15 segundos sin usar Animator
    private IEnumerator ParpadearRojo()
    {
        estaParpadeando = true;
        energyFill.color = colorSinEnergia;

        yield return new WaitForSeconds(0.15f);

        energyFill.color = colorNormal;
        estaParpadeando = false;
    }

    void ActualizarBarra()
    {
        if (energyFill != null)
        {
            energyFill.fillAmount = energiaActual / energiaMaxima;
        }
    }
}