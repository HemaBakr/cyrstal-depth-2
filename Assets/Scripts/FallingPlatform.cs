using UnityEngine;
using System.Collections;
public class FallingPlatform : MonoBehaviour
{
    public float shakeTime = 0.7f;
    public float fallTime = 2;
    public float respawnTime = 4;

    private Rigidbody rb;
    private Collider col;
    private Renderer[] renderers;
    private Vector3 startPos;
    private Quaternion startRot;
    private bool triggered;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
         renderers = GetComponentsInChildren<Renderer>();
        startPos = transform.position;
        startRot = transform.rotation;
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!triggered && collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
        {
            StartCoroutine(FallRoutine());
        }
    }

    IEnumerator FallRoutine()
    {
        triggered = true;

        float timer = 0;
        while (timer < shakeTime)
        {
            timer += Time.deltaTime;
           
            transform.position = startPos + Random.insideUnitSphere * 0.03f;
            yield return null;
        }
        transform.position = startPos;

        rb.isKinematic = false;
        yield return new WaitForSeconds(fallTime);

        col.enabled = false;
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        transform.SetPositionAndRotation(startPos, startRot);

        yield return new WaitForSeconds(respawnTime);

        col.enabled = true;
        foreach (Renderer r in renderers)
        {
            r.enabled = true;

        }
        triggered = false;
    }
   
}
