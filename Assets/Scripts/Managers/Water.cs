using UnityEngine;

public class Water : MonoBehaviour
{
    public Meta meta;
    public GameObject player; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player.transform.position = meta.lastPonit.transform.position;
        }
    }
}
