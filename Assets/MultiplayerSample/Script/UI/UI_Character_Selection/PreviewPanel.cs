// PreviewPanel.cs
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class PreviewPanel : MonoBehaviour
{
    [SerializeField] private Transform previewRoot;
    [SerializeField] private TMP_Text   nameLabel;
    [SerializeField] private TMP_Text   classLabel;
    [SerializeField] private TMP_Text   descriptionLabel;

    private readonly Dictionary<GameObject, Queue<GameObject>> pools = new();
    private GameObject currentInstance;
    private GameObject currentPrefab;

    /// Initializes pools by creating a single instance for each PreviewPrefab
    public void InitPools(IEnumerable<CharacterInfo> chars)
    {
        foreach (var ch in chars)
        {
            var prefab = ch.PreviewPrefab;
            if (prefab == null) continue;
            
            if (!pools.ContainsKey(prefab))
            {
                var q    = new Queue<GameObject>();
                var inst = Instantiate(prefab, previewRoot);
                inst.SetActive(false);
                q.Enqueue(inst);
                pools[prefab] = q;
            }
        }
    }

    public void Show(CharacterInfo info)
    {
        //If the same prefab is already shown, do not restart the Animator only update the text fields.
        if (info.PreviewPrefab == currentPrefab && currentInstance != null)
        {
            if (nameLabel   != null) nameLabel.text        = info.Name;
            if (classLabel  != null) classLabel.text       = info.Class.ToString();
            if (descriptionLabel != null) descriptionLabel.text = info.Description;
            return;
        }
        
        // Otherwise, fully replace the preview instance.
        Clear();

        currentPrefab = info.PreviewPrefab;
        if (currentPrefab != null && pools.TryGetValue(currentPrefab, out var q))
        {
            currentInstance = q.Count > 0 
                ? q.Dequeue() 
                : Instantiate(currentPrefab, previewRoot);
            currentInstance.transform.SetParent(previewRoot, false);
            currentInstance.SetActive(true);
        }

        if (nameLabel   != null) nameLabel.text        = info.Name;
        if (classLabel  != null) classLabel.text       = info.Class.ToString();
        if (descriptionLabel != null) descriptionLabel.text = info.Description;
    }

    public void Clear()
    {
        if (currentInstance != null && currentPrefab != null 
            && pools.TryGetValue(currentPrefab, out var q))
        {
            currentInstance.SetActive(false);
            q.Enqueue(currentInstance);
        }

        currentInstance = null;
        currentPrefab   = null;

        if (nameLabel   != null) nameLabel.text        = "";
        if (classLabel  != null) classLabel.text       = "";
        if (descriptionLabel != null) descriptionLabel.text = "";
    }
}
