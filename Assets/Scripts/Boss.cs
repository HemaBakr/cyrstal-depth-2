using UnityEngine;
using Unity.Collections;
using UnityEngine.UI;

public class Boss : MonoBehaviour
{
    public float maxHealth = 400;
    public float detectRange = 30;
    public float fireInterval = 2;
    public float phase2FireInterval = 1;

    public GameObject boltPrefab;
    public Transform firePoint;
    public Slider healthBar;
    public GameObject winText;
    public GameObject deathEffect;
    private float health;
    private float currentInterval;
    private float nextFireTime;
    private bool fightStarted;
    private bool phase2;
    private bool isDead;
    private Transform player;
    private Renderer rend;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = maxHealth;
        healthBar.minValue = 0;
        healthBar.maxValue = 1;
        healthBar.wholeNumbers = false;
        healthBar.gameObject.SetActive(false);
        currentInterval = fireInterval;
        rend = GetComponentInChildren<Renderer>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null )
        {
            player = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead || player == null)
            return;

        Vector3 toPlayer = player.position - transform.position;

        if(!fightStarted)
        {
            if (toPlayer.magnitude < detectRange)
            {
                StartFight();
            }
            else
            {
                return;
            }

        }

        toPlayer.y = 0;

        if (toPlayer.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(toPlayer);
            transform.rotation = Quaternion.Slerp(transform.rotation , targetRotation, 3 *Time.deltaTime);
        }

        if (Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + currentInterval;
            Shoot();
        }
    }

    void StartFight()
    {
        fightStarted = true;
        healthBar.gameObject.SetActive(true);
        healthBar.value = 1;
        nextFireTime = Time.time + 1;
        AudioManager.PlayBossIntro();
        AudioManager.PlayBossMusic();
    }


    void Shoot()
    {
        Vector3 target = player.position + Vector3.up;
        Vector3 direction = (target - firePoint.position).normalized;

        if(!phase2)
        {
            Instantiate(boltPrefab, firePoint.position, Quaternion.LookRotation(direction));
        }
        else
        {
            for (int i = -1; i <= 1; i++)
            {
                Vector3 spreadDirection = Quaternion.AngleAxis(i * 20, Vector3.up) * direction;

                Instantiate(boltPrefab, firePoint.position, Quaternion.LookRotation(spreadDirection));
            }

        }

    }

    public void TakeDamage(float amount)
    {
        if (isDead)
            return;
        if (!fightStarted)
            StartFight();

        health -= amount;
        health = Mathf.Max(health, 0);
        healthBar.value = health / maxHealth;

        if (!phase2 && health <= maxHealth * 0.5f)
        {
            EnterPhase2();
        }

        if (health <= 0)
        {
            Die();
        }
    }

    void EnterPhase2()
    {
        phase2 = true;
        currentInterval = phase2FireInterval;
    }

    void Die()
    {
        isDead = true;
        AudioManager.PlayBossDeath();
        AudioManager.StopMusic();

        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        healthBar.gameObject.SetActive(false);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Win();
        }

        Destroy(gameObject);
    }
}
