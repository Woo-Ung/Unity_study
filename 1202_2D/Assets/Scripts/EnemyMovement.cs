using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private const string ISMOVING = "IsMoving";

    [field: SerializeField] public float _noticeRange { get; private set; }

    [SerializeField] private float _moveSpeed;   
    [SerializeField] private bool _isMelee;

    private Transform _player;
    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
        _animator.SetBool(ISMOVING, false);
    }

    private void FixedUpdate()
    {
        ChasePlayer();
    }

    public void NoticePlayer(Transform player)
    {
        _player = player;
    }

    private void ChasePlayer()
    {
        if(_player == null)
        {
            return;
        }

        Vector2 toPlayer = _player.position - transform.position;

        float distance = toPlayer.magnitude;

        if (distance < _noticeRange && distance > 1f)
        {
            _animator.SetBool(ISMOVING, true);
            Vector2 direction = toPlayer.normalized;

            if(direction.x > 0)
            {
                _spriteRenderer.flipX = false;
            }

            else if (direction.x < 0)
            {
                _spriteRenderer.flipX = true;
            }

            _rigidbody.linearVelocity = direction * _moveSpeed;
        }
        else
        {
            _animator.SetBool(ISMOVING, false);
            _rigidbody.linearVelocity = Vector2.zero;
        }
    }
}
