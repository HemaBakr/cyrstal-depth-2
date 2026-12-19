using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Vector3 moveOffset = new Vector3(6, 0, 0);
    public float speed = 2;


    public Rigidbody rider;
    private Rigidbody rb;
    private Vector3 startPos;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * speed / moveOffset.magnitude, 1);
        Vector3 newPos = startPos + moveOffset * t;
        Vector3 delta = newPos - rb.position;

        rb.MovePosition(newPos);

        if (rider != null)
        {
            rider.position += delta;
        }

    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y )
        {
            rider = collision.rigidbody;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            rider = null;
        }
        void OnDrawGizmosSelected()
        {
            Vector3 start = Application.isPlaying ? startPos : transform.position;
            Gizmos.color = Color.blueViolet;
            Gizmos.DrawLine(start, start + moveOffset);

        }
    }
}
