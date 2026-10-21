
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class TutorialCombatManager : MonoBehaviour
{
    [Header("Enemigos de la primera ronda")]
    public List<GameObject> enemigos = new List<GameObject>();

    [Header("Prefab del enemigo")]
    public GameObject enemigoPrefab;

    [Header("Mensaje del tutorial")]
    public GameObject panelTutorial;
    public TMP_Text textoTutorial;
    public GameObject botonContinuar;

    private readonly List<Vector3> posiciones = new List<Vector3>();
    private readonly List<Quaternion> rotaciones = new List<Quaternion>();

    private bool mensajeMostrado = false;
    private bool segundaRondaIniciada = false;
    private bool tutorialFinalizado = false;

    // Control global del daño de los enemigos.
    public static bool DanioHabilitado = false;

    void Start()
    {
        // Al comenzar el juego, el daño está desactivado.
        DanioHabilitado = false;

        posiciones.Clear();
        rotaciones.Clear();

        // Guardar las posiciones originales de los enemigos.
        foreach (GameObject enemigo in enemigos)
        {
            if (enemigo != null)
            {
                posiciones.Add(enemigo.transform.position);
                rotaciones.Add(enemigo.transform.rotation);
            }
        }

        if (panelTutorial != null)
            panelTutorial.SetActive(false);

        Debug.Log(
            "TutorialCombatManager iniciado. Enemigos registrados: "
            + posiciones.Count
        );
    }

    void Update()
    {
        // No mostrar más mensajes después de la primera ronda.
        if (tutorialFinalizado ||
            mensajeMostrado ||
            segundaRondaIniciada)
        {
            return;
        }

        if (enemigos.Count == 0)
            return;

        // Esperar hasta que todos los enemigos sean eliminados.
        foreach (GameObject enemigo in enemigos)
        {
            if (enemigo != null)
                return;
        }

        MostrarMensaje();
    }

    void MostrarMensaje()
    {
        mensajeMostrado = true;

        if (panelTutorial != null)
            panelTutorial.SetActive(true);

        if (textoTutorial != null)
        {
            textoTutorial.text =
                "¡Listo, intentémoslo de nuevo!\n\n" +
                "Pero intenta no morir. Recuerda que los enemigos " +
                "también pueden golpearte.";
        }

        if (botonContinuar != null)
        {
            botonContinuar.SetActive(true);

            Button boton = botonContinuar.GetComponent<Button>();

            if (boton != null)
            {
                // Evitar conexiones duplicadas.
                boton.onClick.RemoveListener(IniciarSegundaRonda);
                boton.onClick.AddListener(IniciarSegundaRonda);
            }
        }

        Time.timeScale = 0f;

        Debug.Log("Primera ronda completada. Mostrando mensaje.");
    }

    public void IniciarSegundaRonda()
    {
        Debug.Log("Iniciar segunda ronda fue llamado.");

        if (!mensajeMostrado ||
            segundaRondaIniciada ||
            tutorialFinalizado)
        {
            return;
        }

        if (enemigoPrefab == null)
        {
            Debug.LogError(
                "Asigna el Prefab del enemigo en el Inspector."
            );
            return;
        }

        segundaRondaIniciada = true;

        if (panelTutorial != null)
            panelTutorial.SetActive(false);

        if (botonContinuar != null)
            botonContinuar.SetActive(false);

        // Eliminar referencias a los enemigos derrotados.
        enemigos.Clear();

        // Crear la segunda ronda en las posiciones originales.
        for (int i = 0; i < posiciones.Count; i++)
        {
            GameObject nuevoEnemigo = Instantiate(
                enemigoPrefab,
                posiciones[i],
                rotaciones[i]
            );

            enemigos.Add(nuevoEnemigo);
        }

        // Activar el daño únicamente en la segunda ronda.
        DanioHabilitado = true;

        // Evitar que aparezcan más mensajes o rondas.
        mensajeMostrado = false;
        tutorialFinalizado = true;
        segundaRondaIniciada = false;

        Time.timeScale = 1f;

        Debug.Log("Segunda ronda iniciada. Daño habilitado.");
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        DanioHabilitado = false;
    }
}
