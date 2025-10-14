using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class ThrowableCapture : MonoBehaviour
{
    public Vector3 ReleasePosition { get; private set; }
    public Vector3 ReleaseVelocity { get; private set; }
    public bool HasBeenReleased { get; private set; }

    XRGrabInteractable grab;
    Rigidbody rb;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        grab.selectExited.AddListener(OnRelease);
    }

    void OnRelease(SelectExitEventArgs _)
    {
        ReleasePosition = transform.position;
        ReleaseVelocity = rb.velocity;
        HasBeenReleased = true;
    }

    void OnDestroy()
    {
        if (grab) grab.selectExited.RemoveListener(OnRelease);
    }
}
