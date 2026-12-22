using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    // Arrastra aquí tus textos del Canvas
    public TMP_Text coinText;
    public TMP_Text rankingText;
    public string prefijo = "Monedas: ";
    public int puestosRanking = 5;

    private int coins = 0;
    private bool partidaTerminada = false;
    private List<int> ranking = new List<int>();
    private string rutaArchivo;

    void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        Instance = this;
        rutaArchivo = Path.Combine(Application.persistentDataPath, "ranking.txt");
    }

    async void Start()
    {
        // Las monedas siempre empiezan en 0, solo se carga el ranking
        UpdateUI();
        await CargarRanking();
        //MostrarRanking();
    }

    public void AddCoins(int amount)
    {
        // Después de cruzar la meta ya no se suman monedas
        if (partidaTerminada) return;
        coins += amount;
        UpdateUI();
    }

    // Lo llama la meta al terminar la última vuelta
    public async void CircuitoTerminado()
    {
        Debug.Log("[Carrera] Circuito terminado con " + coins + " monedas");
        await RegistrarPuntuacion();
    }

    // Botón de reiniciar: no guarda nada, solo recarga la escena.
    // Si el circuito ya se terminó, la puntuación ya estaba guardada.
    public void NuevaPartida()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Botón opcional para vaciar el ranking
    public async void BorrarRanking()
    {
        ranking.Clear();
        await GuardarRanking();
        //MostrarRanking();
    }

    private async Task RegistrarPuntuacion()
    {
        // Evita registrar la misma carrera dos veces
        if (partidaTerminada) return;
        partidaTerminada = true;

        int puesto = InsertarEnRanking(coins);
        if (puesto > 0)
        {
            Debug.Log("[Ranking] ¡Nuevo récord! " + coins + " monedas, puesto " + puesto);
            await GuardarRanking();
        }
        else
        {
            Debug.Log("[Ranking] " + coins + " monedas, no entra en el ranking");
        }

        //MostrarRanking();
    }

    // Devuelve el puesto conseguido (1, 2, 3...) o 0 si no entra
    private int InsertarEnRanking(int puntos)
    {
        if (puntos <= 0) return 0;

        int i = 0;
        while (i < ranking.Count && ranking[i] >= puntos)
            i++;

        if (i >= puestosRanking) return 0;

        ranking.Insert(i, puntos);
        if (ranking.Count > puestosRanking)
            ranking.RemoveAt(ranking.Count - 1);

        return i + 1;
    }

    private async Task GuardarRanking()
    {
        try
        {
            // Una puntuación por línea, de mayor a menor.
            // La escritura se espera sin bloquear el hilo principal.
            string texto = string.Join("\n", ranking);
            await File.WriteAllTextAsync(rutaArchivo, texto, destroyCancellationToken);
            Debug.Log("[Ranking] Guardado en " + rutaArchivo);
        }
        catch (OperationCanceledException)
        {
            // Se ha parado el Play o cambiado de escena a mitad de guardar
        }
        catch (Exception e)
        {
            Debug.LogWarning("[Ranking] Error al guardar: " + e.Message);
        }
    }

    private async Task CargarRanking()
    {
        ranking.Clear();
        if (!File.Exists(rutaArchivo)) return;

        try
        {
            string[] lineas = await File.ReadAllLinesAsync(rutaArchivo, destroyCancellationToken);
            foreach (string linea in lineas)
            {
                if (int.TryParse(linea, out int valor))
                    ranking.Add(valor);
            }
            ranking.Sort((a, b) => b.CompareTo(a));
        }
        catch (OperationCanceledException) { }
        catch (Exception e)
        {
            Debug.LogWarning("[Ranking] Error al cargar: " + e.Message);
        }
    }

    private void UpdateUI()
    {
        if (coinText != null)
            coinText.text = prefijo + coins;
    }

    private void MostrarRanking()
    {
        if (rankingText == null) return;

        string texto = "RANKING\n";
        for (int i = 0; i < puestosRanking; i++)
        {
            string valor = i < ranking.Count ? ranking[i].ToString() : "-";
            texto += (i + 1) + ". " + valor + "\n";
        }
        rankingText.text = texto;
    }
}