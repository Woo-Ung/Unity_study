using UnityEngine;

public class TorchSwitch : MonoBehaviour
{
    private Light _light;

    private void Awake()
    {
        CacheLight();
    }

    private void Start()
    {
        TurnOff();
    }

    private void CacheLight()
    {
        _light = GetComponent<Light>();
    }

    private void TurnOff()
    {
        _light.enabled = false;
    }
}
