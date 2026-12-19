using System.Collections;
using UnityEngine;

public class DoubleJumpPickup : MonoBehaviour
{
    public Renderer itemRenderer;
    public GameObject promptUI;
    public GameObject pickupEffect;
    public float dissolveTime = 1.2f;
    public bool shrinkWhileDissolving = true;
    public float duration = 0;

    private PlayerController playerInRange;
    private bool collected;
    private Vector3 startScale;

    void Start()
    {
        startScale = transform.localScale;
        if (promptUI != null) promptUI.SetActive(false);
    }

    void Update()
    {
        if (collected) return;

        transform.Rotate(0, 60 * Time.deltaTime, 0);

        if (playerInRange != null && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(CollectRoutine());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
        {
            playerInRange = player;
            if (promptUI != null) promptUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            playerInRange = null;
            if (promptUI != null) promptUI.SetActive(false);
        }
    }

    IEnumerator CollectRoutine()
    {
        collected = true;
        if (promptUI != null) promptUI.SetActive(false);

        playerInRange.GiveDoubleJump(duration);

        if (pickupEffect != null)
        {
            GameObject fx = Instantiate(pickupEffect, transform.position, Quaternion.identity);
            Destroy(fx, 3);
        }

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime / dissolveTime;
            float amount = Mathf.Clamp01(t);

            if (itemRenderer != null)
            {
                itemRenderer.material.SetFloat("_Dissolve", amount);
            }

            if (shrinkWhileDissolving)
            {
                transform.localScale = Vector3.Lerp(startScale, Vector3.zero, amount);
            }

            transform.Rotate(0, 180 * Time.deltaTime, 0);
            yield return null;
        }

        Destroy(gameObject);
    }
}