using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class SaveSystemConfig
{
    public static bool IsTestMode
    {
        get {
#if UNITY_EDITOR
       
            return !EditorPrefs.GetBool("SaveSystem_Config_ForceProd", false);
#else
            return System.Environment
                .GetCommandLineArgs()
                .Any(a => a == "-dev");
#endif
        }
    }

    public static int SlotCount => IsTestMode ? 3 : 1;

    public static string GetSaveDirectory()
    {
        string baseDir = Application.persistentDataPath;
        string sub     = IsTestMode ? "Test" : "Prod";
        string dir     = Path.Combine(baseDir, sub);
        Directory.CreateDirectory(dir);
        return dir;
    }



    public static string GetSaveFilePath(int slotIndex) =>
        Path.Combine(GetSaveDirectory(), $"slot_{slotIndex}.json");
}