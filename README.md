# Unity Online Client Showcase - Auth + Character Selection

This repository is a focused Unity showcase that demonstrates how I structure a small online client around:
server-backed authentication, character selection, persistence (save slots), and simple UI navigation.
The goal is not a “complete game”, but a clean, reviewable example of real multiplayer client patterns.

# What’s inside (high level)

✅ **Network client architecture (DarkRift 2)**  
✅ **Authentication flow (client-side handler + message routing)**  
✅ **Character selection flow** (request → server confirmation → spawn in Hub)  
✅ **Persistence / Save slots** (local JSON, slot model, safe fallback logic)  
✅ **UI navigation (basic but functional)** (open/close/overlay/back stack)  
✅ **DI & service-oriented structure** (VContainer + LifetimeScope, singletons, entry points)  
✅ **Message dispatching & send queue** (priority queue + TTL to avoid flooding)

This is the type of structure I use for multiplayer prototypes: minimal coupling, explicit responsibilities,
and systems that can be extended without turning into a monolith.

# Demo flow (how it works)

1. Client connects to the game server (DarkRift 2).
2. Client performs **authentication** (server-side auth is assumed; this repo focuses on the client architecture).
3. Player opens **Character Selection** UI and selects a character.
4. Client sends the selection request → server responds with **CharacterSelectionConfirmed**.
5. Client loads the **Hub** scene.
6. On `sceneLoaded` + `selectionConfirmed` (order doesn’t matter), client spawns the selected character.

Key idea: spawning is triggered only when **both conditions** are true:
- Hub scene is active
- Character selection is confirmed by the server

This avoids race conditions caused by network timing and scene load timing.

# Architecture notes (what I want to show)

# DI / Composition Root (VContainer)
All runtime services are registered in a single composition root (LifetimeScope):
- network client instance
- network services (dispatcher, authentication handler)
- persistence services
- “entry points” that subscribe to events and drive flow

This keeps MonoBehaviours thin and reduces hidden dependencies.