using UnityEngine;
using UnityEditor;

public class ResizeTerrains : MonoBehaviour
{
    public enum HeightmapRes { _33 = 33, _65 = 65, _129 = 129, _257 = 257, _513 = 513, _1025 = 1025, _2049 = 2049 }
    public enum Pow2Res { _16 = 16, _32 = 32, _64 = 64, _128 = 128, _256 = 256, _512 = 512, _1024 = 1024 }
    public enum PatchRes { _8 = 8, _16 = 16, _32 = 32 }

    public bool applyHeightmapResolution = true;
    public HeightmapRes heightmapResolution = HeightmapRes._513;

    public bool applyControlTextureResolution = true;
    public Pow2Res controlTextureResolution = Pow2Res._256;

    public bool applyDetailResolution = true;
    public Pow2Res detailResolution = Pow2Res._128;
    public PatchRes detailResolutionPerPatch = PatchRes._16;

    public bool applyBaseMapResolution = true;
    public Pow2Res baseMapResolution = Pow2Res._128;

    public void ApplyToChildren()
    {
        int count = 0;

        foreach (Transform child in transform)
        {
            if (!child.TryGetComponent<Terrain>(out var terrain)) continue;

            TerrainData td = terrain.terrainData;

            if (applyHeightmapResolution)
            {
                int srcRes = td.heightmapResolution;
                Vector3 size = td.size;
                float[,] heights = td.GetHeights(0, 0, srcRes, srcRes);
                td.heightmapResolution = (int)heightmapResolution;
                td.size = size;
                float[,] newHeights = ResampleHeights(heights, (int)heightmapResolution);
                td.SetHeights(0, 0, newHeights);
            }

            if (applyControlTextureResolution)
            {
                float[,,] alphamaps = td.GetAlphamaps(0, 0, td.alphamapWidth, td.alphamapHeight);
                td.alphamapResolution = (int)controlTextureResolution;
#if UNITY_EDITOR
                EditorUtility.SetDirty(td);
                AssetDatabase.SaveAssets();
#endif
                float[,,] newAlphamaps = ResampleAlphamaps(alphamaps, (int)controlTextureResolution);
                td.SetAlphamaps(0, 0, newAlphamaps);
            }

            if (applyDetailResolution)
                td.SetDetailResolution((int)detailResolution, (int)detailResolutionPerPatch);

            if (applyBaseMapResolution)
                td.baseMapResolution = (int)baseMapResolution;

            count++;
        }

        Debug.Log($"Resized {count} terrain(s).");
    }

    float[,] ResampleHeights(float[,] src, int newSize)
    {
        int srcSize = src.GetLength(0);
        float[,] dst = new float[newSize, newSize];

        for (int y = 0; y < newSize; y++)
        for (int x = 0; x < newSize; x++)
        {
            float u = (float)x / (newSize - 1) * (srcSize - 1);
            float v = (float)y / (newSize - 1) * (srcSize - 1);

            int x0 = Mathf.FloorToInt(u);
            int y0 = Mathf.FloorToInt(v);
            int x1 = Mathf.Min(x0 + 1, srcSize - 1);
            int y1 = Mathf.Min(y0 + 1, srcSize - 1);

            float fx = u - x0;
            float fy = v - y0;

            dst[y, x] =
                src[y0, x0] * (1 - fx) * (1 - fy) +
                src[y0, x1] * fx * (1 - fy) +
                src[y1, x0] * (1 - fx) * fy +
                src[y1, x1] * fx * fy;
        }

        return dst;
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
