using UnityEngine;
using UnityEngine.UIElements;

public class EnemyNoticeCollider : MonoBehaviour
{
    [SerializeField] private LayerMask _playerLayer;

    private EnemyMovement _enemy;
    private float _radius;
    private Collider2D _sphereCollider;
    
    private void Awake()
    {
        _enemy = GetComponent<EnemyMovement>();
        _radius = _enemy._noticeRange;
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        Notice();
    }

    private void OnDrawGizmos()
    {
        DrawCircleGizmos();
    }

    private void Notice()
    {
        _sphereCollider = Physics2D.OverlapCircle(transform.position, _radius, _playerLayer);

        if(_sphereCollider != null )
        {
            _enemy.NoticePlayer(_sphereCollider.gameObject.transform);
        }
        else 
        {
            _enemy.NoticePlayer(null);
        }
    }

    private void DrawCircleGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
