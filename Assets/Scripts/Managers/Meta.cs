using UnityEngine;

public class Meta : MonoBehaviour
{
    public int vueltasTotales = 3;
    // Arrastra aquí los checkpoints en el Inspector
    public Checkpoint[] checkpoints;
    public Checkpoint lastPonit;

    private int vueltaActual = 0;
    private bool terminado = false;

    void OnTriggerEnter(Collider other)
    {
        if (terminado || !other.CompareTag("Player")) return;

        // La vuelta solo cuenta si se han pasado todos los checkpoints
        foreach (Checkpoint c in checkpoints)
        {
            if (!c.pasado) return;
        }

        vueltaActual++;
        Debug.Log("[Carrera] Vuelta " + vueltaActual + " de " + vueltasTotales);

        foreach (Checkpoint c in checkpoints)
            c.pasado = false;

        if (vueltaActual >= vueltasTotales)
        {
            terminado = true;
            CoinManager.Instance.CircuitoTerminado();
        }
    }
}