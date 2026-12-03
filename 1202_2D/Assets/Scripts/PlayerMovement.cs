using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    private const string ISGROUND = "IsGround";
    private const string ISMOVING = "IsMoving";

    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _jumpInputAction;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpForce;

    private FootChecker _footChecker;
    private Animator _myAnimator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private Vector2 _moveInput;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _footChecker = GetComponent<FootChecker>();
        _myAnimator = GetComponent<Animator>();
        _myAnimator.SetBool(ISMOVING, false);
    }

    private void Update()
    {
        _myAnimator.SetBool(ISGROUND, _footChecker.IsGrounded);
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnEnable()
    {
        _moveInputAction.action.Enable();
        _jumpInputAction.action.Enable();
        BindInputAction();

    }
    private void OnDisable()
    {
        _moveInputAction.action.Disable();
        _jumpInputAction.action.Disable();
        UnbindInputAction();
    }

    private void BindInputAction()
    {
        _moveInputAction.action.performed += MoveReadValuePerformed;
        _moveInputAction.action.canceled += MoveReadValueCanceled;
        _jumpInputAction.action.performed += JumpPerformed;
    }

    private void UnbindInputAction()
    {
        _moveInputAction.action.performed -= MoveReadValuePerformed;
        _moveInputAction.action.canceled -= MoveReadValueCanceled;
    }

    private void JumpPerformed(InputAction.CallbackContext context)
    {        
        Jump();
    }

    private void MoveReadValuePerformed(InputAction.CallbackContext context)
    {
        _myAnimator.SetBool(ISMOVING, true);
        _moveInput = context.ReadValue<Vector2>();
    }
  
    private void MoveReadValueCanceled(InputAction.CallbackContext context)
    {
        _myAnimator.SetBool(ISMOVING, false);
        _moveInput = Vector2.zero;
    }

    private void Move()
    { 
        if(_moveInput.x < 0)
        {
            _spriteRenderer.flipX = true;
        }

        else if(_moveInput.x > 0)
        {
            _spriteRenderer.flipX = false;
        }

        _rigidbody.linearVelocityX = _moveInput.x * _moveSpeed;
    }

    private void Jump()
    {
        if(!_footChecker.IsGrounded)
        {
            return;
        }

        _rigidbody.linearVelocityY = _jumpForce;
    }
}
