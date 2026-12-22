using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    [Header("Datos")]
    public float tiempoInicial;
    [SerializeField] private bool cuentaRegresiva = false;
    private float tiempoActual;
    private bool estaCorriendo = true;

    [Header("Elementos del canvas")]
    public TMP_Text cronometer;
    public TMP_Text coins;
    public TMP_Text vueltas;
    public TMP_InputField nombre;
    public Button back;
    public Button continuar;
    public Button guardarBoton;

    [Header("Paneles")]
    public GameObject pausePanel;
    public GameObject gameplayPanel;
    public GameObject victPanel;

    void Start()
    {
        back.onClick.AddListener(VolverMenuInicial);
        continuar.onClick.AddListener(Gameplay);
        guardarBoton.onClick.AddListener(GuardarNombreYSalir);

        tiempoActual = cuentaRegresiva ? tiempoInicial : 0f;
        ActualizarCronometro(tiempoActual);
        Gameplay();
    }

    void Update()
    {
        if (!estaCorriendo) return;

        if (cuentaRegresiva)
        {
            tiempoActual -= Time.deltaTime;
            if (tiempoActual <= 0f)
            {
                tiempoActual = 0f;
                estaCorriendo = false;
                Debug.Log("Se acabó el tiempo");
            }
        }
        else tiempoActual += Time.deltaTime;

        ActualizarCronometro(tiempoActual);
    }

    private void ActualizarCronometro(float tiempo)
    {
        int minutos = Mathf.FloorToInt(tiempo / 60f);
        int segundos = Mathf.FloorToInt(tiempo % 60f);
        cronometer.text = $"{minutos:00}:{segundos:00}";
    }

    public void VolverMenuInicial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Pausa()
    {
        pausePanel.SetActive(true);
        estaCorriendo = false;
        Time.timeScale = 0f;
    }

    public void Gameplay()
    {
        pausePanel.SetActive(false);
        gameplayPanel.SetActive(true);
        victPanel.SetActive(false);
        estaCorriendo = true;
        Time.timeScale = 1f;
    }

    public void Win()
    {
        pausePanel.SetActive(false);
        gameplayPanel.SetActive(false);
        victPanel.SetActive(true);
        estaCorriendo = false;
        Time.timeScale = 0f;
    }

    public void ActualizarVueltas(int actual, int total)
    {
        vueltas.text = $"Vuelta {actual}/{total}";
    }

    public void CarreraTerminada()
    {
        estaCorriendo = false;
        DatosGuardado.Instancia.GuardarTiempo(tiempoActual, cronometer.text);
        Win();
    }

    private void GuardarNombreYSalir()
    {
        DatosGuardado.Instancia.GuardarNombre(nombre.text);
        DatosGuardado.Instancia.AgregarAlRanking();
        VolverMenuInicial();
    }
}