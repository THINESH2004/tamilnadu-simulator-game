using UnityEngine;
using UnityEditor;
using System.IO;

public class TamilNaduProjectSetup : EditorWindow
{
    [MenuItem("Tamil Nadu Simulator/1. Auto-Setup Project Folders")]
    public static void SetupFolders()
    {
        string[] folders = new string[]
        {
            "Assets/Models/Vehicles",
            "Assets/Models/Environment",
            "Assets/Models/Characters",
            "Assets/Materials/Vehicles",
            "Assets/Materials/Environment",
            "Assets/Prefabs/Vehicles",
            "Assets/Prefabs/Traffic",
            "Assets/Prefabs/Props",
            "Assets/Scenes/Cities/Chennai",
            "Assets/Scenes/Cities/Madurai",
            "Assets/Scenes/Highways/ECR",
            "Assets/Scenes/HillStations/Ooty",
            "Assets/Audio/SFX",
            "Assets/Audio/Music",
            "Assets/Plugins/OSM"
        };

        foreach (string folder in folders)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                Debug.Log("Created Folder: " + folder);
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("<color=green>Project Folder Structure successfully created!</color>");
    }

    [MenuItem("Tamil Nadu Simulator/2. Apply HDRP Settings Guide")]
    public static void ShowHDRPGuide()
    {
        EditorUtility.DisplayDialog("HDRP Setup Requirement", 
            "To achieve Euro Truck Simulator level graphics:\n\n" +
            "1. Go to Window > Package Manager.\n" +
            "2. Install 'High Definition RP'.\n" +
            "3. Go to Edit > Project Settings > Graphics.\n" +
            "4. Assign the HDRP Asset.\n" +
            "5. Use Volumetric Fog and Raytraced Reflections for optimal realism.", "Understood");
    }
}
