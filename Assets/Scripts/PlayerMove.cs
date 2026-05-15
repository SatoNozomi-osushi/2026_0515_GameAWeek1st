using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove : MonoBehaviour
{
    //  前進する力
    float moveForce = 30f;

    //  最高速度
    float maxSpeed = 10f;
  
    //  旋回速度
    float rotateSpeed = 120f;

    private InputAction moveAction;

    private Rigidbody rb;
    private Vector2 input;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        moveAction = new InputAction(type: InputActionType.Value);

        // WASD
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");

        // 矢印キー
        moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");

    }

    void OnEnable()
    {
        moveAction.Enable();
    }
    void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        input = moveAction.ReadValue<Vector2>();
    }
    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(transform.forward * input.y * moveForce,ForceMode.Force);
        }

        // 少しでも動いてる時だけ曲がる
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            float rotateAmount = input.x * rotateSpeed * Time.fixedDeltaTime;
            Quaternion turnOffset = Quaternion.Euler(0, rotateAmount, 0);
            rb.MoveRotation(rb.rotation * turnOffset);
        }
    }
}
