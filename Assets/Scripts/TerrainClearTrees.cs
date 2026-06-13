using UnityEngine;
using UnityEditor;

public class TerrainClearTrees : MonoBehaviour
{
    public bool clearPrototypes = true;
    public bool clearInstances = true;

    public void ApplyToChildren()
    {
        int count = 0;

        foreach (Transform child in transform)
        {
            if (!child.TryGetComponent<Terrain>(out var terrain)) continue;

            TerrainData td = terrain.terrainData;

#if UNITY_EDITOR
            Undo.RecordObject(td, "Clear Terrain Trees");
#endif

            if (clearInstances)
                td.treeInstances = new TreeInstance[0];

            if (clearPrototypes)
                td.treePrototypes = new TreePrototype[0];

#if UNITY_EDITOR
            EditorUtility.SetDirty(td);
#endif

            count++;
        }

#if UNITY_EDITOR
        AssetDatabase.SaveAssets();
#endif

        Debug.Log($"Cleared trees on {count} terrain(s).");
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(TerrainClearTrees))]
public class TerrainClearTreesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        TerrainClearTrees script = (TerrainClearTrees)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Apply to Children"))
            script.ApplyToChildren();
    }
}

#endif
