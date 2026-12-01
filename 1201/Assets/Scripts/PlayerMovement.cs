using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveActionRef;
    [SerializeField] private float _moveSpeed;

    private Vector2 _moveInput;

    private void OnEnable()
    {
        ActivateInputActions();
        BindInputEvents();
    }

    private void Update() => Move();

    private void OnDisable()
    {
        UnbindInputEvents();
        DeactivateInputActions();
        ClearMoveInput();
    }

    private void ActivateInputActions()
    {
        _moveActionRef.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _moveActionRef.action.Disable();
    }

    private void BindInputEvents()
    {
        _moveActionRef.action.performed += HandleMovePerformed;
        _moveActionRef.action.canceled += HandleMoveCanceled;
    }

    private void UnbindInputEvents()
    {
        _moveActionRef.action.performed -= HandleMovePerformed;
        _moveActionRef.action.canceled -= HandleMoveCanceled;
    }

    private void HandleMovePerformed(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.ReadValue<Vector2>();
    }

    private void HandleMoveCanceled(InputAction.CallbackContext ctx) => ClearMoveInput();

    private void ClearMoveInput()
    {
        _moveInput = Vector2.zero;
    }

    private void Move()
    {
        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);
        transform.Translate(direction * _moveSpeed * Time.deltaTime);
    }
}