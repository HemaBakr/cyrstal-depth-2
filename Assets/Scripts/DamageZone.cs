using UnityEngine;

public class DamageZone : MonoBehaviour
{
    public float damage = 20;

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}