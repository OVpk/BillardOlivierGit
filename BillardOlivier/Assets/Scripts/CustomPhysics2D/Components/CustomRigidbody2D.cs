using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public sealed class CustomRigidbody2D : MonoBehaviour
    {
        [SerializeField, Min(0.001f)] private float mass = 1f;
        [SerializeField, Range(0f, 1f)] private float restitution = 0.8f;

        private CustomCollider2D _collider;

        public float Mass
        {
            get => mass;
            set
            {
                float clamped = Mathf.Max(0.001f, value);
                if (Mathf.Approximately(mass, clamped)) return;
                mass = clamped;
                SyncToWorld();
            }
        }

        public float Restitution
        {
            get => restitution;
            set
            {
                float clamped = Mathf.Clamp01(value);
                if (Mathf.Approximately(restitution, clamped)) return;
                restitution = clamped;
                SyncToWorld();
            }
        }

        public Vector2 Velocity
        {
            get => HasRegisteredCollider ? CustomPhysics2DWorld.GetVelocity(_collider.BodyIndex) : Vector2.zero;
            set
            {
                if (HasRegisteredCollider)
                    CustomPhysics2DWorld.SetVelocity(_collider.BodyIndex, value);
            }
        }

        public Vector3 WorldVelocity
        {
            get => HasRegisteredCollider ? CustomPhysics2DWorld.GetWorldVelocity(_collider.BodyIndex) : Vector3.zero;
            set
            {
                if (HasRegisteredCollider)
                    CustomPhysics2DWorld.SetVelocityWorld(_collider.BodyIndex, value);
            }
        }

        public bool IsMoving => Velocity.sqrMagnitude > 0f;

        private bool HasRegisteredCollider => _collider != null && _collider.BodyIndex != -1;

        private void Awake()
        {
            TryGetComponent(out _collider);
        }

        private void OnEnable()
        {
            if (_collider == null) TryGetComponent(out _collider);
            SyncToWorld();
        }

        private void OnDisable()
        {
            if (_collider != null)
                _collider.SyncRigidbodyData(null);
        }

        private void OnValidate()
        {
            if (Application.isPlaying)
                SyncToWorld();
        }

        public void AddImpulse(Vector2 planeImpulse)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.AddImpulse(_collider.BodyIndex, planeImpulse);
        }

        public void Stop()
        {
            Velocity = Vector2.zero;
        }

        public void Teleport(Vector3 worldPosition, bool resetVelocity = true)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.Teleport(_collider.BodyIndex, worldPosition, resetVelocity);
            else
                transform.position = worldPosition;
        }

        private void SyncToWorld()
        {
            if (_collider != null)
                _collider.SyncRigidbodyData(this);
        }
    }
}