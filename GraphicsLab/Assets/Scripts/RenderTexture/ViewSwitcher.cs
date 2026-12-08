using UnityEngine;
using Unity.Cinemachine;

public class ViewSwitcher : MonoBehaviour
{
    private const int TOP_PRIORITY_ON = 20;
    private const int TOP_PRIORITY_OFF = 0;

    [SerializeField] private CinemachineCamera _topCamera;

    private bool _isTopView;
      
    public void OnToggleView()
    {
        ToggleTopView();
    }

    private void ToggleTopView()
    {
        _isTopView = !_isTopView;

        if(_isTopView)
        {
            _topCamera.Priority = TOP_PRIORITY_ON;
        }
        else
        {
            _topCamera.Priority = TOP_PRIORITY_OFF;
        }
    }
}
