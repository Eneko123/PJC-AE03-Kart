using UnityEngine;

public class Water : MonoBehaviour
{
    public Meta meta;
    public GameObject player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           
            Transform punto = meta.transform;
            if (meta.lastPonit != null) punto = meta.lastPonit.transform;

            player.transform.position = punto.position;

          
            Rigidbody rb = player.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}