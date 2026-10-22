using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    [Header("UI del Tutorial")]
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject continueButton;

    [Header("Configuracion de Practica")]
    public float tiempoPracticaAtaque = 5f;
    public float tiempoPracticaDash = 5f;

    private int etapa = 0;
    private bool tutorialTerminado = false;

    public bool BloqueaJugador
    {
        get
        {
            return !tutorialTerminado &&
                   (etapa == 0 || etapa == 2 || etapa == 3);
        }
    }

    void Start()
    {
        Time.timeScale = 0f;
        MostrarEtapa(0); // Iniciar con el mensaje de movimiento
    }

    void MostrarEtapa(int nuevaEtapa)
    {
        etapa = nuevaEtapa;

        switch (etapa)
        {
            case 0:
                // Paso 1: Movimiento
                tutorialText.text =
                    "¡Bienvenido a la mazmorra!\n\n" +
                    "Te puedes mover con WASD o las flechas del teclado.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 2:
                // Paso 2: Ataque (se muestra directamente tras el movimiento)
                tutorialText.text =
                    "¡Prepárate para combatir!\n\n" +
                    "Pulsa ESPACIO para atacar. Tendrás 5 segundos para practicar.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 3:
                // Paso 3: Dash
                tutorialText.text =
                    "¡Aprende a esquivar!\n\n" +
                    "Pulsa SHIFT para hacer un Dash y alejarte del peligro.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 4:
                // Fin del Tutorial
                tutorialTerminado = true;
                tutorialPanel.SetActive(false);
                Time.timeScale = 1f;
                Debug.Log("¡Tutorial completado! Que comience la batalla.");
                break;
        }
    }

    public void Continuar()
    {
        if (etapa == 0)
        {
            // En lugar de esperar distancia, pasa de una al tutorial de Ataque
            MostrarEtapa(2);
        }
        else if (etapa == 2)
        {
            // Comienza los 5 segundos de práctica de ataque
            StartCoroutine(PracticarAtaque());
        }
        else if (etapa == 3)
        {
            // Comienza los 5 segundos de práctica de Dash
            StartCoroutine(PracticarDash());
        }
    }

    IEnumerator PracticarAtaque()
    {
        etapa = 5; // Estado intermedio de práctica
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(tiempoPracticaAtaque);

        // Al terminar el tiempo de ataque, enseña el Dash
        MostrarEtapa(3);
    }

    IEnumerator PracticarDash()
    {
        etapa = 6; // Estado intermedio de práctica
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(tiempoPracticaDash);

        // Finaliza el tutorial
        MostrarEtapa(4);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}