using System;
using System.Collections.Generic;
using UnityEngine;

public class DatosGuardado : MonoBehaviour
{
    public static DatosGuardado Instancia { get; private set; }

    private string tiempoTexto = "--:--";
    private float tiempoSegundos;
    private string nombreJugador = "Jugador";

    public string TiempoTexto => tiempoTexto;
    public float TiempoSegundos => tiempoSegundos;
    public string NombreJugador => nombreJugador;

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