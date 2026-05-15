using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove2 : MonoBehaviour
{
    [Header("最高速度")]
    public float maxSpeed = 10f;

    [Header("加速度")]
    public float acceleration = 15f;

    [Header("減速度")]
    public float deceleration = 10f;

    [Header("旋回速度")]
    public float rotateSpeed = 120f;

    [Header("ハンドルの滑らかさ")]
    public float steeringSmooth = 5f;

    private InputAction moveAction;

    // 現在速度
    private float currentSpeed;

    // 現在の旋回入力
    private float currentSteering;

    void Awake()
    {
        moveAction = new InputAction(type: InputActionType.Value);

        // WASD
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        // 矢印キー
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        float moveInput = input.y;
        float steerInput = input.x;

        // =========================
        // 加速・減速
        // =========================

        if (moveInput != 0)
        {
            // 入力方向へ加速
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                moveInput * maxSpeed,
                acceleration * Time.deltaTime
            );
        }
        else
        {
            // 入力なしで自然減速
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                0,
                deceleration * Time.deltaTime
            );
        }

        // =========================
        // ハンドルを滑らかに
        // =========================

        currentSteering = Mathf.Lerp(
            currentSteering,
            steerInput,
            steeringSmooth * Time.deltaTime
        );

        // =========================
        // 移動
        // =========================

        transform.Translate(
            Vector3.forward * currentSpeed * Time.deltaTime
        );

        // =========================
        // 旋回
        // =========================

        // スピードがある時だけ曲がる
        if (Mathf.Abs(currentSpeed) > 0.1f)
        {
            transform.Rotate(
                Vector3.up,
                currentSteering * rotateSpeed * Time.deltaTime
            );
        }
    }
}
