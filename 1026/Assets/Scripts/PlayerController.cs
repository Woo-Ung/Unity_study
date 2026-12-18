
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float maxSlopeAngle = 45f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 5f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private float groundStickForce = 2f;

    private Rigidbody rb;
    private CapsuleCollider capsule;

    private Vector3 moveInput;
    private Vector3 groundNormal = Vector3.up;

    private bool isGrounded;
    private bool jumpRequested;
    private bool isJumping;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsule = GetComponent<CapsuleCollider>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode =
            CollisionDetectionMode.Continuous;
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        moveInput = new Vector3(x, 0f, z).normalized;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        CheckGround();

        if (jumpRequested && isGrounded)
        {
            Jump();
        }
        else
        {
            Move();
        }

        jumpRequested = false;
    }

    private void CheckGround()
    {
        Bounds bounds = capsule.bounds;

        float radius = capsule.radius * 0.9f;

        Vector3 origin = bounds.center;
        float distance =
            bounds.extents.y - radius
            + groundCheckDistance;

        bool hitGround = Physics.SphereCast(
            origin,
            radius,
            Vector3.down,
            out RaycastHit hit,
            distance,
            groundLayer,
            QueryTriggerInteraction.Ignore
        );

        if (!hitGround)
        {
            isGrounded = false;
            groundNormal = Vector3.up;
            return;
        }

        float slopeAngle = Vector3.Angle(
            hit.normal,
            Vector3.up
        );

        if (slopeAngle > maxSlopeAngle)
        {
            isGrounded = false;
            groundNormal = Vector3.up;
            return;
        }

        if (isJumping)
        {
            if (rb.linearVelocity.y > 0.1f)
            {
                isGrounded = false;
                return;
            }

            isJumping = false;
        }

        isGrounded = true;
        groundNormal = hit.normal;
    }


    private void Move()
    {
        Vector3 velocity = rb.linearVelocity;

        if (isGrounded)
        {
            // 이동 입력이 없는 경우
            if (moveInput.sqrMagnitude < 0.01f)
            {
                // 경사면에서 정지
                rb.linearVelocity = Vector3.zero;

                // 경사면 아래로 미끄러지는 중력 성분 제거
                Vector3 gravity = Physics.gravity;
                Vector3 slopeGravity =
                    Vector3.ProjectOnPlane(gravity, groundNormal);

                rb.AddForce(
                    -slopeGravity,
                    ForceMode.Acceleration
                );

                return;
            }

            // 이동 입력이 있는 경우
            Vector3 slopeDirection =
                Vector3.ProjectOnPlane(
                    moveInput,
                    groundNormal
                ).normalized;

            Vector3 targetVelocity =
                slopeDirection * moveSpeed;

            // 경사면에서 뜨는 현상 방지
            targetVelocity.y -= groundStickForce;

            rb.linearVelocity = targetVelocity;
        }
        else
        {
            // 공중에서는 Y축 속도 유지
            rb.linearVelocity = new Vector3(
                moveInput.x * moveSpeed,
                velocity.y,
                moveInput.z * moveSpeed
            );
        }
    }


    private void Jump()
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.y = 0f;
        rb.linearVelocity = velocity;

        rb.AddForce(
            Vector3.up * jumpForce,
            ForceMode.Impulse
        );

        isGrounded = false;
        isJumping = true;
    }
}
