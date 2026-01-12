using System;
using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace MultiplayerSample.Networking
{
    public sealed class CharacterSpawnService : IStartable, IDisposable
    {
        readonly EventBus          _bus;
        readonly CharacterDatabase _db;
        int                        _confirmedCharId = -1;
        bool                       _hubSceneActive  = false;

        [Inject]
        public CharacterSpawnService(EventBus bus, CharacterDatabase db)
        {
            _bus = bus;
            _db  = db;
        }

        public void Start()
        {
            // 1) Server confirmed character selection
            _bus.Subscribe<CharacterSelectionConfirmedEvent>(OnConfirmed);

            // 2) Track scene loads (spawn only in hub)
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        void OnConfirmed(CharacterSelectionConfirmedEvent e)
        {
            _confirmedCharId = e.CharacterId;
            Debug.Log($"[CharSpawn] Selection confirmed. CharacterId={_confirmedCharId}");
            TrySpawn();
        }

        void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _hubSceneActive = scene.name == "Hub";
            Debug.Log($"[CharSpawn] Scene loaded. Name={scene.name}, IsHub={_hubSceneActive}");
            TrySpawn();
        }

        void TrySpawn()
        {
            if (!_hubSceneActive)
                return;

            if (_confirmedCharId < 0)
                return;
            
            _hubSceneActive  = false;
            int id = _confirmedCharId;
            _confirmedCharId = -1;

            var def = _db.GetDefinition(id);
            if (def?.runtimePrefab == null)
            {
                Debug.LogError($"[CharSpawn] Missing runtimePrefab. CharacterId={id}");
                return;
            }

            var spawnPoint = Object.FindObjectOfType<HubSpawnPoint>();
            if (spawnPoint == null)
            {
                Debug.LogError("[CharSpawn] HubSpawnPoint not found in scene.");
                return;
            }

            var go = Object.Instantiate(
                def.runtimePrefab,
                spawnPoint.transform.position,
                spawnPoint.transform.rotation
            );
            go.name = $"Player_{def.charName}";
            Debug.Log($"[CharSpawn] Spawned character successfully. Name={def.charName}, Id={id}");
        }

        public void Dispose()
        {
            _bus.Unsubscribe<CharacterSelectionConfirmedEvent>(OnConfirmed);
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }
}
