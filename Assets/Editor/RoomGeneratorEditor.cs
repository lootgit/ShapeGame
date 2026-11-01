
using UnityEngine;
using UnityEditor;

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
    }
}
