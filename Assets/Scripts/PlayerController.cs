using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Brzine kretanja")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpForce = 5f;
    public float crouchSpeed = 1.5f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;

    [Header("Kolizija")]
    public float collisionForceThreshold = 5f;
    public float recoveryTime = 2f;

    [Header("Zvuk")]
    public AudioClip jumpSound;
    public AudioClip stumbleSound;

    private AudioSource audioSource;

    private Rigidbody rb;
    private bool isGrounded;
    private bool isCrouching;
    private bool isFallen;
    private Vector3 moveDirection;
    private float currentSpeed;

    // Modifikator brzine od collectible-a (1 = normalna brzina)
    private float speedMultiplier = 1f;
    private float modifierTimeRemaining = 0f;
    private bool isSpeedBoosted = false;

    // Javne vrednosti za UI
    public float CurrentSpeed => rb != null ? new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude : 0f;
    public float ActiveModifierTime => modifierTimeRemaining;
    public bool IsSpeedBoosted => isSpeedBoosted;

    private Animator animator;
    private Transform cameraTransform;
    private CapsuleCollider capsuleCollider;

    // Vrednosti capsule u normalnom stanju
    private float normalHeight = 1.782f;
    private float normalCenterY = 0.891f;

    // Vrednosti capsule u čučećem stanju
    private float crouchHeight = 1.0f;
    private float crouchCenterY = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
        cameraTransform = Camera.main.transform;
        capsuleCollider = GetComponent<CapsuleCollider>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Dok je karakter pao, ne primamo input
        if (isFallen) return;

        GroundCheck();
        HandleMovement();
        HandleJump();
        HandleCrouch();
        RotateTowardsMovement();
    }

    void GroundCheck()
    {
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.4f);
        animator.SetBool("IsGrounded", isGrounded);
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        moveDirection = (camForward * v + camRight * h).normalized;

        bool isRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching;
        bool isMoving = moveDirection.magnitude > 0.1f;

        if (isCrouching)
            currentSpeed = crouchSpeed * speedMultiplier;
        else if (isRunning)
            currentSpeed = runSpeed * speedMultiplier;
        else
            currentSpeed = walkSpeed * speedMultiplier;

        if (isMoving)
            rb.linearVelocity = new Vector3(moveDirection.x * currentSpeed, rb.linearVelocity.y, moveDirection.z * currentSpeed);
        else
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);

        float animSpeed = isMoving ? (isRunning ? 2f : 1f) : 0f;
        if (isCrouching && isMoving) animSpeed = 0.5f;
        animator.SetFloat("Speed", animSpeed);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            animator.SetTrigger("Jump");
            if (jumpSound != null) audioSource.PlayOneShot(jumpSound);
        }
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
            animator.SetBool("IsCrouching", isCrouching);

            if (isCrouching)
            {
                capsuleCollider.height = crouchHeight;
                capsuleCollider.center = new Vector3(0, crouchCenterY, 0);
            }
            else
            {
                capsuleCollider.height = normalHeight;
                capsuleCollider.center = new Vector3(0, normalCenterY, 0);
            }
        }
    }

    void RotateTowardsMovement()
    {
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
        }
    }

    // Ova funkcija se automatski poziva kada Rigidbody udari u nesto
    void OnCollisionEnter(Collision collision)
    {
        // Ignorisemo sudar sa podom
        if (collision.gameObject.CompareTag("Ground")) return;

        // Merimo jacinu udarca
        float impactForce = collision.relativeVelocity.magnitude;

        // Ako objekat ima Rigidbody (kocke), guramo ga bez obzira na brzinu
        Rigidbody hitRb = collision.gameObject.GetComponent<Rigidbody>();
        if (hitRb != null)
        {
            // Smer guranja je smer kretanja karaktera
            Vector3 pushDirection = collision.relativeVelocity.normalized;
            // Apliciramo impulse silu na kocku
            hitRb.AddForce(pushDirection * impactForce * 3f, ForceMode.Impulse);
        }

        // Samo ako je udarac dovoljno jak, karakter pada
        if (impactForce > collisionForceThreshold && !isFallen)
        {
            TriggerFall();
        }
    }

    void TriggerFall()
    {
        isFallen = true;

        // Zaustavljamo kretanje i resetujemo Speed na 0
        rb.linearVelocity = Vector3.zero;
        animator.SetFloat("Speed", 0f);

        // Pokrecemo stumble animaciju i zvuk
        animator.SetTrigger("Fall");
        if (stumbleSound != null) audioSource.PlayOneShot(stumbleSound);

        // Vracamo kontrolu nakon sto se stumble animacija zavrsi (~1.5s)
        Invoke("EnableControl", recoveryTime);
    }

    void EnableControl()
    {
        isFallen = false;
    }

    // Poziva se iz SpeedPickup skripte kada karakter sakupi collectible
    public void ApplySpeedModifier(float multiplier, float duration, bool isBoost)
    {
        CancelInvoke("ResetSpeedModifier");

        speedMultiplier = multiplier;
        modifierTimeRemaining = duration;
        isSpeedBoosted = isBoost;

        // Brzina reprodukcije animacije prati brzinu kretanja
        animator.speed = speedMultiplier;

        Invoke("ResetSpeedModifier", duration);
    }

    void ResetSpeedModifier()
    {
        speedMultiplier = 1f;
        modifierTimeRemaining = 0f;

        // Vracamo normalnu brzinu animacije
        animator.speed = 1f;
    }

    void LateUpdate()
    {
        // Odbrojavamo preostalo vreme modifikatora
        if (modifierTimeRemaining > 0)
            modifierTimeRemaining -= Time.deltaTime;
    }
}
