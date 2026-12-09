using TMPro;
using UnityEngine;

public class FpsDisplayer : MonoBehaviour
{
    [SerializeField] private TMP_Text fpsText;
    [SerializeField] private TMP_Text frameDurationText;
    [SerializeField, Min(0.05f)] private float refreshInterval = 0.25f;

    private float timer;
    private int frameCount;

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;
        timer += dt;
        frameCount++;

        if (timer < refreshInterval) return;

        if (fpsText != null)
        {
            int fps = Mathf.RoundToInt(frameCount / timer);
            fpsText.text = $"FPS: {fps}";
        }

        if (frameDurationText != null)
        {
            float lastFrameMs = dt * 1000f;
            frameDurationText.text = $"Frame Duration: {lastFrameMs}ms";
        }

        timer = 0f;
        frameCount = 0;
    }
}