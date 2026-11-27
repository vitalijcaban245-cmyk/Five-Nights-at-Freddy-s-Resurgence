using System;
using UnityEngine;

/// <summary>
/// Controls one door and its corridor light on each side of the office.
/// Press the configured key or click the configured 3D button to toggle that side.
/// The corridor light is on while its door is closed.
/// </summary>
public class DoorLightController : MonoBehaviour
{
    [Serializable]
    private class DoorSide
    {
        [Tooltip("Keyboard key used to toggle this side.")]
        public KeyCode toggleKey = KeyCode.Q;
        [Tooltip("Door transform whose local position is animated.")]
        public Transform door;
        [Tooltip("Optional button transform. Its collider and child colliders are clickable.")]
        public Transform button;
        [Tooltip("Door's local position while raised/open.")]
        public Vector3 openLocalPosition;
        [Tooltip("Door's local position while lowered/closed.")]
        public Vector3 closedLocalPosition;
        [Tooltip("Lights for this corridor; enabled while the door is closed.")]
        public Light[] corridorLights;
        [Tooltip("Whether this door starts closed.")]
        public bool startClosed;

        [NonSerialized] public bool isClosed;
        [NonSerialized] public bool initialized;
    }

    [Header("Sides")]
    [SerializeField] private DoorSide left = new DoorSide { toggleKey = KeyCode.Q };
    [SerializeField] private DoorSide right = new DoorSide { toggleKey = KeyCode.E };

    [Header("3D button interaction")]
    [SerializeField] private Camera interactionCamera;
    [SerializeField] private LayerMask buttonLayers = ~0;
    [SerializeField] private float interactionDistance = 4f;

    [Header("Door animation")]
    [SerializeField] private float animationSpeed = 5f;

    private void Awake()
    {
        InitializeSide(left, "left");
        InitializeSide(right, "right");

        if (interactionCamera == null)
            interactionCamera = Camera.main;
    }

    private void Update()
    {
        HandleKeyboard(left);
        HandleKeyboard(right);
        HandleMouseClick();

        AnimateSide(left);
        AnimateSide(right);
    }

    private void InitializeSide(DoorSide side, string sideName)
    {
        if (side.door == null)
        {
            Debug.LogError("DoorLightController: Assign the " + sideName + " door in the Inspector.", this);
            return;
        }

        side.isClosed = side.startClosed;
        side.door.localPosition = side.isClosed ? side.closedLocalPosition : side.openLocalPosition;
        SetLights(side, side.isClosed);
        side.initialized = true;
    }

    private void HandleKeyboard(DoorSide side)
    {
        if (side.initialized && Input.GetKeyDown(side.toggleKey))
            Toggle(side);
    }

    private void HandleMouseClick()
    {
        if (interactionCamera == null || !Input.GetMouseButtonDown(0))
            return;

        Ray ray = interactionCamera.ScreenPointToRay(Input.mousePosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, buttonLayers))
            return;

        if (IsButtonHit(hit.transform, left.button))
            Toggle(left);
        else if (IsButtonHit(hit.transform, right.button))
            Toggle(right);
    }

    private static bool IsButtonHit(Transform hit, Transform button)
    {
        return button != null && (hit == button || hit.IsChildOf(button));
    }

    private static void Toggle(DoorSide side)
    {
        if (!side.initialized)
            return;

        side.isClosed = !side.isClosed;
        SetLights(side, side.isClosed);
    }

    private void AnimateSide(DoorSide side)
    {
        if (!side.initialized)
            return;

        Vector3 target = side.isClosed ? side.closedLocalPosition : side.openLocalPosition;
        float blend = 1f - Mathf.Exp(-animationSpeed * Time.deltaTime);
        side.door.localPosition = Vector3.Lerp(side.door.localPosition, target, blend);

        if ((side.door.localPosition - target).sqrMagnitude < 0.0001f)
            side.door.localPosition = target;
    }

    private static void SetLights(DoorSide side, bool enabledState)
    {
        if (side.corridorLights == null)
            return;

        foreach (Light corridorLight in side.corridorLights)
        {
            if (corridorLight != null)
                corridorLight.enabled = enabledState;
        }
    }
}
