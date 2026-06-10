#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(SpellRegistry))]
public class SpellRegistryEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
    }
}

[CustomEditor(typeof(Spell), true)]
public class SpellEditor : Editor
{
    private static readonly Element[] ElementCycle =
    {
        Element.None, Element.Fire, Element.Water, Element.Earth, Element.Air
    };

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Recipe", EditorStyles.boldLabel);

        SerializedProperty recipeProp = serializedObject.FindProperty("_recipe");

        if (recipeProp == null || recipeProp.arraySize != SpellGrid.Size)
        {
            EditorGUILayout.HelpBox("Recipe array missing or wrong size.", MessageType.Warning);
            return;
        }

        float cellSize = 36f;
        float spacing  = 3f;

        for (int y = 0; y < SpellGrid.height; y++)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();

                for (int x = 0; x < SpellGrid.width; x++)
                {
                    int idx = y * SpellGrid.width + x;
                    SerializedProperty cell = recipeProp.GetArrayElementAtIndex(idx);
                    Element current = (Element)cell.intValue;

                    Color prev = GUI.backgroundColor;
                    GUI.backgroundColor = Tables.Colors[current];

                    GUIStyle style = new GUIStyle(GUI.skin.button)
                    {
                        fontSize    = 10,
                        fontStyle   = FontStyle.Bold,
                        fixedWidth  = cellSize,
                        fixedHeight = cellSize,
                    };

                    string label = current == Element.None ? "·" : current.ToString()[0].ToString();
                    if (GUILayout.Button(label, style))
                    {
                        int next = (System.Array.IndexOf(ElementCycle, current) + 1) % ElementCycle.Length;
                        cell.intValue = (int)ElementCycle[next];
                        serializedObject.ApplyModifiedProperties();
                    }

                    GUI.backgroundColor = prev;
                    GUILayout.Space(spacing);
                }

                GUILayout.FlexibleSpace();
            }

            GUILayout.Space(spacing);
        }
    }
}

#endif
