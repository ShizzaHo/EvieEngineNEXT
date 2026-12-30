using UnityEngine;
using System.Collections.Generic;

[DisallowMultipleComponent, RequireComponent(typeof(Rigidbody))]
public class FPCController : MonoBehaviour
{
    [Header("Доступ на сцене")]
    [Tooltip("Первый активный компонент с этим флажком доступен через FPCController.Instance.")]
    public bool useSingleton;

    private static readonly List<FPCController> active = new List<FPCController>();
    public static FPCController Instance => active.Find(item => item && item.useSingleton && item.isActiveAndEnabled);

    [Header("Привязки")]
    public Rigidbody rb;
    public Transform cameraTransform;
    public Transform groundCheck;

    [Header("Движение")]
    [Min(0)] public float walkSpeed = 10f;
    [Min(0)] public float sprintSpeed = 15f;
    [Min(0)] public float acceleration = 65f;
    [Min(0)] public float braking = 85f;
    [Min(0)] public float airAcceleration = 18f;

    [Header("Опора")]
    [Min(0)] public float groundDistance = 1.05f;
    [Min(0.01f)] public float probeRadius = 0.45f;
    [Tooltip("Максимальный угол подъёма в градусах. Более крутые поверхности не дают опоры для прыжка.")]
    [Range(0, 85)] public float maxSlope = 50f;
    [Min(1)] public float slopeGravityMultiplier = 2.5f;
    public LayerMask groundLayer = ~0;

    [Header("Прыжок")]
    [Min(0)] public float jumpForce = 6f;
    [Min(1)] public float fallMultiplier = 2.5f;
    [Min(0)] public float jumpBuffer = 0.12f;
    [Min(0)] public float coyoteTime = 0.1f;

    public bool IsGrounded { get; private set; }
    public bool OnSteepSlope { get; private set; }
    public float SlopeAngle => Vector3.Angle(Vector3.up, GroundNormal);
    public bool MovementEnabled { get; private set; } = true;
    public bool JumpEnabled { get; private set; } = true;
    public Vector3 Velocity => rb ? rb.linearVelocity : Vector3.zero;
    public Vector3 RelativeVelocity => Velocity - SupportVelocity;
    public float FallSpeed { get; private set; }
    public float LastLandTime { get; private set; } = float.NegativeInfinity;
    public float LandingSpeed { get; private set; }
    public event System.Action Jumped;
    public event System.Action<float> Landed;
    public float LastJumpTime { get; private set; } = float.NegativeInfinity;
    public virtual float CameraHeightOffset => 0f;
    public virtual bool IsMoving => IsGrounded && HasInput &&
        Vector3.ProjectOnPlane(rb.linearVelocity - SupportVelocity, Vector3.up).sqrMagnitude > 0.04f;
    public bool IsSprinting => WantsSprint && IsMoving;

    protected FPCCamera View { get; private set; }
    protected Vector2 MoveInput { get; set; }
    protected bool SprintHeld { get; set; }
    protected bool JumpHeld { get; set; }
    protected bool HasInput => MoveInput.sqrMagnitude > 0.001f;
    protected virtual bool WantsSprint => SprintHeld;
    protected virtual float MoveSpeed => WantsSprint ? sprintSpeed : walkSpeed;
    protected virtual bool CanJump => true;
    protected bool JumpPending => MovementEnabled && JumpEnabled && Time.fixedTime <= jumpUntil && Time.fixedTime <= groundedUntil &&
                                  CanJump && jumpForce > 0;
    protected virtual Vector3 SupportVelocity => Vector3.zero;
    protected Vector3 GroundNormal { get; private set; } = Vector3.up;
    protected float MinGroundY => Mathf.Cos(maxSlope * Mathf.Deg2Rad);
    protected Vector3 MoveDirection { get; private set; }

    private readonly RaycastHit[] hits = new RaycastHit[16];
    private CapsuleCollider bodyCapsule;
    private Vector3 steepNormal;
    private float jumpUntil = float.NegativeInfinity;
    private float groundedUntil = float.NegativeInfinity;

    protected virtual void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody>();
        bodyCapsule = rb.GetComponent<CapsuleCollider>();
        if (cameraTransform) View = cameraTransform.GetComponentInParent<FPCCamera>();
        rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    public void EnableMovement() => MovementEnabled = true;
    public void DisableMovement()
    {
        MovementEnabled = false;
        ClearInput();
        OnSteepSlope = false;
        GroundNormal = Vector3.up;
    }

