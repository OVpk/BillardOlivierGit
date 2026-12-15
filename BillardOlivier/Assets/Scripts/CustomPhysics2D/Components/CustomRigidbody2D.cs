using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public sealed class CustomRigidbody2D : MonoBehaviour
    {
        [SerializeField, Min(0.001f)] private float mass = 1f;
        [SerializeField, Range(0f, 1f)] private float restitution = 0.9f;
        [SerializeField, Min(0f)] private float linearDamping = 0f;

        private CustomColider2D selfCollider;
        
        internal float Mass => mass;
        internal float Restitution => restitution;
        internal float LinearDamping => linearDamping;
        
        public bool IsMoving => HasRegisteredCollider && CustomPhysics2DWorld.IsMoving(selfCollider.BodyIndex);

        private bool HasRegisteredCollider => selfCollider != null && selfCollider.BodyIndex != -1;

        private void Awake()
        {
            TryGetComponent(out selfCollider);
        }

        private void OnEnable()
        {
            if (selfCollider == null)
                TryGetComponent(out selfCollider);
            
            SyncToWorld();
        }

        private void OnDisable()
        {
            if (selfCollider != null)
                CustomPhysics2DWorld.UpdateRigidbody(selfCollider.BodyIndex, null);
        }

        #region PublicAPI

        /// <summary>Applique la vitesse donnée en la projettant sur le plan de la simulation</summary>
        public void SetVelocity(Vector3 worldVelocity)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.SetVelocityWorld(selfCollider.BodyIndex, worldVelocity);
        }

        /// <summary>Déplace instantanément l'objet à la position donnée</summary>
        public void Teleport(Vector3 worldPosition, bool resetVelocity = true)
        {
            if (HasRegisteredCollider)
                CustomPhysics2DWorld.Teleport(selfCollider.BodyIndex, worldPosition, resetVelocity);
            else
                transform.position = worldPosition;
        }

        #endregion

        private void SyncToWorld()
        {
            if (selfCollider != null)
                CustomPhysics2DWorld.UpdateRigidbody(selfCollider.BodyIndex, this);
        }
        
        private void OnValidate()
        {
            if (Application.isPlaying)
                SyncToWorld();
        }
    }
}