using UnityEngine;
using UnityEditor;

public class ResizeTerrains : MonoBehaviour
{
    public bool applyHeightmapResolution = false;
    public int heightmapResolution = 513;

    public bool applyControlTextureResolution = true;
    public int controlTextureResolution = 256;

    public bool applyDetailResolution = true;
    public int detailResolution = 128;
    public int detailResolutionPerPatch = 16;

    public bool applyBaseMapResolution = true;
    public int baseMapResolution = 128;

    public void ApplyToChildren()
    {
        int count = 0;

        foreach (Transform child in transform)
        {
            if (!child.TryGetComponent<Terrain>(out var terrain)) continue;

            TerrainData td = terrain.terrainData;

            if (applyHeightmapResolution)
                td.heightmapResolution = heightmapResolution;

            if (applyControlTextureResolution)
            {
                float[,,] alphamaps = td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight);
                td.alphamapResolution = controlTextureResolution;
                float[,,] newAlphamaps = ResampleAlphamaps(alphamaps, controlTextureResolution);
                td.SetAlphamaps(0, 0, newAlphamaps);
            }

            if (applyDetailResolution)
                td.SetDetailResolution(detailResolution, detailResolutionPerPatch);

            if (applyBaseMapResolution)
                td.baseMapResolution = baseMapResolution;

            count++;
        }

        Debug.Log($"Resized {count} terrain(s).");
    }

    float[,,] ResampleAlphamaps(float[,,] src, int newSize)
    {
        int srcSize = src.GetLength(0);
        int layers = src.GetLength(2);
        float[,,] dst = new float[newSize, newSize, layers];

        for (int y = 0; y < newSize; y++)
        for (int x = 0; x < newSize; x++)
        for (int l = 0; l < layers; l++)
        {
            float u = (float)x / (newSize - 1) * (srcSize - 1);
            float v = (float)y / (newSize - 1) * (srcSize - 1);

            int x0 = Mathf.FloorToInt(u);
            int y0 = Mathf.FloorToInt(v);
            int x1 = Mathf.Min(x0 + 1, srcSize - 1);
            int y1 = Mathf.Min(y0 + 1, srcSize - 1);

            float fx = u - x0;
            float fy = v - y0;

            dst[y, x, l] =
                src[y0, x0, l] * (1 - fx) * (1 - fy) +
                src[y0, x1, l] * fx * (1 - fy) +
                src[y1, x0, l] * (1 - fx) * fy +
                src[y1, x1, l] * fx * fy;
        }

        return dst;
    }
}

#if UNITY_EDITOR

[CustomEditor(typeof(ResizeTerrains))]
public class ResizeChildTerrainsEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        ResizeTerrains script = (ResizeTerrains)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Apply to Children"))
            script.ApplyToChildren();
    }
}
#endif