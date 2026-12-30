using UnityEngine;

[RequireComponent(typeof(CapsuleCollider))]
public class DynamicFPCController : FPCController
{
    public new static DynamicFPCController Instance => FPCController.Instance as DynamicFPCController;

    [Header("Приседание")]
    public KeyCode crouchKey = KeyCode.LeftControl;
    [Min(0.1f)] public float crouchHeight = 1.2f;
    [Min(0.1f)] public float stanceSpeed = 5f;
    [Min(0)] public float crouchSpeed = 4f;
    public LayerMask obstacleLayers = ~0;

    [Header("Подкат")]
    public bool allowSlide = true;
    [Min(0)] public float slideThreshold = 8f;
    [Min(0)] public float slideDuration = 0.65f;
    [Min(0)] public float slideBraking = 10f;
    [Tooltip("Скорость поворота подката за камерой, градусов в секунду. 0 отключает руление.")]
    [Min(0)] public float slideTurnSpeed = 240f;
    [Tooltip("От этого угла удержание приседания запускает подкат без разбега.")]
    [Range(1, 85)] public float downhillSlideAngle = 20f;
    [Min(1)] public float maxSlideSpeed = 35f;
    [Tooltip("Доля скорости, сохраняемая при выезде со склона на ровную поверхность.")]
    [Range(0, 1)] public float slideCarry = .8f;

    [Header("Ступени и спуски")]
    [Min(0)] public float stepHeight = 0.32f;
    [Min(0)] public float snapDistance = 0.25f;
    public bool followPlatforms = true;

    [Header("Прыжок и импульсы")]
    [Min(1)] public float releasedJumpGravity = 3f;
    [Min(0)] public float knockbackDuration = 0.18f;

    public bool IsCrouching => capsule && capsule.height < standingHeight - 0.001f;
    public bool IsSliding { get; private set; }
    public override float CameraHeightOffset
    {
        get
        {
            if (!capsule) return 0f;
            float height = capsule.height;
            if (rb.interpolation == RigidbodyInterpolation.Interpolate && isActiveAndEnabled)
                height = Mathf.Lerp(previousHeight, height, (Time.time - Time.fixedTime) / Time.fixedDeltaTime);
            return (height - standingHeight) * HeightScale;
        }
    }
    public override bool IsMoving => !IsSliding && base.IsMoving;
    protected override bool WantsSprint => base.WantsSprint && !IsCrouching && !IsSliding;
    protected override float MoveSpeed => IsCrouching ? crouchSpeed : base.MoveSpeed;
    protected override Vector3 SupportVelocity => IsGrounded ? platformVelocity : Vector3.zero;

    private const float Skin = 0.015f;
    private readonly Collider[] overlaps = new Collider[16];
    private CapsuleCollider capsule;
    private Vector3 standingCenter;
    private float standingHeight, previousHeight;
    private bool crouchHeld, slidePressed, rising;
    private float slideEnd, freeUntil;
    private Vector3 descentVelocity;
    private float coastRemaining;
    private Transform platform;
    private Vector3 localContact, lastContact, platformVelocity;
    private float HeightScale => Mathf.Abs(transform.lossyScale.y);
    private float Radius => capsule.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
    private Vector3 Feet => rb.position + transform.TransformVector(standingCenter - Vector3.up * (standingHeight * 0.5f));

    protected override void Awake()
    {
        base.Awake();
        capsule = GetComponent<CapsuleCollider>();
        previousHeight = standingHeight = capsule.height;
        standingCenter = capsule.center;
        if (capsule.direction != 1 || capsule.isTrigger || standingHeight * HeightScale < 2 * Radius)
        {
            Debug.LogError("Dynamic FPC requires an upright, non-trigger Y capsule.", this);
            enabled = false;
        }
    }

    private bool scriptedCrouch;

    public void SetCrouch(bool held)
    {
        scriptedCrouch = held;
        crouchHeld = held;
        if (!held) slidePressed = false;
    }

    public void RequestSlide()
    {
        if (!MovementEnabled || !allowSlide) return;
        SetCrouch(true);
        slidePressed = true;
    }

    protected override void ReadInput()
    {
        base.ReadInput();
        crouchHeld = scriptedCrouch || Input.GetKey(crouchKey);
        slidePressed |= Input.GetKeyDown(crouchKey);
    }

    protected override void ClearInput()
    {
        base.ClearInput();
        scriptedCrouch = crouchHeld = slidePressed = false;
    }

