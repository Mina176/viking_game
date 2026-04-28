using UnityEngine;
using UnityEngine.EventSystems;
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed    = 5f;
    [SerializeField] private float runSpeed     = 9f;
    [SerializeField] private float jumpHeight   = 1.5f;
    [SerializeField] private float gravity      = -20f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Combat")]
    [SerializeField] private WeaponDamage mySwordScript; // ✅ Added sword reference
    [SerializeField] private PlayerHealth myHealth;
    [SerializeField] private float attackCooldown = 1f; // Change this in Inspector to match your animation length
    private float nextAttackTime = 0f;
    private CharacterController controller;
    private Animator animator;
    private Vector3 verticalVelocity;
void HandleBlock()
    {
        // Right mouse button (1)
        bool isBlocking = Input.GetMouseButton(1); 
        SetAnimation("isBlocking", isBlocking);

        // Automatically finds the health script on this same player object
        PlayerHealth myHealth = GetComponent<PlayerHealth>();
        if (myHealth != null)
        {
            myHealth.isBlocking = isBlocking;
        }
        else
        {
            Debug.LogError("PlayerHealth script is missing from the Player!");
        }
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator   = GetComponent<Animator>();

        controller.height = 2f;
        controller.center = new Vector3(0f, 1f, 0f);
        controller.radius = 0.3f;

        if (cameraTransform == null)
        {
            Camera cam = FindObjectOfType<Camera>();
            if (cam != null)
                cameraTransform = cam.transform;
            else
                Debug.LogError("PlayerMovement: No Camera found in scene!");
        }
    }

    void Update()
    {
        if (cameraTransform == null) return;
        HandleMovement();
        ApplyGravity();
        HandleAttack(); 
        HandleBlock();// ✅ Added attack check to the update loop
    }
  void HandleAttack()
{
    // ✅ Block attacks if the game isn't ready yet
    if (GameManager.instance == null || !GameManager.instance.isPlaying) return;

    if (EventSystem.current.IsPointerOverGameObject()) return;

    if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
    {
        nextAttackTime = Time.time + attackCooldown;
        if (mySwordScript != null) mySwordScript.isSwinging = true;
        if (animator != null) animator.SetTrigger("attack");
        CancelInvoke("ResetSwing");
        Invoke("ResetSwing", 0.5f);
    }
}

    void ResetSwing()
    {
        if (mySwordScript != null) mySwordScript.isSwinging = false;
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 inputDir = new Vector3(h, 0f, v).normalized;
        bool isMoving    = inputDir.magnitude > 0.1f;
        bool isSprinting = isMoving && Input.GetKey(KeyCode.LeftShift);
        float speed      = isSprinting ? runSpeed : walkSpeed;

        SetAnimation("isWalking", isMoving && !isSprinting);
        SetAnimation("isRunning", isSprinting);

        if (!isMoving) return;

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight   = cameraTransform.right;
        camForward.y = 0f;
        camRight.y   = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = (camForward * v + camRight * h).normalized;

        controller.Move(moveDir * speed * Time.deltaTime);

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        transform.rotation   = Quaternion.RotateTowards(
            transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }

    void ApplyGravity()
    {
        if (controller.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }

    void SetAnimation(string param, bool value)
    {
        if (animator != null && HasParameter(param))
            animator.SetBool(param, value);
    }

    bool HasParameter(string param)
    {
        if (animator == null) return false;
        foreach (AnimatorControllerParameter p in animator.parameters)
            if (p.name == param) return true;
        return false;
    }


}