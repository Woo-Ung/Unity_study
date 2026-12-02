using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2 : MonoBehaviour
{
    private const string GROUND_LAYER = "Ground";

    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _jumpInputAction;
    [SerializeField] private InputActionReference _dashInputAction;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private float _addDashSpeed;
    

    private Rigidbody2D _rigidbody;
    private Vector2 _moveInput;
    private bool _isJump;
    private bool _isDash;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _isDash = true;
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer(GROUND_LAYER))
        {
            _isJump = true;
        }
    }

    private void OnEnable()
    {
        _moveInputAction.action.Enable();
        _jumpInputAction.action.Enable();
        _dashInputAction.action.Enable();
        BindInputAction();
    }

    private void OnDisable()
    {
        _moveInputAction.action.Disable();
        _jumpInputAction.action.Disable();
        _dashInputAction.action.Disable();
        UnbindInputAction();
    }

    private void BindInputAction()
    {
        _moveInputAction.action.performed += MoveInputPerformed;
        _moveInputAction.action.canceled += MoveInputCanceled;
        _jumpInputAction.action.performed += JumpActionPerformed;
        _dashInputAction.action.performed += DashAtcionPerformed;
    }

    private void UnbindInputAction()
    {
        _moveInputAction.action.performed -= MoveInputPerformed;
        _moveInputAction.action.canceled -= MoveInputCanceled;
    }

    private void DashAtcionPerformed(InputAction.CallbackContext context)
    {
        StartCoroutine(Dash());
    }

    private IEnumerator Dash()
    {
        if (!_isDash)
        {
            yield break;
        }
        
        _moveSpeed += _addDashSpeed;
        _isDash = false;
        yield return new WaitForSeconds(0.1f);
        _moveSpeed -= _addDashSpeed;
        _isDash = true;
    }

    private void JumpActionPerformed(InputAction.CallbackContext context)
    {
        Jump();
    }

    private void Jump()
    {
        if (!_isJump)
        {
            return;
        }

        _isJump = false;

        _rigidbody.linearVelocityY = _jumpSpeed;
    }

    private void MoveInputPerformed(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void MoveInputCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    private void Move()
    {
        _rigidbody.linearVelocityX = _moveInput.x * _moveSpeed;
    }

}
