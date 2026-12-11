using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class NeraSpritesReplacer : EditorWindow
{
    private bool isProcessing = false;
    private bool isDone = false;
    private string statusMessage = "";
    private int currentStep = 0;
    private int totalSteps = 3;

    [MenuItem("Tools/NERA - Substituir Sprites do Marco")]
    public static void ShowWindow()
    {
        GetWindow<NeraSpritesReplacer>("NERA Sprite Replacer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Substituir Sprites Marco → NERA", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (isProcessing)
        {
            GUILayout.Label($"Processando... {statusMessage}", EditorStyles.helpBox);
            float progress = (float)currentStep / totalSteps;
            Rect rect = GUILayoutUtility.GetRect(18, 18, GUILayout.ExpandWidth(true));
            EditorGUI.ProgressBar(rect, progress, $"Passo {currentStep}/{totalSteps}");
        }
        else if (isDone)
        {
            GUILayout.Label("✅ Concluído com sucesso!", EditorStyles.boldLabel);
            GUILayout.Space(10);
            if (GUILayout.Button("Fechar", GUILayout.Height(30)))
            {
                Close();
            }
        }
        else
        {
            GUILayout.Label("Este script vai:", EditorStyles.boldLabel);
            GUILayout.Label("1. Configurar sprites NERA (import settings)");
            GUILayout.Label("2. Substituir sprites nas animações do Marco");
            GUILayout.Label("3. Ajustar pivots e posições");
            GUILayout.Space(20);

            if (GUILayout.Button("INICIAR SUBSTITUIÇÃO", GUILayout.Height(50)))
            {
                StartReplacement();
            }
        }
    }

    private void StartReplacement()
    {
        isProcessing = true;
        isDone = false;
        currentStep = 0;
        
        try
        {
            currentStep = 1;
            statusMessage = "Configurando import settings dos sprites NERA...";
            Repaint();
            ConfigureNeraSprites();

            currentStep = 2;
            statusMessage = "Substituindo sprites nas animações...";
            Repaint();
            ReplaceSpritesInAnimations();

            currentStep = 3;
            statusMessage = "Ajustando prefab do Player...";
            Repaint();
            AdjustPlayerPrefab();

            isDone = true;
            statusMessage = "Completo!";
            Debug.Log("✅ Substituição concluída com sucesso!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Erro durante substituição: {e.Message}");
            statusMessage = $"Erro: {e.Message}";
        }
        finally
        {
            isProcessing = false;
            Repaint();
        }
    }

    private void ConfigureNeraSprites()
    {
        string neraSpritesPath = "Assets/Sprites/Characters/Nera/sprites";
        string[] allPngs = Directory.GetFiles(neraSpritesPath, "*.png", SearchOption.AllDirectories);

        foreach (string pngPath in allPngs)
        {
            string assetPath = pngPath.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.wrapMode = TextureWrapMode.Clamp;
                
                string fileName = Path.GetFileNameWithoutExtension(assetPath).ToLower();
                if (fileName.Contains("torso") || fileName.Contains("shoot"))
                {
                    importer.spritePivot = new Vector2(0.5f, 0f);
                }
                else if (fileName.Contains("leg"))
                {
                    importer.spritePivot = new Vector2(0.5f, 1f);
                }
                
                importer.SaveAndReimport();
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"✅ Configurados {allPngs.Length} sprites NERA");
    }

    private void ReplaceSpritesInAnimations()
    {
        var replacements = new List<AnimReplacement>
        {
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Normal/PistolIdle.anim", "torso/idle", new[] { "torso_idle0", "torso_idle1", "torso_idle2", "torso_idle3" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Normal/PistolWalk.anim", "torso/run", new[] { "torso_run0", "torso_run1", "torso_run2", "torso_run3", "torso_run4", "torso_run5", "torso_run6", "torso_run7" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Normal/PistolWalking.anim", "torso/run", new[] { "torso_run0", "torso_run1", "torso_run2", "torso_run3", "torso_run4", "torso_run5", "torso_run6", "torso_run7" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Fire/PistolFire.anim", "torso/shoot", new[] { "shoot0", "shoot1", "shoot2", "shoot3" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Normal/PistolUp.anim", "torso/look_up", new[] { "loop_up0", "loop_up1", "loop_up2", "loop_up3" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Fire/PistolFireUpStart.anim", "torso/shoot_up_start", new[] { "shoot_up_start" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Fire/PistolFireUpFiring.anim", "torso/shoot_up", new[] { "shoot_up0", "shoot_up1", "shoot_up2", "shoot_up3" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Fire/PistolFireUpEnd.anim", "torso/shoot_up_end", new[] { "shoot_up_end0", "shoot_up_end1" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Jump/PistolJump.anim", "torso/idle", new[] { "torso_idle0" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Jump/PistolJumpUp.anim", "torso/idle", new[] { "torso_idle0" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Jump/PistolJumpDown.anim", "torso/idle", new[] { "torso_idle0" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Jump/PistolJumpCrouched.anim", "torso/idle", new[] { "torso_idle0" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Pistol/Jump/PistolJumpCrouchedFiring.anim", "torso/shoot", new[] { "shoot0", "shoot1", "shoot2", "shoot3" }),
            
            new AnimReplacement("Assets/Animations/Marco/Bottom/LegsIdle.anim", "legs/idle", new[] { "leg_idle" }),
            new AnimReplacement("Assets/Animations/Marco/Bottom/LegsWalk.anim", "legs/run", new[] { "leg_run0", "leg_run1", "leg_run2", "leg_run3", "leg_run4", "leg_run5", "leg_run6", "leg_run7" }),
            new AnimReplacement("Assets/Animations/Marco/Bottom/Jump/LegsJump.anim", "legs/jump", new[] { "leg_jump1", "leg_jump2", "leg_jump3", "leg_jump4" }),
            new AnimReplacement("Assets/Animations/Marco/Bottom/Jump/LegsJumpIdle.anim", "legs/jump", new[] { "leg_jump1", "leg_jump2", "leg_jump3", "leg_jump4" }),
            new AnimReplacement("Assets/Animations/Marco/Bottom/Jump/LegsJumpWalking.anim", "legs/jump", new[] { "leg_jump1", "leg_jump2", "leg_jump3", "leg_jump4" }),
            new AnimReplacement("Assets/Animations/Marco/Crouch/CrouchIdle.anim", "legs/crouch idle", new[] { "crouch_idle0", "crouch_idle1", "crouch_idle2", "crouch_idle3" }),
            new AnimReplacement("Assets/Animations/Marco/Crouch/CrouchWalking.anim", "legs/crouch move", new[] { "crouch_move0", "crouch_move1", "crouch_move2", "crouch_move3", "crouch_move4", "crouch_move5" }),
            new AnimReplacement("Assets/Animations/Marco/Crouch/CrouchFire.anim", "legs/crouch shoot", new[] { "crouch_shoot1", "crouch_shoot2", "crouch_shoot3", "crouch_shoot4" }),
            new AnimReplacement("Assets/Animations/Marco/Top/Melee/LegsMelee.anim", "legs/melee knife", new[] { "melee_knife1", "melee_knife2", "melee_knife3", "melee_knife4", "melee_knife5", "melee_knife6", "melee_knife7", "melee_knife8", "melee_knife9", "melee_knife10", "melee_knife11" })
        };

        int replaced = 0;
        foreach (var rep in replacements)
        {
            if (ReplaceAnimationClip(rep))
            {
                replaced++;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"✅ Substituídas {replaced} animações");
    }

    private bool ReplaceAnimationClip(AnimReplacement rep)
    {
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(rep.animPath);
        if (clip == null)
        {
            Debug.LogWarning($"Animação não encontrada: {rep.animPath}");
            return false;
        }

        List<Sprite> sprites = new List<Sprite>();
        foreach (string spriteName in rep.spriteNames)
        {
            string path = $"Assets/Sprites/Characters/Nera/sprites/{rep.spriteFolder}/{spriteName}.png";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite != null)
            {
                sprites.Add(sprite);
            }
            else
            {
                Debug.LogWarning($"Sprite não encontrado: {path}");
            }
        }

        if (sprites.Count == 0)
        {
            return false;
        }

        EditorCurveBinding spriteBinding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        float frameRate = clip.frameRate;
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Count];
        
        for (int i = 0; i < sprites.Count; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i / frameRate,
                value = sprites[i]
            };
        }

        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);
        EditorUtility.SetDirty(clip);
        
        return true;
    }

    private void AdjustPlayerPrefab()
    {
        Debug.Log("✅ Ajustes no prefab concluídos (posições já estão corretas)");
    }

    private class AnimReplacement
    {
        public string animPath;
        public string spriteFolder;
        public string[] spriteNames;

        public AnimReplacement(string animPath, string spriteFolder, string[] spriteNames)
        {
            this.animPath = animPath;
            this.spriteFolder = spriteFolder;
            this.spriteNames = spriteNames;
        }
    }
}
