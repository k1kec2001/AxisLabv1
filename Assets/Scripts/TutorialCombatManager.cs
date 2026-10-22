using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Librería requerida para cambiar de escena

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

    [Header("Configuración de Cierre y Siguiente Escena")]
    public string nombreSiguienteEscena = "NombreDeTuEscena"; // Escribe aquí el nombre exacto de tu escena final
    public float tiempoDeEsperaTextos = 2.5f;

    private readonly List<Vector3> posiciones = new List<Vector3>();
    private readonly List<Quaternion> rotaciones = new List<Quaternion>();

    private bool mensajeMostrado = false;
    private bool segundaRondaIniciada = false;
    private bool tutorialFinalizado = false;
    private bool secuenciaFinalIniciada = false;

    // Control global del daño de los enemigos.
    public static bool DanioHabilitado = false;

    void Start()
    {
        DanioHabilitado = false;

        posiciones.Clear();
        rotaciones.Clear();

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
    }

    void Update()
    {
        // 1. Monitoreo para mostrar el mensaje de la primera ronda
        if (!tutorialFinalizado && !mensajeMostrado && !segundaRondaIniciada)
        {
            if (TodosEnemigosMuertos())
            {
                MostrarMensaje();
            }
            return;
        }

        // 2. Monitoreo para el final definitivo del tutorial (segunda ronda completada)
        if (tutorialFinalizado && !secuenciaFinalIniciada)
        {
            if (TodosEnemigosMuertos())
            {
                StartCoroutine(RutinaFinTutorial());
            }
        }
    }

    bool TodosEnemigosMuertos()
    {
        if (enemigos.Count == 0) return false;

        foreach (GameObject enemigo in enemigos)
        {
            if (enemigo != null) return false;
        }
        return true;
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
                boton.onClick.RemoveListener(IniciarSegundaRonda);
                boton.onClick.AddListener(IniciarSegundaRonda);
            }
        }

        Time.timeScale = 0f;
    }

    public void IniciarSegundaRonda()
    {
        if (!mensajeMostrado || segundaRondaIniciada || tutorialFinalizado)
            return;

        if (enemigoPrefab == null)
        {
            Debug.LogError("Asigna el Prefab del enemigo en el Inspector.");
            return;
        }

        segundaRondaIniciada = true;

        if (panelTutorial != null) panelTutorial.SetActive(false);
        if (botonContinuar != null) botonContinuar.SetActive(false);

        enemigos.Clear();

        for (int i = 0; i < posiciones.Count; i++)
        {
            GameObject nuevoEnemigo = Instantiate(
                enemigoPrefab,
                posiciones[i],
                rotaciones[i]
            );

            enemigos.Add(nuevoEnemigo);
        }

        DanioHabilitado = true;
        mensajeMostrado = false;
        tutorialFinalizado = true;
        segundaRondaIniciada = false;

        Time.timeScale = 1f;
    }

    // Corrutina para mostrar los mensajes finales y cargar la escena
    IEnumerator RutinaFinTutorial()
    {
        secuenciaFinalIniciada = true;

        if (botonContinuar != null)
            botonContinuar.SetActive(false);

        if (panelTutorial != null)
            panelTutorial.SetActive(true);

        // Primer mensaje
        if (textoTutorial != null)
            textoTutorial.text = "TUTORIAL COMPLETADO";

        yield return new WaitForSecondsRealtime(tiempoDeEsperaTextos);

        // Segundo mensaje
        if (textoTutorial != null)
            textoTutorial.text = "El fin de una guerra";

        yield return new WaitForSecondsRealtime(tiempoDeEsperaTextos);

        // Normalizar la escala de tiempo y cargar escena
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
        DanioHabilitado = false;
    }
}