using UnityEngine;

public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _height = 20f;

    private void LateUpdate()
    {
        FollowTarget();
    }

    private void FollowTarget()
    {
        Vector3 targetPosition = _target.position;
        transform.position = new Vector3(targetPosition.x, _height, targetPosition.z);
    }
}
