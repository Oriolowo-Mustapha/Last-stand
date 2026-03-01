# Last Stand

A 2D top-down survival shooter built with **Godot 4.6** and **C#**.

## About

Last Stand is an arcade-style game where you fight off endless waves of enemies for as long as you can. Enemies spawn around you, chase you down, and shoot back — survive as long as possible and rack up a high score.

## Gameplay

- **Move** with `W` `A` `S` `D`
- **Aim** with the mouse
- **Shoot** with left mouse button
- Kill enemies to earn **+10 score** each
- Avoid enemy contact (deals damage) and enemy bullets
- When your HP hits zero, it's game over — try to beat your score!

## Features

- Top-down twin-stick shooter controls
- Enemies that chase and shoot at the player
- Wave-based spawning with increasing pressure
- Procedurally generated sound effects and background music (no audio files needed)
- Explosion effects on enemy death
- Start menu and game over screen with score display and restart
- HUD displaying current HP

## Project Structure

```
Script/
  Player.cs         - Player movement, aiming, shooting, and health
  Enemy.cs          - Enemy AI: chasing, shooting, and death/explosion
  Bullet.cs         - Player bullet logic
  EnemyBullet.cs    - Enemy bullet logic
  GameManager.cs    - Spawning enemies, HUD, and game flow
  GameOverUI.cs     - Game over screen with score and restart
  StartMenu.cs      - Start menu with play button
  SoundManager.cs   - Procedurally generated audio (shoot, death, music)
  Background.cs     - Scrolling/tiled background
  Explosion.cs      - Explosion visual effect

Scene/
  Player.tscn       - Player scene
  enemy.tscn        - Enemy scene
  Bullet.tscn       - Player bullet scene
  EnemyBullet.tscn  - Enemy bullet scene
  GameOverUI.tscn   - Game over UI scene
  StartMenu.tscn    - Start menu scene
  SoundManager.tscn - Autoloaded sound manager
```

## Requirements

- [Godot 4.6](https://godotengine.org/) with .NET / C# support
- .NET SDK

## Getting Started

1. Clone the repository
2. Open the project in Godot 4.6 (.NET version)
3. Build the C# solution (`Last Stand.sln`)
4. Press **F5** or click **Play** to run the game

## License

This project is provided as-is for learning and personal use.
