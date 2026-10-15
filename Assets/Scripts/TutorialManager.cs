
using UnityEngine;
using TMPro;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    public GameObject tutorialPanel;
    public TMP_Text tutorialText;
    public GameObject continueButton;
    public Transform player;
    public Transform enemy;

    [Header("Configuracion")]
    public float distanciaEnemigo = 2.5f;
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
        MostrarEtapa(0);
    }

    void Update()
    {
        // Esperar a que el jugador se acerque al enemigo
        if (tutorialTerminado || etapa != 1)
            return;

        if (player != null && enemy != null)
        {
            float distancia = Vector2.Distance(
                player.position,
                enemy.position
            );

            if (distancia <= distanciaEnemigo)
            {
                MostrarEtapa(2);
            }
        }
    }

    void MostrarEtapa(int nuevaEtapa)
    {
        etapa = nuevaEtapa;

        switch (etapa)
        {
            case 0:
                tutorialText.text =
                    "¡Bienvenido a la mazmorra!\n\n" +
                    "Te puedes mover con WASD o las flechas del teclado.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 1:
                tutorialPanel.SetActive(false);
                Time.timeScale = 1f;
                break;

            case 2:
                tutorialText.text =
                    "¡Cuidado! Pulsa ESPACIO para atacar.\n\n" +
                    "Practica tu ataque cuando pulses CONTINUAR.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 3:
                tutorialText.text =
                    "¡Ahora aprende a esquivar!\n\n" +
                    "Pulsa SHIFT para hacer un Dash y alejarte del peligro.";

                tutorialPanel.SetActive(true);
                continueButton.SetActive(true);
                Time.timeScale = 0f;
                break;

            case 4:
                tutorialTerminado = true;
                tutorialPanel.SetActive(false);
                Time.timeScale = 1f;
                Debug.Log("¡Tutorial completado!");
                break;
        }
    }

    public void Continuar()
    {
        if (etapa == 0)
        {
            // Termina la introducción y permite moverse
            MostrarEtapa(1);
        }
        else if (etapa == 2)
        {
            // Comienza la práctica de ataque
            StartCoroutine(PracticarAtaque());
        }
        else if (etapa == 3)
        {
            // Comienza la práctica de Dash
            StartCoroutine(PracticarDash());
        }
    }

    IEnumerator PracticarAtaque()
    {
        // Evitar que se pulse varias veces
        etapa = 5;
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(tiempoPracticaAtaque);

        // Al terminar los 5 segundos, enseñar el Dash
        MostrarEtapa(3);
    }

    IEnumerator PracticarDash()
    {
        etapa = 6;
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(tiempoPracticaDash);

        // Terminar el tutorial
        MostrarEtapa(4);
    }

    public void AtaqueRealizado()
    {
        // El jugador puede atacar durante su tiempo de práctica.
        Debug.Log("Ataque realizado.");
    }

    public void DashRealizado()
    {
        // No avanzar automáticamente: el tiempo controla la etapa.
        Debug.Log("Dash realizado.");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
