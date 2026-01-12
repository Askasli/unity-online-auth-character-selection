using System;
using System.Collections.Generic;
using MultiplayerSample.UI;
using UnityEngine;


[Serializable]
public struct ScreenEntry
{
    [Tooltip("Screen ID — see ScreenId")]
    public ScreenId Id;
    [Tooltip("Panel root object (can be inactive)")]
    public GameObject ScreenRoot;
}

namespace MultiplayerSample.UI
{

    public sealed class MenuHandler : MonoBehaviour, IMenuActionHandler
    {
        readonly Dictionary<ScreenId, ScreenView> _map = new();
        readonly Stack<ScreenId> _history = new();
        public ScreenId CurrentScreen => _history.Count > 0 ? _history.Peek() : ScreenId.None;

        void Awake()
        {
            var allViews = GetComponentsInChildren<ScreenView>(includeInactive: true);
            foreach (var view in allViews)
            {
                _map[view.Id] = view;
            }
            
            // Seed history with the first active screen (if any)
            foreach (var kv in _map)
            {
                if (kv.Value.gameObject.activeSelf)
                {
                    _history.Push(kv.Key);
                    break;
                }
            }
        }
        
        public void Handle(MenuActionData action)
        {
            if (!Enum.TryParse<ScreenId>(action.TargetId, out var id))
            {
                Debug.LogWarning($"MenuHandler: failed to parse '{action.TargetId}' into ScreenId");
                return;
            }

            switch (action.Type)
            {
                case MenuActionType.OpenMenu:
                    Open(id);
                    break;
                case MenuActionType.CloseMenu:
                    Close(id);
                    break;
                case MenuActionType.SelectItem: /* TODO */ break;
                case MenuActionType.TriggerEvent: /* TODO */ break;
            }
        }

        public void Open(ScreenId id) => Switch(id, open: true, closeOthers: false);
        public void Close(ScreenId id) => Switch(id, open: false, closeOthers: true);
        public void Switch(ScreenId id) => Switch(id, open: true, closeOthers: true);
        public void Overlay(ScreenId id) => Switch(id, open: true, closeOthers: false);

        void Switch(ScreenId id, bool open, bool closeOthers)
        {
            if (!_map.TryGetValue(id, out var view))
            {
                Debug.LogWarning($"MenuHandler: screen {id} not found");
                return;
            }

            if (open)
            {
                // If closeOthers == true, hide all other screens first
                if (closeOthers)
                {
                    foreach (var kv in _map)
                        if (kv.Key != id)
                            kv.Value.Hide();
                    _history.Clear();
                }

                view.Show();
                if (_history.Count == 0 || _history.Peek() != id)
                    _history.Push(id);
            }
            else
            {
                view.Hide();
                if (_history.Count > 0 && _history.Peek() == id)
                    _history.Pop();
            }
        }

        public void Back()
        {
            if (_history.Count <= 1) return;

            // Hide current screen
            var current = _history.Pop();
            if (_map.TryGetValue(current, out var currView))
                currView.Hide();

            // Show previous screen
            var previous = _history.Peek();
            if (_map.TryGetValue(previous, out var prevView))
                prevView.Show();
        }
    }
}