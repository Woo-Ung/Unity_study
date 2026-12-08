using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootBullet : MonoBehaviour
{
    [SerializeField] private GameObject _bullet;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private InputActionReference _shoot;         

    public void Shoot()
    {
        Instantiate(_bullet, _muzzle.position, _muzzle.rotation);
    }
}
