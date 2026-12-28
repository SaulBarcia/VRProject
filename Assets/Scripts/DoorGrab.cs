using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class DoorGrab : MonoBehaviour
{
    [SerializeField] private HingeJoint doorHinge;
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private float motorSpeed = 90f;
    [SerializeField] private float motorForce = 250f;
    [SerializeField] private float deadZone = 0.04f;
    [Tooltip("Multiplicador de aceleración/frenado de la rampa del motor.")]
    [SerializeField] private float rampMultiplier = 4f;
    [Tooltip("Si es true, apaga useMotor al soltar para no pelear con el joint.")]
    [SerializeField] private bool disableMotorOnRelease = true;

    private Transform _hand;
    private bool _grabbed;
    private float _currentVelocity;

    private void Reset()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        doorHinge = GetComponentInParent<HingeJoint>();
    }

    private void OnEnable()
    {
        if (grabInteractable == null) grabInteractable = GetComponent<XRGrabInteractable>();
        if (grabInteractable == null) return;

        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        if (grabInteractable == null) return;
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
        StopMotor();
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        _hand = args.interactorObject.transform;
        _grabbed = true;
        _currentVelocity = 0f;

        if (doorHinge == null) return;

        // Evita heredar targetVelocity de un agarre anterior antes del primer FixedUpdate
        JointMotor motor = doorHinge.motor;
        motor.targetVelocity = 0f;
        motor.force = motorForce;
        motor.freeSpin = false;
        doorHinge.motor = motor;
        doorHinge.useMotor = true;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        StopMotor();
    }

    private void FixedUpdate()
    {
        if (!_grabbed || _hand == null || doorHinge == null) return;

        // Lado al que está la mano respecto al plano de la puerta
        Vector3 hingeAxisWorld = doorHinge.transform.TransformDirection(doorHinge.axis).normalized;
        Vector3 doorNormal = Vector3.Cross(hingeAxisWorld, doorHinge.transform.up);
        if (doorNormal.sqrMagnitude < 0.001f)
            doorNormal = doorHinge.transform.forward;
        else
            doorNormal.Normalize();

        Vector3 hingePivot = doorHinge.transform.TransformPoint(doorHinge.anchor);
        Vector3 axisWorld = doorHinge.transform.TransformDirection(doorHinge.axis).normalized;

        Vector3 handleDir = Vector3.ProjectOnPlane(transform.position - hingePivot, axisWorld);
        Vector3 handDir = Vector3.ProjectOnPlane(_hand.position - hingePivot, axisWorld);

        float desiredVelocity = 0f;
        if (handleDir.sqrMagnitude > 0.0001f && handDir.sqrMagnitude > 0.0001f)
        {
            float angleDeg = Vector3.SignedAngle(handleDir, handDir, axisWorld);
            if (Mathf.Abs(angleDeg) > 3f) // pequeña zona muerta en grados
            {
                // Si al probar va al revés, invierte el signo de este multiplicador
                desiredVelocity = Mathf.Clamp(angleDeg * 1.8f, -motorSpeed, motorSpeed);
            }
        }

        float maxDelta = Mathf.Max(1f, motorSpeed * rampMultiplier) * Time.fixedDeltaTime;
        _currentVelocity = Mathf.MoveTowards(_currentVelocity, desiredVelocity, maxDelta);

        JointMotor motor = doorHinge.motor;
        motor.force = motorForce;
        motor.freeSpin = false;
        motor.targetVelocity = _currentVelocity;

        doorHinge.motor = motor;
        doorHinge.useMotor = true;
    }

    private void StopMotor()
    {
        _grabbed = false;
        _hand = null;
        _currentVelocity = 0f;

        if (doorHinge == null) return;

        JointMotor motor = doorHinge.motor;
        motor.targetVelocity = 0f;
        doorHinge.motor = motor;

        if (disableMotorOnRelease)
            doorHinge.useMotor = false;
    }
}
