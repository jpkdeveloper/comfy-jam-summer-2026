using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TerrainLightmapSettings : MonoBehaviour
{
#if UNITY_EDITOR
    public float scaleInLightmap = 0f;
    public LightmapParameters lightmapParameters;

    public void ApplyToChildren()
    {
        int count = 0;

        foreach (Transform child in transform)
        {
            if (!child.TryGetComponent<Terrain>(out var terrain)) continue;

            SerializedObject so = new SerializedObject(terrain);
            so.FindProperty("m_ScaleInLightmap").floatValue = scaleInLightmap;
            so.FindProperty("m_LightmapParameters").objectReferenceValue = lightmapParameters;
            so.ApplyModifiedPropertiesWithoutUndo();

            count++;
        }

        Debug.Log($"Updated lightmap settings on {count} terrain(s).");
    }
#endif
}

#if UNITY_EDITOR

[CustomEditor(typeof(TerrainLightmapSettings))]
public class TerrainLightmapSettingsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        TerrainLightmapSettings script = (TerrainLightmapSettings)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Apply to Children"))
            script.ApplyToChildren();
    }
}

#endif
