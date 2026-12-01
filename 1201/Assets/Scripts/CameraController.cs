using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private InputActionReference _switchCamAction;
    // 구버전 : CinemachineVirtualCamera
    [SerializeField] private CinemachineCamera _camera;

    private void OnEnable()
    {
        ActivateInputActions();
        BindInputEvents();
    }

    private void OnDisable()
    {        
        UnbindInputEvents();
        DeactivateInputActions();
    }


    private void BindInputEvents()
    {
        _switchCamAction.action.performed += HandCameraPriority;
    }

    private void UnbindInputEvents()
    {
        _switchCamAction.action.performed -= HandCameraPriority;
    }

    private void ActivateInputActions()
    {
        _switchCamAction.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _switchCamAction.action.Disable();
    }

    private void HandCameraPriority(InputAction .CallbackContext context)
    {
        if(_camera.Priority == 0)
        { 
        
            _camera.Priority = 2;
        }
        else if (_camera.Priority == 2)
        {
            _camera.Priority = 0;
        }
    }

}