    public void EnableJump() => JumpEnabled = true;
    public void DisableJump()
    {
        JumpEnabled = JumpHeld = false;
        jumpUntil = float.NegativeInfinity;
    }

    public void SetWalkSpeed(float speed) => walkSpeed = Mathf.Max(0, speed);
    public void SetSprintSpeed(float speed) => sprintSpeed = Mathf.Max(0, speed);
    public void Jump() { if (MovementEnabled && JumpEnabled) RequestJump(); }
    public virtual void AddImpulse(Vector3 impulse)
    {
        if (rb && !rb.isKinematic) rb.AddForce(impulse, ForceMode.Impulse);
    }
    public void AddForce(Vector3 direction, float impulse) => AddImpulse(direction.normalized * impulse);

    public virtual void Teleport(Vector3 position)
    {
        ResetMotion();
        rb.position = position;
        if (rb.isKinematic) return;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    protected virtual void OnEnable() => active.Add(this);

    protected virtual void OnDisable()
    {
        active.Remove(this);
        ResetMotion();
    }

    protected virtual void ResetMotion()
    {
        ClearInput();
        FallSpeed = LandingSpeed = 0;
        LastJumpTime = LastLandTime = float.NegativeInfinity;
        IsGrounded = false;
        groundedUntil = float.NegativeInfinity;
    }

    protected virtual void ClearInput()
    {
        MoveInput = Vector2.zero;
        SprintHeld = JumpHeld = false;
        jumpUntil = float.NegativeInfinity;
    }

    protected virtual void Update()
    {
        if (!MovementEnabled || Time.timeScale <= 0 || !Application.isFocused || (View && !View.HasControl))
            ClearInput();
        else
            ReadInput();
    }

    protected virtual void ReadInput()
    {
        MoveInput = Vector2.ClampMagnitude(new Vector2(
            Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
        SprintHeld = Input.GetKey(KeyCode.LeftShift);
        JumpHeld = JumpEnabled && Input.GetKey(KeyCode.Space);
        if (Input.GetKeyDown(KeyCode.Space)) Jump();
    }

    protected void RequestJump() => jumpUntil = Time.time + Mathf.Max(jumpBuffer, Time.fixedDeltaTime);

    protected virtual void FixedUpdate()
    {
        if (rb.isKinematic)
        {
            IsGrounded = OnSteepSlope = false;
            GroundNormal = Vector3.up;
            groundedUntil = jumpUntil = float.NegativeInfinity;
            return;
        }

        float yaw = View ? View.Yaw : (cameraTransform ? cameraTransform : transform).eulerAngles.y;
        MoveDirection = Quaternion.Euler(0, yaw, 0) * new Vector3(MoveInput.x, 0, MoveInput.y);
        bool wasGrounded = IsGrounded;
        steepNormal = Vector3.zero;
        IsGrounded = ResolveGround(out var hit);
        OnSteepSlope = !IsGrounded && steepNormal.y > 0 && rb.linearVelocity.y <= 0.25f;
        bool landed = !wasGrounded && IsGrounded && FallSpeed > 0;
        if (landed)
        {
            LandingSpeed = FallSpeed;
            LastLandTime = Time.fixedTime;
        }
        FallSpeed = IsGrounded ? 0 : Mathf.Max(FallSpeed, -rb.linearVelocity.y);
        GroundNormal = IsGrounded ? hit.normal : OnSteepSlope ? steepNormal : Vector3.up;
        if (IsGrounded) groundedUntil = Time.fixedTime + coyoteTime;
        else if (OnSteepSlope) groundedUntil = float.NegativeInfinity;

        BeforeMove(hit);
        Vector3 support = SupportVelocity;
        Vector3 velocity = Move(rb.linearVelocity - support);
        // At the foot of a ramp the floor and the steep face can both be in reach.
        // Do not let the contact solver turn horizontal input into upward motion.
        if (steepNormal.y > 0 && !OnSteepSlope && velocity.y <= 0.25f)
        {
            var outward = Vector3.ProjectOnPlane(steepNormal, Vector3.up).normalized;
            velocity -= outward * Mathf.Min(0, Vector3.Dot(velocity, outward));
        }
        bool jumped = JumpPending;
        if (jumped)
        {
            velocity.y = jumpForce;
            LastJumpTime = Time.fixedTime;
            IsGrounded = false;
            jumpUntil = groundedUntil = float.NegativeInfinity;
            OnJump();
        }
        else if (!IsGrounded && !OnSteepSlope && rb.useGravity)
            velocity = ApplyGravity(velocity);

        rb.linearVelocity = velocity + support;
        if (landed) Landed?.Invoke(LandingSpeed);
        if (jumped) Jumped?.Invoke();
    }

    protected virtual void BeforeMove(RaycastHit ground) { }
    protected virtual void OnJump() { }

    protected virtual Vector3 Move(Vector3 velocity)
    {
        if (OnSteepSlope) return SlideDownSlope(velocity);
        if (!IsGrounded && !HasInput) return velocity;
        var normal = GroundNormal;
        var target = Vector3.ProjectOnPlane(MoveDirection, normal).normalized * (MoveInput.magnitude * MoveSpeed);
        float rate = IsGrounded ? (HasInput ? acceleration : braking) : airAcceleration;
        var tangent = Vector3.MoveTowards(Vector3.ProjectOnPlane(velocity, normal), target,
            rate * Time.fixedDeltaTime);
        return tangent + normal * Vector3.Dot(velocity, normal);
    }

    protected Vector3 SlideDownSlope(Vector3 velocity)
    {
        var downhill = Vector3.ProjectOnPlane(Physics.gravity, GroundNormal);
        var tangent = Vector3.ProjectOnPlane(velocity, GroundNormal);
        var direction = downhill.normalized;
        tangent -= direction * Mathf.Min(0, Vector3.Dot(tangent, direction));
        // Rigidbody gravity already contributes one copy of the tangential acceleration.
        if (rb.useGravity)
            tangent += downhill * ((slopeGravityMultiplier - 1f) * Time.fixedDeltaTime);
        return tangent;
    }

    protected virtual Vector3 ApplyGravity(Vector3 velocity)
    {
        if (velocity.y < 0)
            velocity.y += Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
        return velocity;
    }

    protected virtual bool ResolveGround(out RaycastHit hit) =>
        ProbeGround(0, out hit) && Vector3.Dot(rb.linearVelocity, hit.normal) <= 0.25f;

    protected bool ProbeGround(float extraDistance, out RaycastHit ground)
    {
        Vector3 origin = groundCheck ? groundCheck.position : rb.position;
        float reach = Mathf.Max(0, groundDistance + extraDistance - probeRadius);
        float radius = probeRadius;
        float bottom = groundDistance;
        if (bodyCapsule && bodyCapsule.direction == 1)
        {
            var scale = bodyCapsule.transform.lossyScale;
            radius = bodyCapsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            bottom = origin.y - bodyCapsule.bounds.min.y;
        }
        // A narrower probe touches an inclined plane later than the capsule.
        float padding = Mathf.Max(0, radius - probeRadius);
        float castLength = Mathf.Max(reach, bottom - radius + (padding + .025f) / .1f);
        int count = Physics.SphereCastNonAlloc(origin, probeRadius, Vector3.down, hits,
            castLength, groundLayer, QueryTriggerInteraction.Ignore);
        ground = default;
        float nearest = float.PositiveInfinity;
        float closestSteep = float.PositiveInfinity;
        float minY = MinGroundY;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.rigidbody == rb || hit.normal.y < .1f) continue;
            float gap = (hit.distance - bottom + radius) * hit.normal.y - padding;
            if (hit.normal.y + .0001f < minY)
            {
                if (gap <= .025f && gap < closestSteep)
                {
                    closestSteep = gap;
                    steepNormal = hit.normal;
                }
                continue;
            }
            if ((hit.distance > reach && gap > .015f) || hit.distance >= nearest) continue;
            nearest = hit.distance;
            ground = hit;
        }
        return nearest < float.PositiveInfinity;
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Vector3 origin = groundCheck ? groundCheck.position : transform.position;
        Gizmos.DrawWireSphere(origin + Vector3.down * Mathf.Max(0, groundDistance - probeRadius), probeRadius);
    }
}
