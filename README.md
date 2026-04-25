# Simple Isometric Unity Scene

This project contains a basic Unity 3D scene with:
- A green floor (plane)
- A red cube as the player
- Isometric camera view
- Player movement with WASD keys
- Camera rotation with mouse drag (horizontal orbit around player)

## Setup

1. Open the project in Unity (version 2020.3 or later recommended)
2. Use the menu: **Window → Scene Setup → Create Isometric Scene**
   This will create and save a new scene at `Assets/Scenes/IsometricScene.unity`
3. Press Play to test the scene

## Controls

- **WASD** or **Arrow Keys**: Move the player on the floor plane
- **Mouse Drag** (hold left button and move): Rotate the camera horizontally around the player (isometric orbit)

## Implementation Details

- **IsometricFollow.cs**: Camera script that maintains an isometric offset (height, distance, angles) relative to the player with smooth lerping.
- **PlayerMovement.cs**: Handles WASD movement relative to camera yaw and mouse-controlled horizontal camera orbit.
- **SceneSetup.cs**: Editor script that automates scene creation (floor, player, camera, light).

## Notes

- The player uses a CharacterController for movement.
- The floor uses a standard material with green color and some friction.
- The scene includes a directional light for basic lighting.
- Camera maintains a fixed isometric angle (30° elevation, 45° rotation) but can be orbited horizontally via mouse.

Enjoy your simple isometric scene!