using UnityEngine;

public class bullet : MonoBehaviour
{
    [SerializeField] private float _shootPower;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        Shoot();
    }

    private void Shoot()
    {
        _rigidbody.AddForce(transform.forward * _shootPower, ForceMode.Impulse);
    }
}
