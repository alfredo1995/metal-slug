using UnityEngine;
using UnityEditor;
using System.IO;

public class CorrigirSpritesNERA
{
    [MenuItem("Tools/NERA - Corrigir TUDO")]
    public static void CorrigirTudo()
    {
        AjustarPivots();
        AjustarPrefab();
        
        Debug.Log("Correcoes aplicadas! Teste o jogo agora.");
        EditorUtility.DisplayDialog("Concluido", "Sprites NERA corrigidos! Entre no Play Mode para testar.", "OK");
    }
    
    private static void AjustarPivots()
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
                Vector2 pivot = new Vector2(0.5f, 0.5f);
                
                if (folder.Contains("torso"))
                {
                    pivot = new Vector2(0.5f, 0.15f);
                }
                else if (folder.Contains("legs"))
                {
                    pivot = new Vector2(0.5f, 0.85f);
                }
                
                importer.spritePivot = pivot;
                importer.SaveAndReimport();
                count++;
            }
        }
        
        AssetDatabase.Refresh();
        Debug.Log("Ajustados " + count + " sprites");
    }
    
    private static void AjustarPrefab()
    {
        string prefabPath = "Assets/Prefabs/Player/Player.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        
        if (prefab != null)
        {
            Transform up = prefab.transform.Find("Up");
            Transform down = prefab.transform.Find("Down");
            
            if (up != null)
            {
                up.localPosition = new Vector3(-0.02f, 0.1f, 0f);
            }
            
            if (down != null)
            {
                down.localPosition = new Vector3(-0.02f, -0.3f, 0f);
            }
            
            EditorUtility.SetDirty(prefab);
            AssetDatabase.SaveAssets();
            Debug.Log("Prefab ajustado");
        }
    }
}
