using UnityEngine;

namespace CustomPhysics2D
{
    public enum SimulationPlane
    {
        XY,
        XZ,
        YZ
    }
    
    public class CustomPhysics2DSettings : ScriptableObject
    {
        private static CustomPhysics2DSettings instance;
        
        private static CustomPhysics2DSettings Instance
        {
            get
            {
                if (instance == null)
                    instance = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");
                
                return instance;
            }
        }
        
        public static Vector2 CurrentSimulationSize => Instance.simulationSize;
        
        [Header("Parametres généraux")]
        public Vector2 gravity = Vector2.zero;
        [Range(1, 8)] public int iterations = 4;
        [Min(0.001f)] public float stopSpeed = 0.05f;
        
        [Header("Plan sur lequel la simulation est projeté")]
        public SimulationPlane simulationPlane = SimulationPlane.XZ;
        
        [Header("Limites de la simulation")]
        public bool useSimulationBounds = true;
        public Vector2 simulationCenter = Vector2.zero;
        public Vector2 simulationSize = new Vector2(16f, 9f);
        
        public float gizmoPlaneOffset = 0.5f;
        
        public Vector2 WorldToPlane(Vector3 worldPos) => simulationPlane switch
        {
            SimulationPlane.XY => new Vector2(worldPos.x, worldPos.y),
            SimulationPlane.XZ => new Vector2(worldPos.x, worldPos.z),
            SimulationPlane.YZ => new Vector2(worldPos.y, worldPos.z),
            _ => new Vector2(worldPos.x, worldPos.z)
        };
        
        public Vector3 PlaneToWorld(Vector2 planePos, float fixedAxisValue) => simulationPlane switch
        {
            SimulationPlane.XY => new Vector3(planePos.x, planePos.y, fixedAxisValue),
            SimulationPlane.XZ => new Vector3(planePos.x, fixedAxisValue, planePos.y),
            SimulationPlane.YZ => new Vector3(fixedAxisValue, planePos.x, planePos.y),
            _ => new Vector3(planePos.x, fixedAxisValue, planePos.y)
        };
    }
}