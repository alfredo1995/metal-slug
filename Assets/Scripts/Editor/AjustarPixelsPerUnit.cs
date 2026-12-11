using UnityEngine;
using UnityEditor;
using System.IO;

public class AjustarPixelsPerUnit
{
    [MenuItem("Tools/NERA - Ajustar Tamanho Final")]
    public static void AjustarTamanho()
    {
        int count = 0;
        string neraPath = "Assets/Sprites/Characters/Nera/sprites";
        string[] allFiles = Directory.GetFiles(neraPath, "*.png", SearchOption.AllDirectories);
        
        foreach (string file in allFiles)
        {
            string path = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            
            if (importer != null)
            {
                importer.spritePixelsPerUnit = 50;
                importer.filterMode = FilterMode.Point;
                importer.SaveAndReimport();
                count++;
            }
        }
        
        AssetDatabase.Refresh();
        Debug.Log("Ajustados " + count + " sprites para Pixels Per Unit = 50");
        EditorUtility.DisplayDialog("Concluido", "Sprites ajustados! Entre no Play Mode para testar.", "OK");
    }
}
