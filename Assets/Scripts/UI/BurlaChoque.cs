using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BurlaChoque : MonoBehaviour
{
    public TMP_Text textoBurla;
    public float impulsoMinimo = 3f;
    public float duracionTexto = 2f;
    public float tiempoEntreBurlas = 3f;

    public string[] frases =
    {
        "¿Has chocado con el aire?",
        "Ese bache era invisible... como tu talento",
        "¡Kart volador desbloqueado!",
        "La pista te ha escupido",
        "Tranquilo, lo hemos hecho a propósito"
    };

    private Rigidbody rb;
    private float velocidadYAnterior;
    private float proximaBurla;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        textoBurla.gameObject.SetActive(false);
    }

    void FixedUpdate()
    {
        float velocidadY = rb.linearVelocity.y;
        float impulso = velocidadY - velocidadYAnterior;
        velocidadYAnterior = velocidadY;

        if (impulso > impulsoMinimo && velocidadY > impulsoMinimo && Time.time >= proximaBurla)
        {
            proximaBurla = Time.time + Mathf.Max(tiempoEntreBurlas, duracionTexto);
            StartCoroutine(MostrarBurla());
        }
    }

    IEnumerator MostrarBurla()
    {
        textoBurla.text = frases[Random.Range(0, frases.Length)];
        textoBurla.gameObject.SetActive(true);

        yield return new WaitForSeconds(duracionTexto);

        textoBurla.gameObject.SetActive(false);
    }
}