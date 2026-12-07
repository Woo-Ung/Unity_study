using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public class CubeInputController : MonoBehaviour
{
    [SerializeField] private InputAction _primaryButtonAction;
    [SerializeField] private InputActionReference _triggerValueReference;
    [SerializeField] private InputActionReference _thumbstickReference;
    [SerializeField] private float _moveSpeed = 1f;

    private Renderer _renderer;
    private Vector3 _startScale;
    private bool _isRed;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _startScale = transform.localScale;
    }

    private void OnEnable()
    {
        _primaryButtonAction.Enable();
    }

    private void Update()
    {
        ChangeColor();
        ChangeSize();
        Move();
    }

    private void OnDisable()
    {
        _primaryButtonAction.Disable();
    }

    private void ChangeColor()
    {
        if(!_primaryButtonAction.WasPressedThisFrame())
        {
            return;
        }

        _isRed = !_isRed;
        _renderer.material.color = _isRed ? Color.red : Color.white;
    }

    private void ChangeSize()
    {
        float triggerValue = _triggerValueReference.action.ReadValue<float>();
        transform.localScale = _startScale * (1 +  triggerValue);
    }

    private void Move()
    {
        Vector2 thumbStick = _thumbstickReference.action.ReadValue<Vector2>();
        transform.Translate(thumbStick.x * _moveSpeed * Time.deltaTime, 0, thumbStick.y * _moveSpeed * Time.deltaTime);
    }

}
