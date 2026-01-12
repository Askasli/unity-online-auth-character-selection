#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
static class SaveSystemConfigEditor
{
    const string MenuRoot = "Revearto Config/";
    const string ProductionLabel = "Force Production Mode";
    const string ClearLabel = "Clear Saved Files";
    const string PrefKey = "SaveSystem_Config_ForceProd";

    static SaveSystemConfigEditor()
    {
        Menu.SetChecked(MenuRoot + ProductionLabel, EditorPrefs.GetBool(PrefKey, false));
    }
    
    [MenuItem(MenuRoot + ProductionLabel)]
    static void ToggleProd()
    {
        bool val = !EditorPrefs.GetBool(PrefKey, false);
        EditorPrefs.SetBool(PrefKey, val);
        Menu.SetChecked(MenuRoot + ProductionLabel, val);
        Debug.Log($"[SaveSystemConfig] Production mode set to {val}");
    }
    
    [MenuItem(MenuRoot + ClearLabel)]
    static void ClearAllSaves()
    {
        string baseDir = Application.persistentDataPath;
        string[] dirs  = { Path.Combine(baseDir, "Test"),
            Path.Combine(baseDir, "Prod") };

        int deleted = 0;
        foreach (var d in dirs)
            deleted += DeleteIfExists(Path.Combine(d, "saveSlots.json"));

        AssetDatabase.Refresh();
        Debug.Log($"[SaveSystemConfig] Cleared {deleted} file(s).");
    }

    static int DeleteIfExists(string path)
    {
        if (!File.Exists(path)) return 0;
        File.Delete(path);
        Debug.Log($"[SaveSystemConfig] Deleted: {path}");
        return 1;
    }
}
#endif