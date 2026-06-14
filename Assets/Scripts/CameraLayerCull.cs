using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class LayerAttribute : PropertyAttribute { }

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(LayerAttribute))]
public class LayerAttributeDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        property.intValue = EditorGUI.LayerField(position, label, property.intValue);
    }
}
#endif

[RequireComponent(typeof(Camera))]
public class CameraLayerCull : MonoBehaviour
{
    [System.Serializable]
    public struct LayerCullDistance
    {
        [Layer] public int layer;
        public float distance;
    }

    [SerializeField] private LayerCullDistance[] layerDistances;

    private void Start()
    {
        var cam = GetComponent<Camera>();
        float[] distances = new float[32];
        float maxDistance = cam.farClipPlane;

        foreach (var entry in layerDistances)
        {
            distances[entry.layer] = entry.distance;
            if (entry.distance > maxDistance)
                maxDistance = entry.distance;
        }

        cam.farClipPlane = maxDistance;
        cam.layerCullDistances = distances;
    }
}