    protected override void ResetMotion()
    {
        base.ResetMotion();
        platform = null;
        platformVelocity = Vector3.zero;
        IsSliding = rising = false;
        freeUntil = 0;
        slideEnd = 0;
        descentVelocity = Vector3.zero;
        coastRemaining = 0;
    }

    public override void AddImpulse(Vector3 impulse)
    {
        if (!rb || rb.isKinematic || impulse.sqrMagnitude == 0) return;
        base.AddImpulse(impulse);
        freeUntil = Time.time + knockbackDuration;
        descentVelocity = Vector3.zero;
        coastRemaining = 0;
        IsSliding = rising = false;
    }

    protected override bool ResolveGround(out RaycastHit hit)
    {
        bool canSnap = IsGrounded && !rising && Time.fixedTime >= freeUntil;
        if (!ProbeGround(canSnap ? snapDistance : 0, out hit)) return false;
        Vector3 relative = rb.linearVelocity - platformVelocity;
        if (rising && relative.y > 0) return false;
        float gap = hit.distance + Radius - ((groundCheck ? groundCheck.position : rb.position).y - Feet.y)
            - (Radius - probeRadius) / hit.normal.y;
        if (gap <= Skin || !canSnap || snapDistance <= 0)
            return Vector3.Dot(relative, hit.normal) <= 0.25f;
        if (gap > snapDistance || relative.y > 0.25f) return false;

        rb.position -= Vector3.up * (gap - Skin);
        return true;
    }

    protected override void BeforeMove(RaycastHit ground)
    {
        UpdatePlatform(ground);
        float now = Time.fixedTime;
        var horizontal = Vector3.ProjectOnPlane(rb.linearVelocity - SupportVelocity, Vector3.up);
        bool downhill = IsGrounded && SlopeAngle >= downhillSlideAngle;
        bool start = slidePressed && WantsSprint && horizontal.sqrMagnitude >= slideThreshold * slideThreshold;
        if (allowSlide && crouchHeld && IsGrounded && now >= freeUntil && (downhill || start))
            slideEnd = now + slideDuration;
        slidePressed = false;
        if (MovementEnabled && allowSlide && IsGrounded && !downhill && descentVelocity.y < 0 && !JumpPending)
        {
            // A sharp transition can consume nearly all tangential speed in the contact solver.
            Vector3 direction = Vector3.ProjectOnPlane(descentVelocity, GroundNormal).normalized;
            float carry = descentVelocity.magnitude * slideCarry;
            if (carry > crouchSpeed && !BrakingSlide)
            {
                var tangent = Vector3.ProjectOnPlane(rb.linearVelocity - SupportVelocity, GroundNormal);
                float current = Vector3.Dot(tangent, direction);
                rb.linearVelocity = SupportVelocity + tangent + direction * Mathf.Max(0, carry - current);
                coastRemaining = slideDuration;
            }
        }
        descentVelocity = Vector3.zero;
        if (!IsGrounded || downhill || JumpPending || !MovementEnabled ||
            BrakingSlide || !allowSlide)
            coastRemaining = 0;
        IsSliding = OnSteepSlope || coastRemaining > 0 || (allowSlide && IsGrounded && crouchHeld && now >= freeUntil &&
            (downhill || (now < slideEnd && horizontal.magnitude > crouchSpeed)));
        coastRemaining = Mathf.Max(0, coastRemaining - Time.fixedDeltaTime);
        if (!IsSliding) slideEnd = 0;
        UpdateStance();
        if (IsGrounded)
        {
            rising = false;
            if (HasInput && !JumpPending && !IsSliding && stepHeight > 0 && now >= freeUntil) TryStep();
        }
    }

    private void UpdateStance()
    {
        previousHeight = capsule.height;
        float low = Mathf.Clamp(crouchHeight, 2 * Radius / HeightScale, standingHeight);
        float next = Mathf.MoveTowards(capsule.height, crouchHeld ? low : standingHeight,
            stanceSpeed * Time.fixedDeltaTime);
        if (next == capsule.height || (next > capsule.height && !Fits(Feet, next))) return;
        capsule.height = next;
        capsule.center = standingCenter + Vector3.up * ((next - standingHeight) * 0.5f);
    }

    private bool Fits(Vector3 feet, float height)
    {
        float radius = Radius;
        int count = Physics.OverlapCapsuleNonAlloc(feet + Vector3.up * radius,
            feet + Vector3.up * (height * HeightScale - radius), Mathf.Max(0.001f, radius - Skin),
            overlaps, obstacleLayers, QueryTriggerInteraction.Ignore);
        if (count == overlaps.Length) return false;
        for (int i = 0; i < count; i++)
            if (overlaps[i].attachedRigidbody != rb) return false;
        return true;
    }

