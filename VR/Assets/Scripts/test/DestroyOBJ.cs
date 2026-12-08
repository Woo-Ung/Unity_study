using UnityEngine;

public class DestroyOBJ : MonoBehaviour, IDamageable
{
    public void Damaged()
    {
        Destroy(gameObject);
    }
}
