using TMPro;
using UnityEngine;

public class TextWorm : MonoBehaviour
{
    [SerializeField] private float amplitude = 12f;
    [SerializeField] private float frequency = 1.5f;
    [SerializeField] private float speed = 3f;

    private TMP_Text _text;

    private void Awake() => _text = GetComponent<TMP_Text>();

    private void Update()
    {
        _text.ForceMeshUpdate();
        var info = _text.textInfo;

        for (int i = 0; i < info.characterCount; i++)
        {
            var ch = info.characterInfo[i];
            if (!ch.isVisible) continue;

            Vector3[] verts = info.meshInfo[ch.materialReferenceIndex].vertices;
            float offset = Mathf.Sin(Time.time * speed + i * frequency) * amplitude;
            for (int v = 0; v < 4; v++)
                verts[ch.vertexIndex + v] += new Vector3(0, offset, 0);
        }

        _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}
