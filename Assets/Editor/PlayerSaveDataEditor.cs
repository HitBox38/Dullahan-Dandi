using System.Buffers.Text;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using System.IO;

[CustomEditor(typeof(PlayerDataManager))]
public class PlayerSaveDataEditor : Editor
{
    #if UNITY_EDITOR

    private SerializedProperty folderProperty;
    private SerializedProperty fileProperty;
    
    private void OnEnable()
    {
        // Initialize the SerializedProperty
        folderProperty = serializedObject.FindProperty("saveDataFolder");
        fileProperty = serializedObject.FindProperty("saveDataFile");
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI(); // making sure we have everything [SerializeField] there
        serializedObject.Update(); // takling info from PlayerDataManager script
        EditorGUILayout.Space(); // adds a space
        // Add a button to the inspector
        if (GUILayout.Button("Clear Save"))
        {
            // Update the serialized object
            string saveDataFolder = folderProperty.stringValue;
            string saveDataFile = fileProperty.stringValue;
            string path = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;// the path to the save file
            if(File.Exists(path)) 
            {
                File.Delete(path); // delete the save file
                Debug.Log($"Deleted file in -> {path}");
            }
            else Debug.LogWarning("No save file was found!");
        }
    }

    #endif
}
