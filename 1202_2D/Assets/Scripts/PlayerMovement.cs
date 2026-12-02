using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _myInputAction;
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpSpeed;
    private Vector2 _moveInput;
    private Rigidbody2D _rigidbody;
    private bool _isInputJump;

    //---
    private void OnTriggerEnter2D(Collider2D collision)
    {
        
    }

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        //Move();      
    }

    private void FixedUpdate()
    {
        MoveRigidbody();
        Jump();
    }

    private void BindInputAction()
    {
        _myInputAction.action.performed += MoveReadValue;
        _myInputAction.action.canceled += MoveRealValueCanceled;
        _jumpAction.action.performed += JumpInput;
    }    

    private void UnbindUnputAction()
    {
        _myInputAction.action.performed -= MoveReadValue;
        _myInputAction.action.canceled -= MoveRealValueCanceled;
        _jumpAction.action.performed -= JumpInput;
    }

    private void OnEnable()
    {
        _myInputAction.action.Enable();
        _jumpAction.action.Enable();
        BindInputAction();
    }

    private void OnDisable()
    {
        _myInputAction.action.Disable();
        _jumpAction.action.Disable();
        UnbindUnputAction();
    }

    private void JumpInput(InputAction.CallbackContext context)
    {
        _isInputJump = true;
    }

    private void Jump()
    {
        if(!_isInputJump)
        {
            return;
        }

        Vector2 movement = new Vector2(_rigidbody.linearVelocityX, _jumpSpeed);

        _rigidbody.linearVelocity = movement;

        //_rigidbody.AddForceY(_jumpSpeed, ForceMode2D.Impulse);

        _isInputJump = false;
    }


    private void MoveReadValue(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();        
    }

    private void MoveRealValueCanceled(InputAction.CallbackContext context)
    {
        _moveInput = Vector2.zero;
    }

    private void MoveRigidbody()
    {
        //Vector2 movement = new Vector2(_moveInput.x * _moveSpeed, _rigidbody.linearVelocityY);

        //_rigidbody.linearVelocity = movement;

        _rigidbody.linearVelocityX = _moveInput.x * _moveSpeed;
    }

    //private void Move()
    //{
    //    if(_moveInput == Vector2.zero)
    //    {
    //        return;
    //    }
    //    Vector3 movement = new Vector3(_moveInput.x, 0, 0);
    //    transform.position += movement * _moveSpeed * Time.deltaTime;
    //}
}
