using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerTopViewMovement : MonoBehaviour
{
    private const string ISMOVING = "IsMoving";
    private const string ISROLL = "IsRoll";
    private const string ISHIT = "IsHit";

    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _rollInputAction;
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _rollSpeed;
    [SerializeField] private LayerMask _enemyLayer;


    private BoxCollider2D _myBoxCollider;
    private Animator _myAnimator;
    private SpriteRenderer _spriteRenderer;
    private Rigidbody2D _rigidbody;
    private Vector2 _moveInput;
    private bool _canRoll;
    private bool _isHit;

    private void Awake()
    {
        Init();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(( _enemyLayer& (1 << collision.gameObject.layer)) != 0 )
        {
            StartCoroutine(Hit());
        }
    }

    private void Init()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _myAnimator = GetComponent<Animator>();
        _canRoll = true;
        _isHit = false;
        _myAnimator.SetBool(ISMOVING, false);
        _myAnimator.SetBool(ISROLL, false);
        _myBoxCollider = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnEnable()
    {
        _moveInputAction.action.Enable();
        _rollInputAction.action.Enable();
        BindInputAction();

    }
    private void OnDisable()
    {
        _moveInputAction.action.Disable();
        _rollInputAction.action.Disable();
        UnbindInputAction();
    }

    private void BindInputAction()
    {
        _moveInputAction.action.performed += MoveReadValuePerformed;
        _moveInputAction.action.canceled += MoveReadValueCanceled;
        _rollInputAction.action.performed += RollPerformed;
    }

    private void UnbindInputAction()
    {
        _moveInputAction.action.performed -= MoveReadValuePerformed;
        _moveInputAction.action.canceled -= MoveReadValueCanceled;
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

    private void RollPerformed(InputAction.CallbackContext context)
    {
        if (!_canRoll || _isHit)
        {
            return;
        }
        StartCoroutine(Roll());
    }

    private IEnumerator Roll()
    {
        _canRoll = false;
        _myAnimator.SetBool(ISROLL, !_canRoll);
        _myBoxCollider.enabled = false;
        _moveSpeed += _rollSpeed;
        yield return new WaitForSeconds(0.3f);
        _canRoll = true;
        _myAnimator.SetBool(ISROLL, !_canRoll);
        _myBoxCollider.enabled = true;
        _moveSpeed -= _rollSpeed;
    }

    private IEnumerator Hit()
    {
        _isHit = true;
        _myAnimator.SetBool(ISHIT, _isHit);
        _myBoxCollider.enabled = false;
        yield return new WaitForSeconds(0.5f);
        _isHit = false;
        _myAnimator.SetBool(ISHIT, _isHit);
        yield return new WaitForSeconds(0.1f);
        _myBoxCollider.enabled = true;
    }

    private void Move()
    {
        if (_moveInput.x < 0)
        {
            _spriteRenderer.flipX = true;
        }

        else if (_moveInput.x > 0)
        {
            _spriteRenderer.flipX = false;
        }

        Vector2 movement = new Vector2(_moveInput.x * _moveSpeed, _moveInput.y * _moveSpeed);

        _rigidbody.linearVelocity = movement;
    }

}
