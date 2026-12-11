using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float rotateSpeed = 10f;
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float gravity = 30f;

    private bool isRunning;
    private bool isJumping;
    private float velocityY;
    private Vector3 horizontalVelocity;
    private CharacterController controller;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Move();
        Jump();
    }

    private void Move()
    {
        Vector2 inputVector = new Vector2(0, 0);
        if (Input.GetKey(KeyCode.W)) inputVector.y = 1;
        if (Input.GetKey(KeyCode.S)) inputVector.y = -1;
        if (Input.GetKey(KeyCode.A)) inputVector.x = -1;
        if (Input.GetKey(KeyCode.D)) inputVector.x = 1;
        if (Time.time < lockUntil) inputVector = Vector2.zero;
        inputVector = inputVector.normalized;

        // Hướng đi tính theo camera
        Transform cam = Camera.main.transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 moveDir = forward * inputVector.y + right * inputVector.x;

        horizontalVelocity = moveDir * moveSpeed;

        isRunning = moveDir != Vector3.zero;
        if (isRunning)
        {
            Quaternion target = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * rotateSpeed);
        }
    }

    private void Jump()
    {
        if (controller.isGrounded && velocityY < 0f)
        {
            isJumping = false;
            velocityY = -2f; 
        }

        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            isJumping = true;
            velocityY = jumpForce;
        }

        velocityY -= gravity * Time.deltaTime;

        Vector3 velocity = horizontalVelocity + Vector3.up * velocityY;
        CollisionFlags flags = controller.Move(velocity * Time.deltaTime);

        
        if ((flags & CollisionFlags.Above) != 0 && velocityY > 0f) velocityY = 0f;
    }

    private float lockUntil;
    public void Lock(float seconds) { lockUntil = Time.time + seconds; }

    public bool IsRunning() { return isRunning; }
    public bool IsJumping() { return isJumping; }

    public float JumpProgress() { return Mathf.Clamp01((jumpForce - velocityY) / (2f * jumpForce)); }

}