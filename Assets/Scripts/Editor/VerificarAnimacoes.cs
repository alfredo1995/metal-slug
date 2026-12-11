using UnityEngine;
using UnityEditor;
using System.Linq;

public class VerificarAnimacoes
{
    [MenuItem("Tools/NERA - Verificar Animacoes")]
    public static void Verificar()
    {
        string[] clips = new string[]
        {
            "Assets/Animations/Marco/Top/Pistol/Normal/PistolWalking.anim",
            "Assets/Animations/Marco/Bottom/Legs/LegsWalking.anim",
            "Assets/Animations/Marco/Bottom/Jump/LegsJumpIdle.anim",
        };
        
        foreach (string clipPath in clips)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip != null)
            {
                EditorCurveBinding[] bindings = AnimationUtility.GetObjectReferenceCurveBindings(clip);
                var spriteBinding = bindings.FirstOrDefault(b => b.propertyName == "m_Sprite");
                
                if (spriteBinding.propertyName != null)
                {
                    ObjectReferenceKeyframe[] keyframes = AnimationUtility.GetObjectReferenceCurve(clip, spriteBinding);
                    Debug.Log(clip.name + " tem " + keyframes.Length + " frames");
                    
                    for (int i = 0; i < Mathf.Min(keyframes.Length, 3); i++)
                    {
                        if (keyframes[i].value != null)
                        {
                            Debug.Log("  Frame " + i + ": " + keyframes[i].value.name);
                        }
                        else
                        {
                            Debug.LogWarning("  Frame " + i + ": NULL!");
                        }
                    }
                }
                else
                {
                    Debug.LogError(clip.name + " nao tem sprite binding!");
                }
            }
        }
    }
}
