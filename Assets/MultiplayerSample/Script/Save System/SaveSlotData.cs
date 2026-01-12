using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace MultiplayerSample.Persistence
{
    [Serializable]
    public class SaveSlotData
    {
        public bool IsOccupied;
        public int CharacterId;
        public int Level;
    }

    [Serializable]
    class SaveSlotWrapper
    {
        public SaveSlotData[] Slots;
    }

    public static class SaveSlotManager
    {
        const string FileName = "saveSlots.json";

        static int SlotCount => SaveSystemConfig.SlotCount;

        static string CurrDir => SaveSystemConfig.GetSaveDirectory(); 

        static string AltDir => Path.Combine( // «соседняя» папка
            Application.persistentDataPath,
            SaveSystemConfig.IsTestMode ? "Prod" : "Test");

        static string CurrPath => Path.Combine(CurrDir, FileName);
        static string AltPath => Path.Combine(AltDir, FileName);
        
        public static SaveSlotData[] LoadSlots()
        {
            var slots = ReadOrEmpty(CurrPath);

            // If slot-0 is empty in the current directory, but exists in the adjacent directory — copy it as a fallback
            if (!slots[0].IsOccupied && File.Exists(AltPath))
            {
                var alt = ReadOrEmpty(AltPath);
                if (alt[0].IsOccupied)
                {
                    slots[0] = alt[0];
                    Debug.Log(
                        $"[SaveSlotManager] Fallback applied: slot-0 loaded from " +
                        $"{(SaveSystemConfig.IsTestMode ? "Prod" : "Test")} directory"
                    );
                }
            }

            return slots;
        }

        public static void SaveSlot(int idx, SaveSlotData data)
        {
            var slots = LoadSlots();
            slots[idx] = data;
            WriteFile(CurrPath, slots);

            if (idx == 0)
            {
                // Sync slot-0 to the adjacent directory to avoid overwriting other slots there
                var altSlots = ReadOrEmpty(AltPath);
                altSlots[0] = data;
                WriteFile(AltPath, altSlots);
            }
        }

        public static void DeleteSlot(int idx)
        {
            SaveSlot(idx, new SaveSlotData());
        }
        
        static SaveSlotData[] ReadOrEmpty(string path)
        {
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var w = JsonUtility.FromJson<SaveSlotWrapper>(json);
                    if (w?.Slots != null)
                    {
                        // Ensure slot array size matches SlotCount
                        var result = new SaveSlotData[SlotCount];
                        for (int i = 0; i < SlotCount; i++)
                            result[i] = i < w.Slots.Length
                                ? w.Slots[i]
                                : new SaveSlotData();
                        return result;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SaveSlotManager] Parse fail {path}: {e.Message}");
                }
            }

            // File missing or parsing failed — return empty slots
            var arr = new SaveSlotData[SlotCount];
            for (int i = 0; i < SlotCount; i++)
                arr[i] = new SaveSlotData();
            return arr;
        }
        
        static void WriteFile(string path, SaveSlotData[] slots)
        {
            var json = JsonUtility.ToJson(new SaveSlotWrapper { Slots = slots }, true);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, json);
            Debug.Log($"[SaveSlotManager] Write {path}\n{json}");
        }
    }
}