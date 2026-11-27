using UnityEngine;

/// <summary>
/// Keeps the player stationary and lets the player look around from a fixed point.
/// Attach this to the yaw pivot; assign the pitch pivot and camera in the Inspector.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] private Transform pitchPivot;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float lookSmoothTime = 0.08f;
    [SerializeField] private float yawLimit = 75f;
    [SerializeField] private float pitchDownLimit = 55f;
    [SerializeField] private float pitchUpLimit = 45f;
    [SerializeField] private bool lockCursorOnStart = true;

    [Header("Subtle idle motion")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float breathingAmplitude = 0.012f;
    [SerializeField] private float breathingFrequency = 0.8f;
    [SerializeField] private Vector2 microMovementInterval = new Vector2(4f, 9f);
    [SerializeField] private float microMovementDegrees = 0.18f;
    [SerializeField] private float microMovementSmoothTime = 0.5f;

    private float targetYaw;
    private float targetPitch;
    private float yawVelocity;
    private float pitchVelocity;
    private float microTimer;
    private Vector2 microTarget;
    private Vector2 microCurrent;
    private Vector2 microVelocity;
    private Vector3 cameraStartLocalPosition;
    private Quaternion cameraStartLocalRotation;

    private void Awake()
    {
        if (pitchPivot == null)
        {
            Debug.LogError("PlayerController: Assign Pitch Pivot in the Inspector.", this);
            enabled = false;
            return;
        }

        if (cameraTransform == null)
            cameraTransform = Camera.main != null ? Camera.main.transform : null;

        if (cameraTransform != null)
        {
            cameraStartLocalPosition = cameraTransform.localPosition;
            cameraStartLocalRotation = cameraTransform.localRotation;
        }
        else
        {
            Debug.LogWarning("PlayerController: No camera assigned; idle camera motion is disabled.", this);
        }

        targetYaw = NormalizeAngle(transform.localEulerAngles.y);
        targetPitch = NormalizeAngle(pitchPivot.localEulerAngles.x);
        microTimer = Random.Range(microMovementInterval.x, microMovementInterval.y);
    }

    private void Start()
    {
        if (lockCursorOnStart)
            Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        ReadLookInput();
        SmoothLook();
        UpdateIdleMotion();

        if (Input.GetKeyDown(KeyCode.Escape))
            Cursor.lockState = CursorLockMode.None;

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked && lockCursorOnStart)
            Cursor.lockState = CursorLockMode.Locked;
    }

    private void ReadLookInput()
    {
        // Intentionally no movement input: the player remains fixed in the office.
        targetYaw += Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        targetPitch -= Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
        targetYaw = Mathf.Clamp(targetYaw, -yawLimit, yawLimit);
        targetPitch = Mathf.Clamp(targetPitch, -pitchDownLimit, pitchUpLimit);
    }

    private void SmoothLook()
    {
        float yaw = Mathf.SmoothDampAngle(transform.localEulerAngles.y, targetYaw,
            ref yawVelocity, lookSmoothTime);
        float pitch = Mathf.SmoothDampAngle(pitchPivot.localEulerAngles.x, targetPitch,
            ref pitchVelocity, lookSmoothTime);

        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        pitchPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void UpdateIdleMotion()
    {
        if (cameraTransform == null)
            return;

        float breathing = Mathf.Sin(Time.time * breathingFrequency * Mathf.PI * 2f) * breathingAmplitude;
        cameraTransform.localPosition = cameraStartLocalPosition + Vector3.up * breathing;

        microTimer -= Time.deltaTime;
        if (microTimer <= 0f)
        {
            microTarget = new Vector2(
                Random.Range(-microMovementDegrees, microMovementDegrees),
                Random.Range(-microMovementDegrees, microMovementDegrees));
            microTimer = Random.Range(microMovementInterval.x, microMovementInterval.y);
        }

        microCurrent = Vector2.SmoothDamp(microCurrent, microTarget, ref microVelocity,
            microMovementSmoothTime);
        cameraTransform.localRotation = cameraStartLocalRotation *
            Quaternion.Euler(microCurrent.x, microCurrent.y, 0f);
    }

    private static float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }

    private void OnDisable()
    {
        if (lockCursorOnStart)
            Cursor.lockState = CursorLockMode.None;
    }
}
