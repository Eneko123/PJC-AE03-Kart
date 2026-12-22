using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class MenuUI : MonoBehaviour
{
    [Header("Botones")]
    public Button play;
    public Button cunfiguration;
    public Button ranking;
    public Button backC;
    public Button backR;
    public Button exit;

    [Header("Paneles")]
    public GameObject inicioPanel;
    public GameObject cofigurationPanel;
    public GameObject rankingPanel;

    [Header("Elementos Extras")]
    public Slider sonidojuego;
    private float tiempoR;
    private const string MasterVolumeKey = "MasterVolume";

    [Header("Ranking")]
    public TMP_Text listaranking;


    void Start()
    {
        //asignacion a cada boton
        exit.onClick.AddListener(Quit);
        play.onClick.AddListener(Game);
        cunfiguration.onClick.AddListener(AbirConfiguracion);
        ranking.onClick.AddListener(AbirRanking);
        backC.onClick.AddListener(AbirInicio);
        backR.onClick.AddListener(AbirInicio);

        SliderSonido();
        AbirInicio();
    }

    //extras
    public void SliderSonido()
    {
        float savedVolume = PlayerPrefs.GetFloat(MasterVolumeKey, 1f);
        AudioListener.volume = savedVolume;

        if (sonidojuego != null)
        {
            sonidojuego.value = savedVolume;
            sonidojuego.onValueChanged.AddListener(ConfigurarSonido);
        }
    }
    public void ConfigurarSonido(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterVolumeKey, AudioListener.volume);
    }

    //Cambios de menus
    public void AbirInicio()
    {
        inicioPanel.SetActive(true);
        cofigurationPanel.SetActive(false);
        rankingPanel.SetActive(false);
    }
    public void AbirConfiguracion()
    {
        inicioPanel.SetActive(false);
        cofigurationPanel.SetActive(true);
        rankingPanel.SetActive(false);
    }
    public void AbirRanking()
    {
        inicioPanel.SetActive(false);
        cofigurationPanel.SetActive(false);
        rankingPanel.SetActive(true);
        MostrarRanking();
    }

    private void MostrarRanking()
    {
        var entradas = DatosGuardado.Instancia.CargarRanking();
        if (entradas.Count == 0)
        {
            listaranking.text = "Aún no hay tiempos";
            return;
        }

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < entradas.Count; i++)
            sb.AppendLine($"{i + 1}. {entradas[i].nombre}  -  {entradas[i].texto}");
        listaranking.text = sb.ToString();
    }

    //Gestion fuera del menu
    private void Game()
    {
        SceneManager.LoadScene("Nivel");
    }
    private void Quit()
    {
        Application.Quit();
    }
}
