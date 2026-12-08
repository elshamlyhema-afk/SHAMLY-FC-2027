# SHAMLY FC 2027

An Android-first football player career game built with Unity 6 and URP.

## Project status
This repository contains the initial playable foundation and project-generation tools. It is not yet a finished commercial game or a ready-to-install APK.

## Target
- Unity 6 (6000.x), Universal Render Pipeline
- Android, ARM64
- Touch-first controls
- Single-player career foundation

## Current foundation
- Player profile and position customization data
- Attribute progression and training
- Match runtime, player movement, ball interaction
- Touch joystick and action buttons
- Follow camera
- Career save data
- Editor bootstrap to generate a starter scene

## Build
1. Open this folder in Unity Hub using a Unity 6 editor with Android Build Support.
2. Open **Tools > SHAMLY FC > Generate Starter Scene**.
3. Set Android as the active build platform.
4. Build an APK from the generated starter scene.

The GitHub Actions workflow can build Android after Unity license and Android build environment secrets are configured.

## Important
Real club/league databases, licensed player likenesses, stadium assets, advanced animation, online multiplayer, and a production-quality Santiago Bernabéu environment require separate data/assets and further development. The starter scene uses original placeholder geometry.
