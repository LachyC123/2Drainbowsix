# Breachline Protocol - Vertical Slice Setup (Unity 2022 LTS + URP + NGO)

## 1) Prerequisites
1. Install **Unity 2022.3 LTS**.
2. Create/open project with **URP (3D)** template.
3. Open Package Manager and install:
   - Netcode for GameObjects
   - Unity Transport
   - (Optional) Multiplayer Tools
4. Copy this repository contents into the Unity project root (or clone directly as the project).

## 2) Scene bootstrap
1. Create a scene: `Assets/Scenes/TrainingComplex_A.scene`.
2. Add a `NetworkManager` GameObject.
3. Add `UnityTransport` + NGO `NetworkManager`.
4. Add a `SceneBootstrap` GameObject with these components:
   - `SceneServiceRegistry`
   - `RoundManager`
   - `TeamCameraManager`
   - `PoolService`
5. Add an `ObjectiveSite` object with `ObjectiveDevice`.
6. Create 10 spawn points (5 attackers, 5 defenders) and wire them into `RoundManager`.

## 3) Player prefab
1. Create `OperatorPlayer` prefab.
2. Add components:
   - `NetworkObject`
   - `CharacterController`
   - `AudioSource`
   - `PlayerController`
   - `PlayerCombat`
   - `PlayerHealth`
   - `PlayerMovementStatus`
   - `PlayerGadgetLoadout`
   - `PlayerInteraction`
   - `FootstepAudioController`
   - `SpectatorController`
3. Add a camera as child and assign to `PlayerController`.
4. Register prefab in NGO `NetworkManager`.

## 4) ScriptableObjects
Create these assets:
- `GameModeConfigSO` (phase timings, team size, objective durations)
- `WeaponDefinitionSO` (Rifle + SMG)
- `RecoilProfileSO` for each weapon

## 5) Destruction & gadgets
1. Put `BreakableSurface` on doors, weak walls, and windows.
2. Add gadget prefabs with `NetworkObject`:
   - `BreachChargeGadget`
   - `ScoutDronePawn` (spawned by `ScoutDroneGadget`)
   - `SnareTrap`
   - `PulseJammerGadget`
3. Add fixed cam objects with `DefenderCameraNode` and register in `TeamCameraManager`.

## 6) UI
Create UGUI canvas and add:
- `HudController`
- `DebugOverlay`
Wire references (ammo text, objective bar, gadget icons, compass, teammate markers).

## 7) Run Host + Client (LAN)
1. Press Play in editor and use your own bootstrap menu/buttons (or call methods through inspector):
   - `NetworkManager.Singleton.StartHost()`
   - `NetworkManager.Singleton.StartClient()`
2. Open second build/editor instance and connect as client.

## 8) Controls (default keyboard)
- Move: WASD
- Sprint: Left Shift
- Crouch: Left Ctrl
- Lean: Q / E
- ADS: Right Mouse
- Fire: Left Mouse
- Gadget: G
- Ping: Middle Mouse
- Plant/Defuse/Interact: F
- Camera cycle (spectator/intel): Mouse Wheel

## Notes
- All combat, destruction, objective, and round transitions are server authoritative.
- This slice prioritizes network correctness and readability over content volume.
