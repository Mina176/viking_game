using UnityEngine;

public class PlayerAnimController : MonoBehaviour
{
    private Animator anim;
    public float moveSpeed = 5f; 
    
    private int comboStep = 0;
    private float lastClickTime = 0f;
    private float comboResetTime = 1.0f;

    void Start()
    {
        anim = GetComponent<Animator>(); 
    }

    void Update()
    {
        // 1. CHECK INPUTS
        bool moveForward = Input.GetKey(KeyCode.W);
        bool moveLeft = Input.GetKey(KeyCode.A);
        bool moveRight = Input.GetKey(KeyCode.D);
        bool moveBack = Input.GetKey(KeyCode.S);

        // 2. SET ANIMATIONS (Make sure "run_forward" matches your Animator exact spelling!)
        anim.SetBool("run_forward", moveForward);
        anim.SetBool("run_left", moveLeft);
        anim.SetBool("run_right", moveRight);
        anim.SetBool("back", moveBack);
        anim.SetBool("jump", Input.GetKey(KeyCode.Space));
        anim.SetBool("block", Input.GetMouseButton(1));

        // 3. PHYSICAL MOVEMENT
        if (moveForward) transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
        if (moveLeft) transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        if (moveRight) transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);
        if (moveBack) transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

        // 4. COMBO ATTACK SYSTEM
        if (Time.time - lastClickTime > comboResetTime)
        {
            comboStep = 0; 
        }

        if (Input.GetMouseButtonDown(0) && !Input.GetMouseButton(1))
        {
            lastClickTime = Time.time; 
            anim.SetInteger("attack_num", comboStep); 
            anim.SetTrigger("attack");

            comboStep++; 
            if (comboStep > 1) 
            {
                comboStep = 0; 
            }
        }
    }
}