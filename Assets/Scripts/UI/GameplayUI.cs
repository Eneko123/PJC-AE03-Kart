using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour
{
    [Header("Datos")]
    public float cronoNum;
    public float coinNum;

    [Header("Elementos del canvas")]
    public TextMeshPro cronometer;
    public TextMeshPro coins;

    [Header("Paneles")]
    public GameObject pausePanel;
    public GameObject gameplayPanel;

    void Start()
    {
        Gameplay();
    }

    void Update() { }

    public void ActualizarCoins()
    {

    }

    public void CronometroInicio()
    {
        cronoNum = 0;
    }


    //Menus
    public void Pausa()
    {
       pausePanel.SetActive(false);

        Time.timeScale = 0f;
    }
    public void Gameplay()
    {
        pausePanel.SetActive(false);
        gameplayPanel.SetActive(true);

        Time.timeScale = 1f;
    }
}
