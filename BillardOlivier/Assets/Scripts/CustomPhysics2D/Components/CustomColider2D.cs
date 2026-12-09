using System;
using UnityEngine;

namespace CustomPhysics2D
{
    [DisallowMultipleComponent]
    public abstract class CustomColider2D : MonoBehaviour
    {
        [SerializeField] private bool isTrigger;

        internal int BodyIndex { get; set; } = -1;
        internal bool IsTrigger => isTrigger;
        
        internal abstract ColliderData ConvertComponentToData();
        
        protected virtual void OnEnable()
        {
            TryGetComponent(out CustomRigidbody2D rb);
            CustomPhysics2DWorld.Register(this, rb);
        }
        
        protected virtual void OnDisable()
        {
            CustomPhysics2DWorld.Unregister(this);
        }
        
        #region TriggerEvents
        
        public event Action<CustomColider2D> OnTriggerEnter;
        public event Action<CustomColider2D> OnTriggerExit;
        
        internal void NotifyTriggerEnter(CustomColider2D other) => OnTriggerEnter?.Invoke(other);
        internal void NotifyTriggerExit(CustomColider2D other) => OnTriggerExit?.Invoke(other);

        #endregion

        #region EditorOnly
        
        protected virtual void OnValidate()
        {
            if (Application.isPlaying)
                CustomPhysics2DWorld.UpdateCollider(this);
        }
        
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
        
        #endregion
        
    }
}