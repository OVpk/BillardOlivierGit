using System;
using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public abstract class CustomCollider2D : MonoBehaviour
    {
        [SerializeField] private bool isTrigger;

        internal int BodyIndex { get; set; } = -1;

        public event Action<CustomCollider2D> OnTriggerEnter;
        public event Action<CustomCollider2D> OnTriggerStay;
        public event Action<CustomCollider2D> OnTriggerExit;

        public bool IsTrigger
        {
            get => isTrigger;
            set
            {
                if (isTrigger == value) return;
                isTrigger = value;
                SyncColliderData();
            }
        }

        protected virtual void OnEnable()
        {
            TryGetComponent(out CustomRigidbody2D rb);
            CustomPhysics2DWorld.Register(this, rb);
        }

        protected virtual void OnDisable()
        {
            CustomPhysics2DWorld.Unregister(this);
        }

        protected virtual void OnValidate()
        {
            if (Application.isPlaying)
                SyncColliderData();
        }

        public void SyncTransformPosition()
        {
            CustomPhysics2DWorld.Teleport(BodyIndex, transform.position, resetVelocity: false);
        }

        internal void SyncColliderData()
        {
            CustomPhysics2DWorld.UpdateCollider(this);
        }

        internal void SyncRigidbodyData(CustomRigidbody2D rb)
        {
            CustomPhysics2DWorld.UpdateRigidbody(BodyIndex, rb);
        }

        internal abstract ColliderData BuildColliderData();

        internal void NotifyTriggerEnter(CustomCollider2D other) => OnTriggerEnter?.Invoke(other);
        internal void NotifyTriggerStay(CustomCollider2D other) => OnTriggerStay?.Invoke(other);
        internal void NotifyTriggerExit(CustomCollider2D other) => OnTriggerExit?.Invoke(other);

        private void OnDrawGizmos()
        {
            DrawGizmo(selected: false);
        }

        private void OnDrawGizmosSelected()
        {
            DrawGizmo(selected: true);
        }

        private void DrawGizmo(bool selected)
        {
            Color baseColor = isTrigger
                ? Color.lightSeaGreen
                : Color.green;

            baseColor.a = selected ? 1f : 0.45f;
            Gizmos.color = baseColor;

            DrawShapeGizmo(CustomPhysics2DWorld.GetSimulationPlane());
        }

        protected abstract void DrawShapeGizmo(SimulationPlane plane);
    }
}