    private void TryStep()
    {
        Vector3 feet = Feet;
        Vector3 forward = MoveDirection.normalized;
        float travel = Mathf.Min(MoveSpeed * Time.fixedDeltaTime, Radius);
        float reach = Radius + travel;
        if (!Physics.Raycast(feet + Vector3.up * Skin, forward, out var face, reach,
                obstacleLayers, QueryTriggerInteraction.Ignore) || face.rigidbody == rb ||
            face.normal.y >= MinGroundY) return;

        Vector3 above = feet + forward * (face.distance + 2 * Skin) + Vector3.up * (stepHeight + Skin);
        if (!Physics.Raycast(above, Vector3.down, out var top, stepHeight, groundLayer,
                QueryTriggerInteraction.Ignore) || top.rigidbody == rb || top.normal.y < MinGroundY) return;

        float rise = top.point.y - feet.y;
        Vector3 lift = Vector3.up * (rise + Skin);
        if (rise <= Skin || rise > stepHeight || !Fits(feet + lift, capsule.height) ||
            !Fits(feet + lift + forward * travel, capsule.height)) return;
        rb.position += lift;
    }

    private void UpdatePlatform(RaycastHit hit)
    {
        Transform next = followPlatforms && IsGrounded ? hit.transform : null;
        Vector3 speed = Vector3.zero;
        if (next)
        {
            if (hit.rigidbody && (!hit.rigidbody.isKinematic || hit.rigidbody.linearVelocity.sqrMagnitude > 0))
                speed = hit.rigidbody.GetPointVelocity(hit.point);
            else if (next == platform)
                speed = (next.TransformPoint(localContact) - lastContact) / Time.fixedDeltaTime;
            localContact = next.InverseTransformPoint(hit.point);
            lastContact = hit.point;
        }
        if (next && next == platform)
            rb.linearVelocity += speed - platformVelocity;
        platformVelocity = speed;
        platform = next;
    }

    // Holding forward while turning the camera should not cancel the runout.
    private bool BrakingSlide => MoveInput.y < -0.1f;

    private Vector3 SteerSlide(Vector3 tangent, bool descending)
    {
        if (slideTurnSpeed <= 0 || !MovementEnabled || (!View && !cameraTransform) ||
            tangent.sqrMagnitude < .0001f) return tangent;

        float yaw = View ? View.Yaw : cameraTransform.eulerAngles.y;
        Vector3 heading = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
        Vector3 normal = GroundNormal;
        // Lift the horizontal heading onto the ramp without changing its compass direction.
        heading.y = -Vector3.Dot(heading, normal) / normal.y;
        if (descending && heading.y > 0)
        {
            // Only steer across the slope when looking uphill. Never convert gravity into a climb.
            Vector3 across = Vector3.Cross(normal, Vector3.up).normalized;
            heading = Vector3.Project(heading, across);
            if (heading.sqrMagnitude < .001f) return tangent;
        }

        float angle = Vector3.SignedAngle(tangent, heading, normal);
        float limit = slideTurnSpeed * Time.fixedDeltaTime;
        return Quaternion.AngleAxis(Mathf.Clamp(angle, -limit, limit), normal) * tangent;
    }

    protected override Vector3 Move(Vector3 velocity)
    {
        if (Time.fixedTime < freeUntil) return velocity;
        if (!IsSliding) return base.Move(velocity);
        if (OnSteepSlope || SlopeAngle >= downhillSlideAngle)
        {
            descentVelocity = SteerSlide(Vector3.ClampMagnitude(SlideDownSlope(velocity), maxSlideSpeed), true);
            return descentVelocity;
        }
        var tangent = Vector3.ProjectOnPlane(velocity, GroundNormal);
        var steered = SteerSlide(tangent, false);
        return velocity - tangent + Vector3.MoveTowards(steered, Vector3.zero, slideBraking * Time.fixedDeltaTime);
    }

    protected override void OnJump()
    {
        rising = true;
        descentVelocity = Vector3.zero;
        IsSliding = false;
        platform = null;
        platformVelocity = Vector3.zero;
    }

    protected override Vector3 ApplyGravity(Vector3 velocity)
    {
        if (velocity.y <= 0) rising = false;
        if (rising && !JumpHeld)
            velocity.y += Physics.gravity.y * (releasedJumpGravity - 1f) * Time.fixedDeltaTime;
        return base.ApplyGravity(velocity);
    }
}

