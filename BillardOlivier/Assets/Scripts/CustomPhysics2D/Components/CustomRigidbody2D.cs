using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public sealed class CustomRigidbody2D : MonoBehaviour
    {
        [SerializeField, Min(0.001f)] private float mass = 1f;
        [SerializeField, Range(0f, 1f)] private float restitution = 0.9f;

        private CustomColider2D _collider;
        
        internal float Mass => mass;
        internal float Restitution => restitution;
        
        public bool IsMoving => HasRegisteredCollider && CustomPhysics2DWorld.IsMoving(_collider.BodyIndex);

        private bool HasRegisteredCollider => _collider != null && _collider.BodyIndex != -1;

        private void Awake()
        {
            TryGetComponent(out _collider);
        }

        private void OnEnable()
        {
            if (_collider == null)
                TryGetComponent(out _collider);
            
            SyncToWorld();
        }

        private void OnDisable()
        {
            if (_collider != null)
                CustomPhysics2DWorld.UpdateRigidbody(_collider.BodyIndex, null);
        }

        #region PublicAPI

        /// <summary>Applique la vitesse donnée en la projettant sur le plan de la simulation</summary>
        public void SetVelocity(Vector3 worldVelocity)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.SetVelocityWorld(_collider.BodyIndex, worldVelocity);
        }

        /// <summary>Déplace instantanément l'objet à la position donnée</summary>
        public void Teleport(Vector3 worldPosition, bool resetVelocity = true)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.Teleport(_collider.BodyIndex, worldPosition, resetVelocity);
            else
                transform.position = worldPosition;
        }

        #endregion

        private void SyncToWorld()
        {
            if (_collider != null)
                CustomPhysics2DWorld.UpdateRigidbody(_collider.BodyIndex, this);
        }
        
        private void OnValidate()
        {
            if (Application.isPlaying)
                SyncToWorld();
        }
    }
}