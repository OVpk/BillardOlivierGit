using UnityEngine;

namespace CustomPhysics2D
{
    public sealed class CustomCircleCollider2D : CustomCollider2D
    {
        private const int GizmoSegments = 32;

        [SerializeField, Min(0.001f)] private float radius = 0.5f;

        public float Radius
        {
            get => radius;
            set
            {
                float clamped = Mathf.Max(0.001f, value);
                if (Mathf.Approximately(radius, clamped)) return;
                radius = clamped;
                SyncColliderData();
            }
        }

        internal override ColliderData BuildColliderData()
        {
            return ColliderData.CreateCircle(radius);
        }

        protected override void DrawShapeGizmo(SimulationPlane plane)
        {
            GetPlaneAxes(plane, out Vector3 axisA, out Vector3 axisB);

            Vector3 center = transform.position;
            float step = (Mathf.PI * 2f) / GizmoSegments;
            Vector3 prevPoint = center + axisA * radius;

            for (int i = 1; i <= GizmoSegments; i++)
            {
                float angle = i * step;
                Vector3 nextPoint = center + (axisA * Mathf.Cos(angle) + axisB * Mathf.Sin(angle)) * radius;
                Gizmos.DrawLine(prevPoint, nextPoint);
                prevPoint = nextPoint;
            }
        }

        private static void GetPlaneAxes(SimulationPlane plane, out Vector3 axisA, out Vector3 axisB)
        {
            switch (plane)
            {
                case SimulationPlane.XY:
                    axisA = Vector3.right;
                    axisB = Vector3.up;
                    break;
                case SimulationPlane.YZ:
                    axisA = Vector3.up;
                    axisB = Vector3.forward;
                    break;
                case SimulationPlane.XZ:
                default:
                    axisA = Vector3.right;
                    axisB = Vector3.forward;
                    break;
            }
        }
    }
}