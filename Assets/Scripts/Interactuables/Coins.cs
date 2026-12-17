using System.Collections;
using UnityEngine;

public class Coins : MonoBehaviour
{
    public int valor = 1;
    public float velocidadGiro = 90f;
    public float duracionDesaparecer = 0.3f;
    public float tiempoReaparicion = 5f;

    private Collider col;
    private Renderer[] renderers;
    private Vector3 escalaOriginal;
    private bool recogida = false;

    void Start()
    {
        col = GetComponent<Collider>();
        renderers = GetComponentsInChildren<Renderer>();
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        transform.Rotate(0, velocidadGiro * Time.deltaTime, 0, Space.World);
    }

    public void OnTriggerEnter(Collider other)
    {
        if (recogida || !other.CompareTag("Player")) return;

        recogida = true;
        CoinManager.Instance.AddCoins(valor);
        StartCoroutine(RecogerYReaparecer());
    }

    IEnumerator RecogerYReaparecer()
    {
        // No se desactiva el GameObject, porque eso pararía la corrutina.
        // Solo se quita el collider y luego se ocultan los renderers.
        col.enabled = false;

        // Encoger poco a poco, un poco cada frame
        float t = 0f;
        while (t < duracionDesaparecer)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaOriginal, Vector3.zero, t / duracionDesaparecer);
            yield return null;
        }

        MostrarMoneda(false);

        // Espera en tiempo de juego: si pausas con timeScale = 0, la cuenta se para
        yield return new WaitForSeconds(tiempoReaparicion);

        transform.localScale = escalaOriginal;
        MostrarMoneda(true);
        col.enabled = true;
        recogida = false;
    }

    void MostrarMoneda(bool visible)
    {
        foreach (Renderer r in renderers)
            r.enabled = visible;
    }
}