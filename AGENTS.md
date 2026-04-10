# AGENTS.md

This document is the project entry guide for any AI model working in this repository.

Read this file before doing any task.
Keep this file up to date.
If a task changes project behavior, file structure, scene flow, debugging strategy, or key architecture, update this file in the same task.

## Project Introduction

This repository(Bottleneck) is a Unity 2D puzzle game about flow networks. It will run on IOS mobile device

The current playable slice is:
- `MainMenu` scene
- `LevelSelect` scene
- `Gameplay` scene
- 4 playable levels stored as `LevelDefinition` assets

Gameplay concept:
- Blue node = source
- Red node = sink
- The player drags through connected nodes from source to sink
- A submitted path adds flow equal to the bottleneck capacity on that selected route
- The player wins only after accumulating the graph's full max flow

Target platform:
- Unity project first
- iOS app later through Xcode export

Current implementation style:
- Code-driven runtime UI and graph generation
- Minimal manual scene setup
- ScriptableObject level data under `Resources`

## Working Rules For AI

- Read this file before making changes.
- After any meaningful change, check whether this file is now outdated.
- If it is outdated, update it before finishing.
- Prefer code-driven solutions over heavy Unity editor wiring.
- Preserve the current scene flow unless the task explicitly changes it.
- Do not silently remove debug logs unless they are clearly noisy or harmful.
- When changing gameplay behavior, add logs that help diagnose the full path from input -> validation -> state change -> win condition.

## Debugging Preference

The project owner manually plays the game and pastes Unity Console logs back into chat for debugging.

Because of that, AI should prefer more logging, not less.

Logging guidance:
- Add `Debug.Log` at scene/controller startup.
- Log UI bootstrap milestones like canvas creation, scene initialization, and level loading.
- Log gameplay decisions such as selected path, validation failure reasons, applied flow, reset, unlocks, and win events.
- Log missing data and invalid state with `Debug.LogWarning` or `Debug.LogError`.
- Keep logs readable and prefix them by subsystem, for example:
  - `[MainMenu]`
  - `[LevelSelect]`
  - `[Gameplay]`
  - `[RuntimeUiFactory]`
  - `[LevelCatalog]`

When debugging, optimize for logs that help trace:
- what scene started
- what level loaded
- what path the player selected
- why a path was accepted or rejected
- how much flow was applied
- whether the win condition was reached

## Current Scene Flow

- `Assets/Scenes/MainMenu.unity`
  - Runtime-built home menu
  - Buttons: `Play`, `Settings`, `Credits`, `Quit`
  - `Settings` and `Credits` are lightweight overlays

- `Assets/Scenes/LevelSelect.unity`
  - Runtime-built level list
  - The level list is generated from all level assets in `Resources/Levels`
  - There are currently 4 playable levels
  - Lock/unlock state is driven by `PlayerPrefs`

- `Assets/Scenes/Gameplay.unity`
  - Runtime-built HUD and graph board
  - Loads selected level from session state
  - Lets player drag a valid node chain from source to sink
  - Submits path flow using current residual capacities

- `Assets/Scenes/SampleScene.unity`
  - Temporary bootstrap scene
  - Also contains `MainMenuController` so pressing Play from the old sample scene still shows the menu
  - Keep this until the team decides it is safe to remove

Build settings currently start from:
- `MainMenu`
- then `LevelSelect`
- then `Gameplay`

## Current File Structure

Top-level important files:
- `memory.txt`
  - High-level design notes and original product direction
- `AGENTS.md`
  - Canonical AI working guide
- `.gitignore`
  - Excludes generated Unity, IDE, cache, and local debug files from GitHub

Main Unity content:

```text
Assets/
  Resources/
    Levels/
      Level01.asset
      Level02.asset
      Level03.asset
      Level04.asset
  Scenes/
    MainMenu.unity
    LevelSelect.unity
    Gameplay.unity
    SampleScene.unity
  Scripts/
    Core/
      LevelDefinition.cs
      LevelCatalog.cs
      GraphModel.cs
      MaxFlowCalculator.cs
      PathSelectionValidator.cs
    Systems/
      SceneNames.cs
      SceneRouter.cs
      GameSession.cs
      ProgressService.cs
    UI/
      RuntimeUiFactory.cs
      MainMenuController.cs
      LevelSelectController.cs
    Gameplay/
      GameplayController.cs
      NodeView.cs
      EdgeView.cs
      SpriteShapeFactory.cs
```

## Architecture Notes

### Core

- `LevelDefinition.cs`
  - ScriptableObject level data
  - Stores nodes, directed edges, capacities, source, and sink

- `LevelCatalog.cs`
  - Loads level assets from `Resources/Levels`
  - Provides ordered level lookup and next-level lookup

- `GraphModel.cs`
  - Runtime graph state
  - Tracks edges, current flow, and remaining capacity

- `MaxFlowCalculator.cs`
  - Computes the graph's target max flow
  - Current algorithm is deterministic and suitable for the prototype

- `PathSelectionValidator.cs`
  - Validates the selected path
  - Rejects invalid starts, invalid ends, loops, invalid hops, and exhausted edges

### Systems

- `SceneRouter.cs`
  - Central scene loading helper

- `GameSession.cs`
  - Stores the selected level id between scenes

- `ProgressService.cs`
  - Uses `PlayerPrefs`
  - Tracks unlocked level progress
  - Tracks simple `Music` and `SFX` settings

### UI

- `RuntimeUiFactory.cs`
  - Creates runtime canvas, text, buttons, toggles, and event system
  - Uses built-in `LegacyRuntime.ttf`

- `MainMenuController.cs`
  - Builds the home page UI at runtime

- `LevelSelectController.cs`
  - Builds the level list UI at runtime

### Gameplay

- `GameplayController.cs`
  - Main gameplay loop controller
  - Loads level
  - Builds HUD
  - Builds graph visuals
  - Handles drag path input
  - Applies flow
  - Checks win condition

- `NodeView.cs`
  - Visual node object with collider and highlight feedback

- `EdgeView.cs`
  - Visual edge line with capacity label

- `SpriteShapeFactory.cs`
  - Creates simple runtime circle sprite for nodes

## Current Known Behavior

- The menu now appears correctly after fixing the built-in font issue.
- `LegacyRuntime.ttf` must be used for the current runtime-generated UI text.
- Batch mode can compile/import the project successfully.
- Batch mode does not play the game interactively, so live interaction debugging depends on the user pasting console logs back into chat.
- Level select now loads 4 levels from `Assets/Resources/Levels`.

## Preferred Change Style

- Keep solutions simple and prototype-friendly.
- Prefer explicit code over clever abstractions.
- Add logs generously around new behavior.
- If a change affects the menu flow, level loading, path validation, or progress logic, update this document.
