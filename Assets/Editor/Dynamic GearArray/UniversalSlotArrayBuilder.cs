using UnityEngine;
using UnityEditor;
using System.IO;

public static class UniversalSlotArrayBuilder
{
    const string Root = "Assets/Shadow Of The Rift/3D Models/Characters";
    const int ReservePercent = 20;
    const TextureFormat ArrayFormat = TextureFormat.BC7;

    [MenuItem("Tools/Build All Character Slot Arrays")]
    public static void BuildAll()
    {
        try
        {
            int totalProcessed = 0;
            int totalSlots = 0;

            // Подсчёт общего числа слотов для прогресс-бара
            foreach (var classDir in Directory.GetDirectories(Root))
            {
                totalSlots += Directory.GetDirectories(classDir).Length;
            }

            foreach (var classDir in Directory.GetDirectories(Root))
            {
                string className = Path.GetFileName(classDir); // Warrior, Mage …
                foreach (var slotDir in Directory.GetDirectories(classDir))
                {
                    string slotName = Path.GetFileName(slotDir); // Head, Body …
                    BuildArrayForSlot(className, slotName, slotDir);

                    totalProcessed++;
                    EditorUtility.DisplayProgressBar("Building Slot Arrays", $"Processing {className}/{slotName}", (float)totalProcessed / totalSlots);
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[SlotArrayBuilder] COMPLETE");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SlotArrayBuilder] Error: {e.Message}\n{e.StackTrace}");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    static void BuildArrayForSlot(string charClass, string slot, string folder)
    {
        var guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        if (guids.Length == 0)
        {
            Debug.LogWarning($"[{charClass}-{slot}] No textures found in {folder}");
            return;
        }

        int depth = Mathf.CeilToInt(guids.Length * (1 + ReservePercent / 100f));
        Debug.Log($"[{charClass}-{slot}] Found {guids.Length} textures, reserving depth: {depth}");

        // Создаём массивы текстур
        var arr4K = new Texture2DArray(4096, 4096, depth, ArrayFormat, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Repeat };
        var arr2K = new Texture2DArray(2048, 2048, depth, ArrayFormat, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Repeat };

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            var src = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (src == null)
            {
                Debug.LogWarning($"[{charClass}-{slot}] Failed to load texture at {path}");
                continue;
            }

            // Проверка формата исходной текстуры
            if (!src.isReadable)
            {
                Debug.LogWarning($"[{charClass}-{slot}] Texture at {path} is not readable. Enable 'Read/Write' in import settings.");
                continue;
            }

            try
            {
                // 4K slice
                if (src.width >= 4096 && src.height >= 4096)
                {
                    Graphics.CopyTexture(src, 0, arr4K, i);
                }
                else
                {
                    Debug.LogWarning($"[{charClass}-{slot}] Texture at {path} is smaller than 4096x4096 ({src.width}x{src.height}), skipping 4K slice.");
                }

                // 2K slice via Blit
                RenderTexture rt = RenderTexture.GetTemporary(2048, 2048, 0, RenderTextureFormat.ARGB32);
                rt.filterMode = FilterMode.Bilinear;
                Graphics.Blit(src, rt);

                Texture2D tex2 = new Texture2D(2048, 2048, TextureFormat.RGBA32, false);
                RenderTexture.active = rt;
                tex2.ReadPixels(new Rect(0, 0, 2048, 2048), 0, 0);
                tex2.Apply();

                Graphics.CopyTexture(tex2, 0, arr2K, i);

                // Очистка ресурсов
                RenderTexture.active = null;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(tex2);

                // Принудительный сбор мусора для освобождения памяти
                System.GC.Collect();
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[{charClass}-{slot}] Error processing texture {path}: {e.Message}\n{e.StackTrace}");
            }

            // Даём Editor'у время на обработку
            EditorApplication.Step();
        }

        // Сохранение массивов
        string arrayDir = $"{Root}/{charClass}/Arrays";
        Directory.CreateDirectory(arrayDir);
        string basePath = $"{arrayDir}/{charClass}_{slot}Array";

        try
        {
            AssetDatabase.CreateAsset(arr4K, $"{basePath}_4K.asset");
            AssetDatabase.CreateAsset(arr2K, $"{basePath}_2K.asset");
            Debug.Log($"[{charClass}-{slot}] Slices: {guids.Length}/{depth}, saved to {basePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[{charClass}-{slot}] Error saving arrays: {e.Message}\n{e.StackTrace}");
        }
    }
}