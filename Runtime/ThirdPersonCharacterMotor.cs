using UnityEngine;

namespace Prototype.ThirdPerson
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController), typeof(ThirdPersonInputSource))]
    public class ThirdPersonCharacterMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ThirdPersonInputSource inputSource;
        [SerializeField] private Transform cameraReference;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintMultiplier = 1.4f;
        [SerializeField] private float acceleration = 20f;
        [SerializeField] private float deceleration = 25f;
        [SerializeField] private float rotationSharpness = 14f;

        [Header("Vertical Motion")]
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedVerticalVelocity = -2f;
        [SerializeField] private float jumpHeight = 1.8f;
        [SerializeField] private float jumpReleaseGravityMultiplier = 3f;
        [SerializeField] private float fallGravityMultiplier = 2f;

        public Transform CameraReference => cameraReference;

        private CharacterController characterController;
        private Vector3 horizontalVelocity;
        private float verticalVelocity;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (inputSource == null)
            {
                inputSource = GetComponent<ThirdPersonInputSource>();
            }
        }

        private void Update()
        {
            if (inputSource == null)
            {
                return;
            }

            EnsureCameraReference();

            float deltaTime = Time.deltaTime;
            Vector3 desiredDirection = CalculateMoveDirection(inputSource.Move);
            float desiredSpeed = moveSpeed * (inputSource.SprintHeld ? sprintMultiplier : 1f);
            Vector3 targetHorizontalVelocity = desiredDirection * desiredSpeed;

            float accelerationRate = desiredDirection.sqrMagnitude > 0.001f ? acceleration : deceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetHorizontalVelocity, accelerationRate * deltaTime);

            if (desiredDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
                float rotationLerp = 1f - Mathf.Exp(-rotationSharpness * deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationLerp);
            }

            bool isGrounded = characterController.isGrounded;
            if (isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = groundedVerticalVelocity;
            }

            if (isGrounded && inputSource.JumpPressed)
            {
                verticalVelocity = CalculateJumpVelocity();
            }

            float gravityMultiplier = 1f;
            if (verticalVelocity > 0f && !inputSource.JumpHeld)
            {
                gravityMultiplier = jumpReleaseGravityMultiplier;
            }
            else if (verticalVelocity < 0f)
            {
                gravityMultiplier = fallGravityMultiplier;
            }

            verticalVelocity += gravity * gravityMultiplier * deltaTime;

            Vector3 frameVelocity = horizontalVelocity + Vector3.up * verticalVelocity;
            CollisionFlags collisionFlags = characterController.Move(frameVelocity * deltaTime);
            if ((collisionFlags & CollisionFlags.Below) != 0 && verticalVelocity < 0f)
            {
                verticalVelocity = groundedVerticalVelocity;
            }
        }

        public void SetCameraReference(Transform newCameraReference)
        {
            cameraReference = newCameraReference;
        }

        private Vector3 CalculateMoveDirection(Vector2 moveInput)
        {
            if (moveInput.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            Vector3 forward = Vector3.forward;
            Vector3 right = Vector3.right;

            if (cameraReference != null)
            {
                forward = cameraReference.forward;
                right = cameraReference.right;
            }

            forward.y = 0f;
            forward.Normalize();

            right.y = 0f;
            right.Normalize();

            Vector3 direction = forward * moveInput.y + right * moveInput.x;
            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            return direction;
        }

        private void OnValidate()
        {
            moveSpeed = Mathf.Max(0f, moveSpeed);
            sprintMultiplier = Mathf.Max(1f, sprintMultiplier);
            acceleration = Mathf.Max(0.01f, acceleration);
            deceleration = Mathf.Max(0.01f, deceleration);
            rotationSharpness = Mathf.Max(0.01f, rotationSharpness);
            gravity = Mathf.Min(-0.01f, gravity);
            groundedVerticalVelocity = Mathf.Min(0f, groundedVerticalVelocity);
            jumpHeight = Mathf.Max(0f, jumpHeight);
            jumpReleaseGravityMultiplier = Mathf.Max(1f, jumpReleaseGravityMultiplier);
            fallGravityMultiplier = Mathf.Max(1f, fallGravityMultiplier);
        }

        private float CalculateJumpVelocity()
        {
            float jumpVelocitySquared = jumpHeight * -2f * gravity;
            return Mathf.Sqrt(Mathf.Max(0f, jumpVelocitySquared));
        }

        private void EnsureCameraReference()
        {
            bool hasRigReference = cameraReference != null && cameraReference.GetComponent<ThirdPersonCameraRig>() != null;
            if (!hasRigReference)
            {
                ThirdPersonCameraRig rig = FindObjectOfType<ThirdPersonCameraRig>();
                if (rig != null)
                {
                    cameraReference = rig.transform;
                    return;
                }
            }

            if (cameraReference != null)
            {
                return;
            }

            if (Camera.main != null)
            {
                cameraReference = Camera.main.transform;
                return;
            }

            Camera anyCamera = FindObjectOfType<Camera>();
            if (anyCamera != null)
            {
                cameraReference = anyCamera.transform;
            }
        }
    }
}
