using System.IO;
using UnityEditor;
using UnityEngine;

namespace CustomPhysics2D.Editor
{
    [InitializeOnLoad]
    public static class CustomPhysics2DSettingsProvider
    {
        private const string AssetPath = "Assets/Resources/CustomPhysics2DSettings.asset";
        private static UnityEditor.Editor cachedEditor;
        private static CustomPhysics2DSettings cachedSettings;

        static CustomPhysics2DSettingsProvider()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            SceneView.duringSceneGui += OnSceneGUI;
        }

        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/Custom Physics 2D", SettingsScope.Project)
            {
                label = "Custom Physics 2D",
                guiHandler = _ =>
                {
                    CustomPhysics2DSettings settings = GetOrCreateSettings();
                    UnityEditor.Editor.CreateCachedEditor(settings, null, ref cachedEditor);
                    cachedEditor.OnInspectorGUI();
                }
            };
        }

        private static CustomPhysics2DSettings GetOrCreateSettings()
        {
            if (cachedSettings != null) return cachedSettings;

            cachedSettings = AssetDatabase.LoadAssetAtPath<CustomPhysics2DSettings>(AssetPath);
            if (cachedSettings != null) return cachedSettings;

            Directory.CreateDirectory("Assets/Resources");
            cachedSettings = ScriptableObject.CreateInstance<CustomPhysics2DSettings>();
            AssetDatabase.CreateAsset(cachedSettings, AssetPath);
            AssetDatabase.SaveAssets();
            return cachedSettings;
        }

        private static void OnSceneGUI(SceneView sceneView)
        {
            var settings = cachedSettings != null
                ? cachedSettings
                : AssetDatabase.LoadAssetAtPath<CustomPhysics2DSettings>(AssetPath);

            if (settings == null || !settings.useSimulationBounds) return;

            Vector3 center = settings.PlaneToWorld(settings.simulationCenter, settings.gizmoPlaneOffset);
            Vector3 size = settings.simulationPlane switch
            {
                SimulationPlane.XY => new Vector3(settings.simulationSize.x, settings.simulationSize.y, 0.01f),
                SimulationPlane.XZ => new Vector3(settings.simulationSize.x, 0.01f, settings.simulationSize.y),
                SimulationPlane.YZ => new Vector3(0.01f, settings.simulationSize.x, settings.simulationSize.y),
                _ => new Vector3(settings.simulationSize.x, 0.01f, settings.simulationSize.y)
            };

            Handles.color = Color.yellow;
            Handles.DrawWireCube(center, size);
        }
    }
}