using System;
using System.Collections.Generic;
using UnityEngine;

public class DatosGuardado : MonoBehaviour
{
    [Header("El manager")]
    public static DatosGuardado Instancia { get; private set; }

    [Header("Datos de guardado")]
    private string tiempoTexto = "--:--";
    private float tiempoSegundos;
    private string nombreJugador = "Jugador";

    public string TiempoTexto => tiempoTexto;
    public float TiempoSegundos => tiempoSegundos;
    public string NombreJugador => nombreJugador;

    [Header("Para el ranking")]
    private const string RankingKey = "RankingTiempos";
    private const int MaxEntradas = 10;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        DontDestroyOnLoad(transform.root.gameObject);
    }

    public void GuardarTiempo(float segundos, string texto)
    {
        tiempoSegundos = segundos;
        tiempoTexto = texto;
    }

    public void GuardarNombre(string nombre)
    {
        nombreJugador = string.IsNullOrWhiteSpace(nombre) ? "Jugador" : nombre.Trim();
    }

    public List<EntradaRanking> CargarRanking()
    {
        string json = PlayerPrefs.GetString(RankingKey, "");
        if (string.IsNullOrEmpty(json)) return new List<EntradaRanking>();
        var lista = JsonUtility.FromJson<ListaRanking>(json);
        return lista != null ? lista.entradas : new List<EntradaRanking>();
    }

    public void AgregarAlRanking()
    {
        var entradas = CargarRanking();
        entradas.Add(new EntradaRanking
        {
            nombre = nombreJugador,
            segundos = tiempoSegundos,
            texto = tiempoTexto
        });

        // menor tiempo = mejor
        entradas.Sort((a, b) => a.segundos.CompareTo(b.segundos));
        if (entradas.Count > MaxEntradas)
            entradas.RemoveRange(MaxEntradas, entradas.Count - MaxEntradas);

        PlayerPrefs.SetString(RankingKey, JsonUtility.ToJson(new ListaRanking { entradas = entradas }));
        PlayerPrefs.Save();
    }
}

[Serializable]
public class EntradaRanking
{
    public string nombre;
    public float segundos;
    public string texto;
}

[Serializable]
public class ListaRanking
{
    public List<EntradaRanking> entradas = new List<EntradaRanking>();
}