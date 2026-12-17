using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameplayUI : MonoBehaviour
{
    [Header("Datos")]
    public float tiempoInicial;
    public float coinNum;
    public string datostiempoguardar;
    [SerializeField] private bool cuentaRegresiva = false;
    private float tiempoActual;
    private bool estaCorriendo = true;


    [Header("Elementos del canvas")]
    public TMP_Text cronometer;
    public TMP_Text coins;
    public Button back;
    public Button continuar;
    public TMP_Text vueltas;

    [Header("Paneles")]
    public GameObject pausePanel;
    public GameObject gameplayPanel;


    void Start()
    {
        back.onClick.AddListener(VoverMenuInicial);
        continuar.onClick.AddListener(Gameplay);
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
                Debug.Log("Pasan cosas, y la persona que juega es muy mala"); 
            }
        }
        else
        {
            tiempoActual += Time.deltaTime;
        }

        ActualizarCronometro(tiempoActual);
    }

    public void ActualizarCoins()
    {

    }

    private void ActualizarCronometro(float tiempo)
    {
        int minutos = Mathf.FloorToInt(tiempo / 60f);
        int segundos = Mathf.FloorToInt(tiempo % 60f);

        cronometer.text = $"{minutos:00}:{segundos:00}";
    }
    public void VoverMenuInicial()
    {
        SceneManager.LoadScene("MainMenu");
    }


    //Menus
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
        estaCorriendo = true;

        Time.timeScale = 1f;
    }

    public void ActualizarVueltas(int actual, int total)
    {
        vueltas.text = $"Vuelta {actual}/{total}";
    }

    public void CarreraTerminada()
    {
        datostiempoguardar = cronometer.text; //guardamos el cronometro para luego pasarle
        estaCorriendo = false; 
    }
}
