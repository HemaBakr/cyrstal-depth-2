using UnityEngine;
using UnityEngine.UIElements;


public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public float sensitivitiy = 3; 
    public Vector3 offset = new Vector3(0, 3, -12);
    public float minPitch = -10;
    public float maxPitch = 50;
    public float followSmoothTime = 0.05f;

    private float yaw;
    private float pitch;
    private Vector3 focusPoint;
    private Vector3 focusVelocity;

    private void Start()
    {
       UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        focusPoint = player.position;
    }
    public void LateUpdate()
    {
        if (Time.timeScale == 0) return;
        yaw += Input.GetAxis("Mouse X") * sensitivitiy;
        pitch -= Input.GetAxis("Mouse Y") * sensitivitiy;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        focusPoint = Vector3.SmoothDamp(focusPoint, player.position, ref focusVelocity, followSmoothTime);

        Quaternion rotation = Quaternion.Euler(pitch , yaw, 0);

        transform.position = player.position + rotation * offset;
        transform.LookAt(player.position + Vector3.up * 1.5f);
    }
}
