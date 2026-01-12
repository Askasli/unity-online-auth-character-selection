using System;
using DarkRift;
using DarkRift.Client;
using MultiplayerGame.Protocol;           
using MultiplayerGame.Networking.Messages;
using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using VContainer;
using UnityEngine;
using VContainer.Unity;

namespace MultiplayerSample.Networking
{
    public sealed class HubClientHandler : IStartable, IDisposable
    {
        readonly EventBus _bus;
        readonly INetworkService _net;
        readonly MessageDispatcher _disp;

        public HubClientHandler(EventBus bus, INetworkService net, MessageDispatcher disp)
        {
            _bus = bus;
            _net = net;
            _disp = disp;
        }

        public void Start()
        {
            _bus.Subscribe<HubSceneLoadedEvent>(OnHubLoaded);
            _disp.RegisterHandler((ushort)Tag.HUB_PLAYER_SPAWN, OnPlayerSpawn);
            _disp.RegisterHandler((ushort)Tag.HUB_PLAYER_DESPAWN, OnPlayerDespawn);
        }

        void OnHubLoaded(HubSceneLoadedEvent _)
        {
          
        }

        void OnPlayerSpawn(MessageReceivedEventArgs ea)
        {
            using var msg = ea.GetMessage();
            using var rdr = msg.GetReader();
            var dto = rdr.ReadSerializable<HubPlayerSpawn>();
            _bus.Publish(new PlayerSpawnedEvent
            {
                PlayerId = dto.playerId,
                UserName = dto.userName
            });
        }

        void OnPlayerDespawn(MessageReceivedEventArgs ea)
        {
            using var msg = ea.GetMessage();
            using var rdr = msg.GetReader();
            var dto = rdr.ReadSerializable<HubPlayerDespawn>();
            _bus.Publish(new PlayerDespawnedEvent
            {
                PlayerId = dto.playerId
            });
        }

        public void Dispose()
        {
            _bus.Unsubscribe<HubSceneLoadedEvent>(OnHubLoaded);
            _disp.UnregisterHandler((ushort)Tag.HUB_PLAYER_SPAWN, OnPlayerSpawn);
            _disp.UnregisterHandler((ushort)Tag.HUB_PLAYER_DESPAWN, OnPlayerDespawn);
        }
    }
}
