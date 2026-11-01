
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(RoomGenerator))]
public class RoomGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        RoomGenerator generator = (RoomGenerator)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Generate Layout", GUILayout.Height(35)))
        {
            generator.GenerateLayout();
        }

        if (GUILayout.Button("Clear Generation", GUILayout.Height(35)))
        {

            generator.ClearGeneration();
        }
    }
}
