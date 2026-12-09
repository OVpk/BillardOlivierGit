using System.Collections;
using CustomPhysics2D;
using UnityEngine;

public class PhysicsBenchmarkDemo : MonoBehaviour
{
    [SerializeField] private CustomRigidbody2D ballPrefab;
    [SerializeField, Min(2)] private int ballCount = 500;
    [SerializeField, Min(0.1f)] private float spacing = 1.2f;
    [SerializeField, Min(0f)] private float launchDelay = 2f;
    [SerializeField, Min(0.1f)] private float launchSpeed = 35f;

    private CustomPhysics2DSettings settings;
    private Vector2 initialSize;
    private bool initialUseBounds;

    private IEnumerator Start()
    {
        settings = Resources.Load<CustomPhysics2DSettings>("CustomPhysics2DSettings");
        if (settings == null || ballPrefab == null) yield break;

        initialSize = settings.simulationSize;
        initialUseBounds = settings.useSimulationBounds;

        int gridSize = Mathf.CeilToInt(Mathf.Sqrt(ballCount));
        float side = (gridSize + 1) * spacing;

        settings.useSimulationBounds = true;
        settings.simulationSize = new Vector2(side, side);

        CustomRigidbody2D centerBall = SpawnBalls(gridSize);

        yield return new WaitForSeconds(launchDelay);

        Vector2 dir = new Vector2(1f, 0.32f).normalized;
        centerBall.SetVelocity(settings.PlaneToWorld(dir * launchSpeed, 0f));
    }

    private void OnDestroy()
    {
        if (settings == null) return;
        settings.simulationSize = initialSize;
        settings.useSimulationBounds = initialUseBounds;
    }

    private CustomRigidbody2D SpawnBalls(int gridSize)
    {
        int rows = Mathf.CeilToInt((float)ballCount / gridSize);
        int centerIndex = Mathf.Min((rows / 2) * gridSize + (gridSize / 2), ballCount - 1);
        
        Vector2 origin = settings.simulationCenter - new Vector2(gridSize - 1, rows - 1) * (spacing * 0.5f);
        CustomRigidbody2D centerBall = null;
        
        for (int i = 0; i < ballCount; i++)
        {
            Vector2 planePos = origin + new Vector2(i % gridSize, i / gridSize) * spacing;
            Vector3 worldPos = settings.PlaneToWorld(planePos, 0f);

            CustomRigidbody2D ball = Instantiate(ballPrefab, worldPos, Quaternion.identity, transform);
            if (i == centerIndex) centerBall = ball;
        }
        
        return centerBall;
    }
}