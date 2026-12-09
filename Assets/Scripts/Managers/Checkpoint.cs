using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public bool pasado = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            pasado = true;
    }
}