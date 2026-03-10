using UnityEngine;

namespace Prototype.ThirdPerson
{
    [DisallowMultipleComponent]
    public class ThirdPersonCameraRig : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform target;
        [SerializeField] private ThirdPersonInputSource inputSource;
        [SerializeField] private ThirdPersonCharacterMotor targetMotor;

        [Header("Framing")]
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
        [SerializeField] private float distance = 6.5f;
        [SerializeField] private float followSmoothTime = 0.06f;

        [Header("Orbit")]
        [SerializeField] private float yaw = 0f;
        [SerializeField] private float pitch = 20f;
        [SerializeField] private float yawSpeed = 100f;
        [SerializeField] private float pitchSpeed = 90f;
        [SerializeField] private float lookInputSmoothTime = 0.1f;
        [SerializeField, Range(0f, 1f)] private float lookInputDeadZone = 0.02f;
        [SerializeField] private float minPitch = -35f;
        [SerializeField] private float maxPitch = 75f;
        [SerializeField] private bool invertY = false;

        [Header("Cursor")]
        [SerializeField] private bool lockCursorOnPlay = false;

        private Vector3 followVelocity;
        private Vector2 smoothedLookInput;
        private Vector2 lookInputVelocity;

        private void Start()
        {
            ResolveReferences();
            CaptureAnglesFromCurrentTransform();
            SnapToConfiguredDistance();
            SyncTargetMotorCameraReference();

            if (lockCursorOnPlay)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void LateUpdate()
        {
            ResolveReferences();
            if (target == null)
            {
                return;
            }

            SyncTargetMotorCameraReference();

            Vector2 lookInput = inputSource != null ? inputSource.Look : Vector2.zero;
            if (lookInput.sqrMagnitude < lookInputDeadZone * lookInputDeadZone)
            {
                lookInput = Vector2.zero;
            }

            if (lookInputSmoothTime > 0f)
            {
                smoothedLookInput = Vector2.SmoothDamp(smoothedLookInput, lookInput, ref lookInputVelocity, lookInputSmoothTime);
            }
            else
            {
                smoothedLookInput = lookInput;
                lookInputVelocity = Vector2.zero;
            }

            if (lookInput == Vector2.zero && smoothedLookInput.sqrMagnitude < 0.0001f)
            {
                smoothedLookInput = Vector2.zero;
                lookInputVelocity = Vector2.zero;
            }

            float pitchSign = invertY ? -1f : 1f;

            yaw += smoothedLookInput.x * yawSpeed * Time.deltaTime;
            pitch += smoothedLookInput.y * pitchSpeed * pitchSign * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focusPoint = target.position + targetOffset;
            Vector3 desiredPosition = focusPoint + orbitRotation * (Vector3.back * distance);

            if (followSmoothTime > 0f)
            {
                transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, followSmoothTime);
            }
            else
            {
                transform.position = desiredPosition;
            }

            transform.rotation = orbitRotation;
        }

        private void ResolveReferences()
        {
            if (target == null)
            {
                GameObject capsule = GameObject.Find("Capsule");
                if (capsule != null)
                {
                    target = capsule.transform;
                }
            }

            if (target != null && inputSource == null)
            {
                inputSource = target.GetComponent<ThirdPersonInputSource>();
            }

            if (target != null && targetMotor == null)
            {
                targetMotor = target.GetComponent<ThirdPersonCharacterMotor>();
            }
        }

        private void SyncTargetMotorCameraReference()
        {
            if (targetMotor != null)
            {
                targetMotor.SetCameraReference(transform);
            }
        }

        private void CaptureAnglesFromCurrentTransform()
        {
            Vector3 toFocus = (target != null ? target.position + targetOffset : Vector3.zero) - transform.position;
            if (toFocus.sqrMagnitude < 0.001f)
            {
                return;
            }

            Quaternion lookRotation = Quaternion.LookRotation(toFocus.normalized, Vector3.up);
            Vector3 euler = lookRotation.eulerAngles;
            yaw = euler.y;

            float signedPitch = euler.x;
            if (signedPitch > 180f)
            {
                signedPitch -= 360f;
            }

            pitch = Mathf.Clamp(signedPitch, minPitch, maxPitch);
        }

        private void SnapToConfiguredDistance()
        {
            if (target == null)
            {
                return;
            }

            Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focusPoint = target.position + targetOffset;
            transform.position = focusPoint + orbitRotation * (Vector3.back * distance);
            transform.rotation = orbitRotation;
            followVelocity = Vector3.zero;
        }

        private void OnValidate()
        {
            distance = Mathf.Max(0.1f, distance);
            followSmoothTime = Mathf.Max(0f, followSmoothTime);
            yawSpeed = Mathf.Max(0f, yawSpeed);
            pitchSpeed = Mathf.Max(0f, pitchSpeed);
            lookInputSmoothTime = Mathf.Max(0f, lookInputSmoothTime);
            lookInputDeadZone = Mathf.Clamp01(lookInputDeadZone);

            if (maxPitch < minPitch)
            {
                maxPitch = minPitch;
            }
        }
    }
}
