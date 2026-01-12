using System;
using System.Collections.Generic;
using DarkRift;
using DarkRift.Client;
using UnityEngine;

namespace MultiplayerSample.Networking
{
    public class MessageDispatcher
    {
        private readonly Dictionary<ushort, Action<MessageReceivedEventArgs>> _handlers = new();

        public void RegisterHandler(ushort tag, Action<MessageReceivedEventArgs> handler)
        {
            if (_handlers.ContainsKey(tag))
                _handlers[tag] += handler;
            else
                _handlers[tag] = handler;
        }

        public void UnregisterHandler(ushort tag, Action<MessageReceivedEventArgs> handler)
        {
            if (!_handlers.TryGetValue(tag, out var existing)) 
                return;

            existing -= handler;
            if (existing == null)
                _handlers.Remove(tag);
            else
                _handlers[tag] = existing;
        }
        
        public void Dispatch(MessageReceivedEventArgs e)
        {
            if (!_handlers.TryGetValue(e.Tag, out var handler))
            {
                Debug.LogWarning($"[Dispatcher] No handler for tag {e.Tag}");
                return;
            }

            try
            {
                handler.Invoke(e);                 
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Dispatcher] Handler exception: {ex}");
            }
        }
    }
}