using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public float damage = 25;
    public float fallSpeed = 12;
    public float lifeTime = 6;
    public GameObject hitEffect;

    private bool hasHit;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        if (other.isTrigger) return;

        hasHit = true;

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }

        if (hitEffect != null)
        {
            GameObject effect = Instantiate(hitEffect, transform.position, Quaternion.identity);
            Destroy(effect, 2);
        }

        Destroy(gameObject);
    }
}
