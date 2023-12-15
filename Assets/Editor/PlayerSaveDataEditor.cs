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
    private SerializedProperty dataFileProperty;
    private SerializedProperty dialogsFileProperty;
    
    private void OnEnable()
    {
        // Initialize the SerializedProperty
        folderProperty = serializedObject.FindProperty("saveDataFolder");
        dataFileProperty = serializedObject.FindProperty("saveDataFile");
        dialogsFileProperty = serializedObject.FindProperty("saveDialogsFile");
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
            string saveDataFile = dataFileProperty.stringValue;
            string saveDialogsFile = dialogsFileProperty.stringValue;
            string pathToData = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDataFile;// the path to the save file
            string pathToDialogs = Application.persistentDataPath + "/" + saveDataFolder + "/" + saveDialogsFile;// the path to the save file
            if(File.Exists(pathToData)) 
            {
                File.Delete(pathToData); // delete the save file
                Debug.Log($"Deleted file in -> {pathToData}");
            }
            else Debug.LogWarning("No saved Data file was found!");
            if(File.Exists(pathToDialogs)) 
            {
                File.Delete(pathToDialogs); // delete the save file
                Debug.Log($"Deleted file in -> {pathToDialogs}");
            }
            else Debug.LogWarning("No saved Dialogs file was found!");
        }
    }

    #endif
}
