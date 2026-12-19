using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject boltPrefab;
    public Transform firePoint;
    public float fireRate = 0.4f;
    private float nextFireTime;
    public float jumpForce = 8;
    public bool isMouseDown = false;

    public float gravityModifier = 2;

    public bool isOnGround = true;
    public float groundCheckRadius = 0.2f;
    private Collider playerCollider;
    private Rigidbody playerRb;
    private float groundLockTime;
    private float earthGravity = 9.81f;
    private float horizontalInput ;
    private float verticalInput ;
    private Animator playerAnim;
    private PlayerHealth playerHealth;


    public float moveSpeed = 6;

    public Vector3 respawnPoint;

    public float killY = -10;
    public Transform cameraTransform;
    public float rotationSpeed = 10;
    public bool hasDoubleJump;
    public float doubleJumpForce = 7;
    public GameObject doubleJumpEffect;

    private int airJumpsLeft;
    private Coroutine doubleJumpTimer;
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponentInChildren<Animator>();
        playerCollider = GetComponent<Collider>();
        Physics.gravity = new Vector3(0, -earthGravity * gravityModifier, 0);
        respawnPoint = transform.position;
        playerHealth = GetComponent<PlayerHealth>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.timeScale == 0) return;
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        isOnGround = Time.time > groundLockTime && CheckGround();

        if (isOnGround)
        {
            airJumpsLeft = hasDoubleJump ? 1 : 0;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isOnGround)
            {
                playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                isOnGround = false;
                groundLockTime = Time.time + 0.2f;
                playerAnim.SetTrigger("Jump");
            }
            else if (airJumpsLeft > 0)
            {
                airJumpsLeft--;
                playerRb.linearVelocity = new Vector3(playerRb.linearVelocity.x, 0, playerRb.linearVelocity.z);
                playerRb.AddForce(Vector3.up * doubleJumpForce, ForceMode.Impulse);
                playerAnim.SetTrigger("Jump");

                if (doubleJumpEffect != null)
                {
                    Bounds b = playerCollider.bounds;
                    GameObject fx = Instantiate(doubleJumpEffect, new Vector3(b.center.x, b.min.y, b.center.z), Quaternion.identity);
                    Destroy(fx, 2);
                }
            }
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }

        float moveAmount = Mathf.Clamp01(new Vector2(horizontalInput, verticalInput).magnitude);
        playerAnim.SetFloat("Speed", moveAmount);
        AudioManager.SetFootsteps(isOnGround && moveAmount > 0.1f);
        playerAnim.SetBool("IsGrounded", isOnGround);
        playerAnim.SetBool("Falling", !isOnGround && playerRb.linearVelocity.y < -1f);

        if (transform.position.y < killY)
        {
            playerHealth.OnFall();
        }
    }

   
    private void FixedUpdate()
    {
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0;
        camForward.Normalize();

        Vector3 camRight = cameraTransform.right;
        camRight.y = 0;
        camRight.Normalize();

        Vector3 moveDirection = Vector3.ClampMagnitude(camForward * verticalInput + camRight * horizontalInput, 1f);
        // making a compine direction to take both vertical and horizontal input into one direction 
        playerRb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, playerRb.linearVelocity.y, moveDirection.z * moveSpeed);

        if (moveDirection.sqrMagnitude > 0.01f)
            {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime); 
        }       

    }

    void Shoot()
    {
        
        Vector3 shootDirection = cameraTransform.forward;
        shootDirection.y = 0;
        shootDirection.Normalize();

        transform.rotation = Quaternion.LookRotation(shootDirection);

        Instantiate(boltPrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
        AudioManager.PlayShoot();
    }
    bool CheckGround()
    {
        Bounds b = playerCollider.bounds;
        Vector3 feet = new Vector3(b.center.x, b.min.y, b.center.z);

        Collider[] hits = Physics.OverlapSphere(feet, groundCheckRadius, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;
            if (hit.CompareTag("Ground")) return true;
        }
        return false;
    }

    public void GiveDoubleJump(float duration)
    {
        hasDoubleJump = true;

        if (doubleJumpTimer != null) StopCoroutine(doubleJumpTimer);
        if (duration > 0) doubleJumpTimer = StartCoroutine(DoubleJumpTimerRoutine(duration));
    }

    IEnumerator DoubleJumpTimerRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        hasDoubleJump = false;
    }
    public void Respawn()
    {
        playerRb.linearVelocity = Vector3.zero;
        transform.position = respawnPoint;
    }
}
