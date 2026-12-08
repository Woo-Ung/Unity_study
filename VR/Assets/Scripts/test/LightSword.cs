using System;
using Unity.VisualScripting;
using UnityEngine;

public class LightSword : MonoBehaviour
{
    [SerializeField] private GameObject _blade;
    [SerializeField] private float _coolTime;

    private void Awake()
    {
        _blade.transform.localScale = new Vector3(1,0,1);
    }

    public void BladeOn()
    {
        float currentTime = 0f;
        while(_coolTime > currentTime)
        {
            currentTime += Time.deltaTime;
            float a = Mathf.Lerp(0, 1, currentTime / _coolTime);
            _blade.transform.localScale = new Vector3(1, a, 1);
        }
    }

    public void BladeOff()
    {
        float currentTime = 0f;
        while (_coolTime > currentTime)
        {
            currentTime += Time.deltaTime;
            float a = Mathf.Lerp(1, 0, currentTime / _coolTime);
            _blade.transform.localScale = new Vector3(1, a, 1);
        }
    }
    
}