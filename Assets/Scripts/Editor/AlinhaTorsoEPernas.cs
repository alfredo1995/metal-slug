using UnityEngine;
using UnityEditor;
using System.IO;

public class AlinhaTorsoEPernas
{
    [MenuItem("Tools/NERA - Alinhar Torso e Pernas")]
    public static void Alinhar()
    {
        int count = 0;
        string neraPath = "Assets/Sprites/Characters/Nera/sprites";
        string[] allFiles = Directory.GetFiles(neraPath, "*.png", SearchOption.AllDirectories);
        
        foreach (string file in allFiles)
        {
            string path = file.Replace("\\", "/");
            string folder = Path.GetDirectoryName(path).ToLower();
            
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                Vector2 originalPivot = importer.spritePivot;
                Vector2 newPivot = originalPivot;
                
                if (folder.Contains("torso"))
                {
                    newPivot = new Vector2(0.5f, 0.15f);
                }
                else if (folder.Contains("legs") || folder.Contains("crouch") || folder.Contains("jump") || folder.Contains("melee"))
                {
                    newPivot = new Vector2(0.5f, 0.85f);
                }
                
                if (originalPivot != newPivot || importer.spritePixelsPerUnit != 100)
                {
                    importer.spritePivot = newPivot;
                    importer.spritePixelsPerUnit = 100;
                    importer.SaveAndReimport();
                    count++;
                }
            }
        }
        
        AssetDatabase.Refresh();
        Debug.Log("Alinhados " + count + " sprites");
        EditorUtility.DisplayDialog("Concluido", "Pivots ajustados em " + count + " sprites!\n\nTeste o jogo agora.", "OK");
    }
}
