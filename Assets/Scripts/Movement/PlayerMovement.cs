
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float _acceleration = 10f;
    public float _deceleration = 25f;
    public float _gravity = -9.81f;

    [Header("Knockback")]
    public float _knockbackDecay = 20f;

    private Vector3 _velocity;
    private Vector3 _knockbackVelocity;

    private CharacterController _controller;

    private PlayerInput _playerInput;
    // private WeaponHandler _weaponHandler;
    private EntityData _entityData;

    public static PlayerMovement Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        _controller = GetComponent<CharacterController>();
        _entityData = GetComponent<EntityData>();

        _playerInput = new PlayerInput();
    }

    void OnEnable()
    {
        _playerInput.Player.Enable();
    }

    void OnDisable()
    {
        _playerInput.Player.Disable();
    }

    void Update()
    {
        float speedMultiplier = _entityData._moveSpeed._totalValue;

        float currentAcceleration = _acceleration * speedMultiplier;
        float currentDeceleration = _deceleration * speedMultiplier;

        Vector2 moveInput = _playerInput.Player.Move.ReadValue<Vector2>();

        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y);

        Vector3 targetMove = inputDir.normalized * _entityData._moveSpeed._totalValue;

        Vector3 currentHorizontal = new Vector3(_velocity.x, 0f, _velocity.z);

        float inputMagnitude = moveInput.magnitude;
        float accelerate = inputMagnitude > 0.01f ? currentAcceleration : currentDeceleration;

        currentHorizontal = Vector3.MoveTowards(currentHorizontal, targetMove, accelerate * Time.deltaTime);

        _velocity.x = currentHorizontal.x;
        _velocity.z = currentHorizontal.z;

        if (_controller.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        _velocity.y += _gravity * Time.deltaTime;

        _knockbackVelocity = Vector3.MoveTowards(_knockbackVelocity, Vector3.zero, _knockbackDecay * Time.deltaTime);

        Vector3 finalMove = _velocity + _knockbackVelocity;

        _controller.Move(finalMove * Time.deltaTime);
    }

    public void ApplyKnockback(Vector3 sourcePosition, float force)
    {
        Vector3 direction = transform.position - sourcePosition;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = -transform.forward;

        direction.Normalize();

        _knockbackVelocity = direction * force;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.moveDirection.y > 0.1f)
            _velocity.y = -100f;
    }

    // private void OnTriggerStay(Collider other)
    // {
    //     if (!other.CompareTag("Enemy"))
    //         return;

    //     Vector3 closestPoint = other.ClosestPoint(transform.position);

    //     Vector3 pushDir = transform.position - closestPoint;
    //     pushDir.y = 0f;

    //     float distance = pushDir.magnitude;

    //     if (distance == 0f)
    //         return;

    //     float minDistance = 1f;

    //     if (distance < minDistance)
    //     {
    //         float pushAmount = minDistance - distance;
    //         _controller.Move(pushDir.normalized * pushAmount);
    //     }
    // }
}
