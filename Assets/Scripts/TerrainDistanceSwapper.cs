using UnityEngine;

public class TerrainDistanceSwapper : MonoBehaviour
{
    private struct TerrainPair
    {
        public Terrain terrain;
        public GameObject fakeMesh;
    }

    [Header("Settings")]
    [SerializeField] private float swapDistance = 500f;
    [SerializeField] private float bufferZone = 10f;
    [SerializeField] private float updateInterval = 0.3f;

    [Header("Layers")]
    [SerializeField] private LayerMask terrainLayer = 1 << 0;
    [SerializeField] private LayerMask terrainMeshLayer = 1 << 0;

    [Header("References")]
    [SerializeField] private GameObject terrainMeshesParent;
    [SerializeField] private Transform distanceOrigin;

    private TerrainPair[] pairs;
    private bool[] currentlyFar;
    private float timer;

    private void Awake()
    {
        if (terrainMeshesParent != null)
            terrainMeshesParent.SetActive(true);

        BuildPairs();
    }

    public void RebuildPairs()
    {
        BuildPairs();
    }

    private void BuildPairs()
    {
        if (terrainLayer.value == 0 || terrainMeshLayer.value == 0)
        {
            pairs = new TerrainPair[0];
            currentlyFar = new bool[0];
            return;
        }

        Terrain[] allTerrains = FindObjectsByType<Terrain>(FindObjectsSortMode.None);
        var tempPairs = new System.Collections.Generic.List<TerrainPair>();

        foreach (Terrain terrain in allTerrains)
        {
            if ((terrainLayer.value & (1 << terrain.gameObject.layer)) == 0)
                continue;

            string meshName = terrain.name + "_Mesh";
            GameObject mesh = GameObject.Find(meshName);

            if (mesh == null || (terrainMeshLayer.value & (1 << mesh.layer)) == 0)
            {
                continue;
            }

            terrain.enabled = true;
            mesh.SetActive(false);

            tempPairs.Add(new TerrainPair { terrain = terrain, fakeMesh = mesh });
        }

        pairs = tempPairs.ToArray();
        currentlyFar = new bool[pairs.Length];

        if (pairs.Length == 0)
            Debug.LogWarning("[TerrainDistanceSwapper] Built 0 pairs — check that Terrain Layer and TerrainMesh Layer are set correctly in the inspector.");
    }

    private void Update()
    {
        if (pairs.Length == 0)
            return;

        timer -= Time.deltaTime;
        if (timer > 0f)
            return;
        timer = updateInterval;

        EvaluateAllPairs();
    }

    private void EvaluateAllPairs()
    {
        for (int i = 0; i < pairs.Length; i++)
        {
            TerrainPair pair = pairs[i];
            if (pair.terrain == null && pair.fakeMesh == null)
                continue;

            Vector3 samplePoint = GetSamplePoint(pair);
            Vector3 origin = distanceOrigin != null ? distanceOrigin.position : transform.position;
            float dist = Vector3.Distance(origin, samplePoint);

            if (i == 0 && Time.frameCount % 60 == 0)
                Debug.Log($"[TerrainDistanceSwapper] origin={origin} dist={dist:F0} threshold={swapDistance} currentlyFar={currentlyFar[i]}");

            float threshold = currentlyFar[i]
                ? swapDistance - bufferZone
                : swapDistance;

            bool shouldBeFar = dist > threshold;

            if (shouldBeFar != currentlyFar[i])
            {
                currentlyFar[i] = shouldBeFar;
                ApplyState(pair, shouldBeFar);
            }
        }
    }

    private static Vector3 GetSamplePoint(TerrainPair pair)
    {
        if (pair.terrain != null)
            return pair.terrain.transform.position + pair.terrain.terrainData.size * 0.5f;

        if (pair.fakeMesh != null)
            return pair.fakeMesh.transform.position;

        return Vector3.zero;
    }

    private static void ApplyState(TerrainPair pair, bool useFake)
    {
        if (pair.terrain != null)
            pair.terrain.enabled = !useFake;

        if (pair.fakeMesh != null)
            pair.fakeMesh.SetActive(useFake);
    }
}
