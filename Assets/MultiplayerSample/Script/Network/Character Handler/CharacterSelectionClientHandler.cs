using System;
using DarkRift;
using DarkRift.Client;
using MultiplayerGame.Protocol;
using MultiplayerGameModels;
using MultiplayerSample.Core;
using MultiplayerSample.Persistence;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace MultiplayerSample.Networking
{
    public sealed class CharacterSelectionClientHandler : IStartable, IDisposable
    {
        readonly EventBus          _bus;
        readonly INetworkService   _net;
        readonly MessageDispatcher _dispatcher;

        public CharacterSelectionClientHandler(
            EventBus bus,
            INetworkService net,
            MessageDispatcher dispatcher)
        {
            _bus        = bus;
            _net        = net;
            _dispatcher = dispatcher;
        }

        public void Start()
        {
            _bus.Subscribe<CharacterSelectedEvent>(OnSelected);
            _dispatcher.RegisterHandler(
                (ushort)Tag.CHARACTER_SELECTION_CONFIRMED,
                OnConfirmed);
        }

        void OnSelected(CharacterSelectedEvent e)
        {
            try
            {
                using var w = DarkRiftWriter.Create();
                w.Write(new CharacterSelectionRequest { CharacterId = e.Info.Id });
                using var m = Message.Create((ushort)Tag.CHARACTER_SELECTION, w);

                _net.SendMessage(m, SendMode.Reliable);
                Debug.Log($"[Client] Sent CHARACTER_SELECTION id={e.Info.Id}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Client] Failed to send CHARACTER_SELECTION: {ex}");
            }
        }

        void OnConfirmed(MessageReceivedEventArgs a)
        {
            try
            {
                // 1. Считаем, какой слот/персонаж выбрал клиент
                using var msg    = a.GetMessage();
                using var reader = msg.GetReader();
                var dto = reader.ReadSerializable<CharacterSelectionConfirmed>();

                Debug.Log($"[Client] Confirmed id={dto.CharacterId}");
                _bus.Publish(new CharacterSelectionConfirmedEvent { CharacterId = dto.CharacterId });
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Client] Error processing CHARACTER_SELECTION_CONFIRMED: {ex}");
            }
        }
        
        
        public void Dispose()
        {
            // отписываемся
            _bus.Unsubscribe<CharacterSelectedEvent>(OnSelected);
            _dispatcher.UnregisterHandler((ushort)Tag.CHARACTER_SELECTION_CONFIRMED, OnConfirmed);
        }
    }
}