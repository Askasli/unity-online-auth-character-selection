using UnityEngine;
using VContainer;
using MultiplayerSample.Persistence;   

public class HubSelfSpawn : MonoBehaviour
{
    [Inject] SaveSlotService   _save;   
    [Inject] CharacterDatabase _db;     
    [SerializeField] Transform _spawnPoint; 

    void Start()
    {
        int charId = _save.SelectedCharacterId;
        Debug.Log($"[HubSelfSpawn] Selected CharacterId={charId}");

        if (charId < 0)
        {
            Debug.LogError("[HubSelfSpawn] CharacterId has not been confirmed by the server yet.");
            return;
        }

        var def = _db.GetDefinition(charId);
        if (def == null)
        {
            Debug.LogError($"[HubSelfSpawn] Character definition not found. CharacterId={charId}");
            return;
        }

        if (def.runtimePrefab == null)
        {
            Debug.LogError($"[HubSelfSpawn] runtimePrefab is null. CharacterId={charId}");
            return;
        }

        if (_spawnPoint == null)
        {
            Debug.LogError("[HubSelfSpawn] Spawn point is not assigned.");
            return;
        }

        var go = Instantiate(
            def.runtimePrefab,
            _spawnPoint.position,
            _spawnPoint.rotation
        );
        go.name = $"Player_{def.charName}";
        Debug.Log($"[HubSelfSpawn] Character spawned successfully. Name={def.charName}, Id={charId}");
    }
}