using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float jumpHeight = 3.5f;
    public float gravity = -22f;
    public int maxJumps = 2;
    public float lookSensitivity = 2f;
    public float maxLookAngle = 75f;
    public bool lockCursor = false;

    private CharacterController _controller;
    private Vector3 _velocity;
    private int _jumpsUsed;
    private float _pitch;
    private Transform _cameraTransform;
    private PlayerHealth _playerHealth;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _cameraTransform = GetComponentInChildren<Camera>()?.transform;
        _playerHealth = GetComponent<PlayerHealth>();
    }

    private void Start()
    {
#if ENABLE_INPUT_SYSTEM
        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
#endif
    }

    private void Update()
    {
        HandleLook();
        var input = ReadInput();
        var move = new Vector3(input.x, 0f, input.y) * moveSpeed;
        move = transform.TransformDirection(move);

        if (_controller.isGrounded && _velocity.y < 0f)
        {
            _velocity.y = -1f;
            _jumpsUsed = 0;
        }

        if (IsJumpPressed() && _jumpsUsed < maxJumps)
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            _jumpsUsed++;
        }

        _velocity.y += gravity * Time.deltaTime;

        var motion = new Vector3(move.x, _velocity.y, move.z) * Time.deltaTime;
        _controller.Move(motion);
    }

    private void HandleLook()
    {
#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse == null)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        var delta = mouse.delta.ReadValue() * lookSensitivity * 0.1f;
        transform.Rotate(0f, delta.x, 0f);
        _pitch = Mathf.Clamp(_pitch - delta.y, -maxLookAngle, maxLookAngle);
        if (_cameraTransform != null)
        {
            _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
#endif
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider == null)
        {
            return;
        }

        if (hit.collider.TryGetComponent<Coin3D>(out var coin))
        {
            coin.Collect();
            return;
        }

        if (hit.collider.TryGetComponent<Hazard3D>(out var hazard))
        {
            if (_playerHealth != null)
            {
                _playerHealth.TakeDamage(hazard.damage);
            }
        }
    }

    private static Vector2 ReadInput()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return Vector2.zero;
        }

        var x = 0f;
        var y = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            x -= 1f;
        }

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            x += 1f;
        }

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            y -= 1f;
        }

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            y += 1f;
        }

        return new Vector2(x, y).normalized;
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
#endif
    }

    private static bool IsJumpPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
#else
        return Input.GetButtonDown("Jump");
#endif
    }
}
