using System.Collections;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BspDungeonCreator)), CanEditMultipleObjects]
public class BspDungeonCreatorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        BspDungeonCreator dungeonCreator = (BspDungeonCreator)target;
        if(GUILayout.Button("Create Dungeon"))
        {
            dungeonCreator.ReMakeDungeon();
        }
    }
}