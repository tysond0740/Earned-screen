using System;
using UnityEngine;

namespace BattleRoyale.Foundation
{
    public interface IPlayerInputSource
    {
        Vector2 Move { get; }
        bool SprintHeld { get; }
        bool JumpPressedThisFrame { get; }
        bool JumpHeld { get; }
    }

    public interface ITimeSource
    {
        float DeltaTime { get; }
        float Time { get; }
    }

    public sealed class UnityTimeSource : ITimeSource
    {
        public float DeltaTime => UnityEngine.Time.deltaTime;
        public float Time => UnityEngine.Time.time;
    }


    public static class MovementMath
    {
        public static float ComputeBlendFactor(float deltaTime, float timeToTarget)
        {
            return Mathf.Clamp01(deltaTime / Mathf.Max(0.0001f, timeToTarget));
        }

        public static float ComputeJumpVelocity(float jumpHeight)
        {
            return Mathf.Sqrt(2f * Physics.gravity.magnitude * jumpHeight);
        }
    }

    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float walkSpeed = 5.5f;
        [SerializeField] private float sprintSpeed = 8.5f;
        [SerializeField] private float accelerationTime = 0.25f;
        [SerializeField] private float decelerationTime = 0.18f;
        [SerializeField] private float gravityMultiplier = 2.0f;

        [Header("Jump")]
        [SerializeField] private float jumpHeight = 1.6f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpHoldDuration = 0.18f;

        private CharacterController characterController;
        private IPlayerInputSource inputSource;
        private ITimeSource timeSource;

        private Vector3 planarVelocity;
        private float verticalVelocity;
        private float lastGroundedTime;
        private float jumpHoldTimeRemaining;

        public Vector3 Velocity => new Vector3(planarVelocity.x, verticalVelocity, planarVelocity.z);

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            characterController.stepOffset = 0.4f;
            characterController.slopeLimit = 45f;

            timeSource = new UnityTimeSource();
            inputSource = GetComponent<IPlayerInputSource>();
        }

        public void InjectDependencies(IPlayerInputSource playerInputSource, ITimeSource injectedTimeSource)
        {
            inputSource = playerInputSource;
            timeSource = injectedTimeSource;
        }

        private void Update()
        {
            TickMovement();
        }

        public void TickMovement()
        {
            if (inputSource == null || timeSource == null)
            {
                return;
            }

            float deltaTime = Mathf.Max(0.0001f, timeSource.DeltaTime);
            bool grounded = characterController.isGrounded;
            if (grounded)
            {
                lastGroundedTime = timeSource.Time;
                if (verticalVelocity < 0f)
                {
                    verticalVelocity = -2f;
                }
            }

            Vector3 moveInput = new Vector3(inputSource.Move.x, 0f, inputSource.Move.y);
            if (moveInput.sqrMagnitude > 1f)
            {
                moveInput.Normalize();
            }

            float targetSpeed = inputSource.SprintHeld ? sprintSpeed : walkSpeed;
            Vector3 targetPlanarVelocity = transform.TransformDirection(moveInput) * targetSpeed;

            float lerpFactor = MovementMath.ComputeBlendFactor(deltaTime, moveInput.sqrMagnitude > 0.0001f ? accelerationTime : decelerationTime);
            planarVelocity = Vector3.Lerp(planarVelocity, targetPlanarVelocity, lerpFactor);

            bool canUseCoyote = (timeSource.Time - lastGroundedTime) <= coyoteTime;
            if (inputSource.JumpPressedThisFrame && (grounded || canUseCoyote))
            {
                verticalVelocity = MovementMath.ComputeJumpVelocity(jumpHeight);
                jumpHoldTimeRemaining = jumpHoldDuration;
                lastGroundedTime = float.MinValue;
            }

            if (inputSource.JumpHeld && jumpHoldTimeRemaining > 0f)
            {
                verticalVelocity += Physics.gravity.magnitude * deltaTime;
                jumpHoldTimeRemaining -= deltaTime;
            }

            verticalVelocity += Physics.gravity.y * gravityMultiplier * deltaTime;

            Vector3 fullVelocity = new Vector3(planarVelocity.x, verticalVelocity, planarVelocity.z);
            characterController.Move(fullVelocity * deltaTime);
        }

        public float CurrentPlanarSpeed() => new Vector2(planarVelocity.x, planarVelocity.z).magnitude;
    }
}
