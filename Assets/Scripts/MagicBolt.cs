using UnityEngine;

public class MagicBolt : MonoBehaviour
{
    public float speed = 20;
    public float lifeTime = 3;
    public float damage = 25;
    public GameObject hitEffect;

    private bool hasHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;
        if (other.CompareTag("Player") || other.isTrigger)
            return;
        

        hasHit = true;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        Boss boss = other.GetComponentInParent<Boss>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
        }
      if (hitEffect != null)
        {
            GameObject effect = Instantiate(hitEffect,transform.position,transform.rotation);
            Destroy(effect, 2);
        }

        Destroy(gameObject);
    }
}
