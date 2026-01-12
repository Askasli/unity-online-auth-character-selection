using System;
using System.Collections.Generic;
using UnityEngine;

namespace MultiplayerSample.Core
{
    public class EventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

        public EventBus() => Debug.Log($"[EventBus] ctor  id={GetHashCode()}");

        public void Publish<TEvent>(TEvent evt)
        {
            Type eventType = typeof(TEvent);
            if (_subscribers.TryGetValue(eventType, out var handlers))
            {
                foreach (Delegate handler in handlers)
                {
                    (handler as Action<TEvent>)?.Invoke(evt);
                }
            }
        }

        public void Subscribe<TEvent>(Action<TEvent> handler)
        {
            Type eventType = typeof(TEvent);
            if (!_subscribers.ContainsKey(eventType))
            {
                _subscribers[eventType] = new List<Delegate>();
            }

            _subscribers[eventType].Add(handler);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> handler)
        {
            Type eventType = typeof(TEvent);
            if (_subscribers.TryGetValue(eventType, out var handlers))
            {
                handlers.Remove(handler);
            }
        }
    }
}