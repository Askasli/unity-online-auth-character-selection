// Assets/Scripts/Equipment/DualResProvider.cs
using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит пару массивов (4K и 2K) и добавляет в них новые текстуры.
/// </summary>
[Serializable]
public class DualResProvider
{
    [SerializeField] Texture2DArray _array4K;
    [SerializeField] Texture2DArray _array2K;

    readonly Dictionary<string, int> _map = new();   // itemID+suffix → slice
    int _next4K, _next2K;

    [Obsolete("Obsolete")]
    public (Texture2DArray array, int slice) GetSlice(string id, Texture2D tex2K, Texture2D tex4K)
    {
        bool high = QualitySettings.masterTextureLimit == 0;
        string key = id + (high ? "_H" : "_L");

        if (_map.TryGetValue(key, out int slice))
            return (high ? _array4K : _array2K, slice);

        // --- новый предмет ---
        ref int next = ref (high ? ref _next4K : ref _next2K);
        var arr      = high ? _array4K : _array2K;

        if (next >= arr.depth)
            throw new InvalidOperationException($"Array for {key} is full");

        Graphics.CopyTexture(high ? tex4K : tex2K, 0, arr, next);
        _map[key] = next;
        return (arr, next++);
    }
}