using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UImanager : MonoBehaviour
{
    [Header("Botones")]
    public Button play;
    public Button cunfiguration;
    public Button exit;

    [Header("Paneles")]
    public GameObject cofigurationPanel;
    public GameObject gameplayPanel;
    public GameObject pausePanel;

    [Header("Elementos del canvas")]
    public TextMeshPro cronometer;
    public TextMeshPro coins;

    void Start()
    {
        
    }

    private void Quit()
    {
        Application.Quit();
    }
}
