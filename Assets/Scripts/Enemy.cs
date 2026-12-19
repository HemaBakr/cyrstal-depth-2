using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using Unity.Mathematics;
public class Enemy : MonoBehaviour
{
    public float maxHealth = 50;
    public float speed = 3;
    public float detectRange = 10;
    public float contactDamage = 10;
    public float killY = -10;
    public GameObject deathEffect;
    public Vector3 effectOffset = new Vector3(0, 1, 0);

    private float health;
    private Rigidbody rb;
    private Transform player;
  
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        rb = GetComponent<Rigidbody>();
        
        

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void FixedUpdate()
    {
        if (transform.position.y < killY)
        {
            Destroy(gameObject);
            return;
        }
        if (player == null) return;

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0;

        if (toPlayer.magnitude < detectRange)
        {
            Vector3 dir = toPlayer.normalized;
            rb.linearVelocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed);
            if (dir.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.fixedDeltaTime);

            }
        }
        else
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
        }
    }
     

    public void TakeDamage(float amount)
    {
        health -= amount;
        Debug.Log(name + "took " + amount + "damage, now healh is " + health);

        if (health <= 0)
        {
            Die();
        }
        else
        {
            

        }
    }

    void Die()
    {
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position + effectOffset , Quaternion.identity);
        }
        Destroy(gameObject);
    }

 

    private void OnCollisionStay(Collision collision)
    {
        PlayerHealth playerHealth = collision.gameObject.GetComponentInParent<PlayerHealth>();
        if ( playerHealth != null)
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }
}