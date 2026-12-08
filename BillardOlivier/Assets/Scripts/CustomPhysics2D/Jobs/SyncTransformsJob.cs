using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace CustomPhysics2D
{
    [BurstCompile]
    internal struct SyncTransformsJob : IJobParallelForTransform
    {
        [ReadOnly] public NativeArray<PhysicsBody> Bodies;
        public SimulationPlane Plane;

        public void Execute(int index, TransformAccess transform)
        {
            PhysicsBody body = Bodies[index];
            if (body.InvMass == 0f) return; //objet statique

            Vector3 oldPos = transform.position;
            switch (Plane)
            {
                case SimulationPlane.XY:
                    transform.position = new Vector3(body.Position.x, body.Position.y, oldPos.z);
                    break;
                case SimulationPlane.XZ:
                    transform.position = new Vector3(body.Position.x, oldPos.y, body.Position.y);
                    break;
                case SimulationPlane.YZ:
                    transform.position = new Vector3(oldPos.x, body.Position.x, body.Position.y);
                    break;
            }
        }
    }
}