#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace ArmyClash.Editor
{
    [InitializeOnLoad]
    public static class NavMeshVisualizationWorkaround
    {
        private static readonly string[] BoolPropertyNames =
        {
            "showAgentPath",
            "showAgentPathInfo",
            "showAgentNeighbours",
            "showAgentWalls",
            "showAgentAvoidance",
            "showNavMesh",
            "showHeightMesh",
            "showProximityGrid",
            "showNavMeshPortals",
            "showNavMeshLinks",
            "showObstacleCarveHull"
        };

        static NavMeshVisualizationWorkaround()
        {
            DisableNavMeshDebugVisualization();
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredPlayMode)
            {
                DisableNavMeshDebugVisualization();
            }
        }

        private static void DisableNavMeshDebugVisualization()
        {
            try
            {
                var navMeshSettingsType = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.AI.NavMeshVisualizationSettings");
                if (navMeshSettingsType == null)
                {
                    return;
                }

                SetProperty(navMeshSettingsType, "showNavigation", 0);

                for (var i = 0; i < BoolPropertyNames.Length; i++)
                {
                    SetProperty(navMeshSettingsType, BoolPropertyNames[i], false);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"NavMesh visualization workaround failed: {exception.Message}");
            }
        }

        private static void SetProperty(Type type, string propertyName, object value)
        {
            var property = type.GetProperty(propertyName, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (property == null || !property.CanWrite)
            {
                return;
            }

            property.SetValue(null, value);
        }
    }
}
#endif