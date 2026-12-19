using UnityEngine;

public class CheckPoint : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnTriggerEnter (Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerController>().respawnPoint = transform.position;
        }
    }
}
