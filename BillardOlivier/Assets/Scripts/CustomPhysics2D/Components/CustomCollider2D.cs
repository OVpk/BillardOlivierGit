using System;
using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public abstract class CustomCollider2D : MonoBehaviour
    {
        [SerializeField] private bool isTrigger;

        internal int BodyIndex { get; set; } = -1;
        internal bool IsTrigger => isTrigger;

        public event Action<CustomCollider2D> OnTriggerEnter;
        public event Action<CustomCollider2D> OnTriggerExit;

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
                CustomPhysics2DWorld.UpdateCollider(this);
        }

        internal abstract ColliderData BuildColliderData();

        internal void NotifyTriggerEnter(CustomCollider2D other) => OnTriggerEnter?.Invoke(other);
        internal void NotifyTriggerExit(CustomCollider2D other) => OnTriggerExit?.Invoke(other);

        private void OnDrawGizmos() => DrawGizmo(selected: false);
        private void OnDrawGizmosSelected() => DrawGizmo(selected: true);

        private void DrawGizmo(bool selected)
        {
            Color color = isTrigger
                ? new Color(0.2f, 0.85f, 1f)
                : new Color(0.35f, 0.95f, 0.35f);

            color.a = selected ? 1f : 0.45f;
            Gizmos.color = color;

            DrawShapeGizmo(CustomPhysics2DWorld.GetSimulationPlane());
        }

        protected abstract void DrawShapeGizmo(SimulationPlane plane);
    }
}