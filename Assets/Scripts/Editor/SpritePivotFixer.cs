using UnityEngine;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using System.Collections.Generic;

public class SpritePivotFixer : EditorWindow
{
    private static Vector2 spritePivot = new Vector2(0.5f, 0f); 
    public List<DefaultAsset> targetFolders = new List<DefaultAsset>();

    [MenuItem("Tools/Fix Sprite Pivots")]
    public static void ShowWindow()
    {
        GetWindow<SpritePivotFixer>("Fix Sprite Pivots");
    }

    private void OnGUI()
    {
        GUILayout.Label("Настройка пивота для спрайтов", EditorStyles.boldLabel);
        spritePivot = EditorGUILayout.Vector2Field("Pivot (X, Y)", spritePivot);

        GUILayout.Space(10);
        GUILayout.Label("Папки для обработки:", EditorStyles.boldLabel);

        if (targetFolders == null) targetFolders = new List<DefaultAsset>();
        for (int i = 0; i < targetFolders.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            targetFolders[i] = (DefaultAsset)EditorGUILayout.ObjectField(targetFolders[i], typeof(DefaultAsset), false);
            if (GUILayout.Button("X", GUILayout.Width(20)))
            {
                targetFolders.RemoveAt(i);
                i--;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("Добавить папку"))
        {
            targetFolders.Add(null);
        }

        GUILayout.Space(20);

        if (GUILayout.Button("Применить ко всем спрайтам в выбранных папках", GUILayout.Height(30)))
        {
            ApplyPivotToFolders();
        }
    }

    private void ApplyPivotToFolders()
    {
        int processedCount = 0;
        foreach (var folderAsset in targetFolders)
        {
            if (folderAsset == null) continue;

            string folderPath = AssetDatabase.GetAssetPath(folderAsset);
            if (!AssetDatabase.IsValidFolder(folderPath)) continue;

            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folderPath });
            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer != null && importer.spriteImportMode == SpriteImportMode.Multiple)
                {
                    var factory = new SpriteDataProviderFactories();
                    factory.Init();
                    var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
                    dataProvider.InitSpriteEditorDataProvider();

                    var spriteRects = dataProvider.GetSpriteRects();
                    for (int i = 0; i < spriteRects.Length; i++)
                    {
                        spriteRects[i].pivot = spritePivot;
                    }

                    dataProvider.SetSpriteRects(spriteRects);
                    dataProvider.Apply();
                    processedCount++;
                }
            }
        }
        AssetDatabase.Refresh();
        Debug.Log($"Готово! Обработано файлов: {processedCount}");
    }
}