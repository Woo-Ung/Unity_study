using UnityEngine;

public class DestroyCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<IDamageable>(out IDamageable enemy))
        {
            enemy.Damaged();
        }
    }
}
