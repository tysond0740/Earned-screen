using UnityEngine;

namespace BattleRoyale.Foundation
{
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
        [SerializeField] private float distance = 3.6f;
        [SerializeField] private float springStiffness = 140f;
        [SerializeField] private float damping = 20f;
        [SerializeField] private float collisionRadius = 0.2f;
        [SerializeField] private LayerMask occlusionMask = ~0;

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 anchor = target.position + targetOffset;
            Vector3 backward = -target.forward;
            Vector3 desiredPosition = anchor + backward * distance;
            Vector3 corrected = ResolveCollision(anchor, desiredPosition);

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 displacement = corrected - transform.position;
            Vector3 springAccel = displacement * springStiffness - velocity * damping;
            velocity += springAccel * dt;
            transform.position += velocity * dt;
            transform.LookAt(anchor);
        }

        private Vector3 ResolveCollision(Vector3 anchor, Vector3 desired)
        {
            Vector3 direction = desired - anchor;
            float castDistance = direction.magnitude;
            if (castDistance <= 0.001f) return desired;

            if (Physics.SphereCast(anchor, collisionRadius, direction.normalized, out RaycastHit hit, castDistance, occlusionMask, QueryTriggerInteraction.Ignore))
            {
                return hit.point - direction.normalized * collisionRadius;
            }

            return desired;
        }

        public void SetTarget(Transform followTarget)
        {
            target = followTarget;
        }
    }
}
