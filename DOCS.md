# Space Explorer - Lab 1 Documentation

## 1. General Information

- Course: PRU213
- Assignment: Lab 1
- Project name: Space Explorer
- Engine version: Unity 6000.4.6f1
- Genre: 2D arcade space shooter
- Repository: https://github.com/nguyenngu2005/Lab1_PRU213

## 2. Game Overview

Space Explorer is a 2D space shooter game where the player controls a spaceship, avoids incoming asteroids, collects stars for points, shoots lasers to destroy asteroids, and tries to survive as long as possible.

The project contains three main scenes:

- `MainMenu`: The main menu scene with Play, Instructions, and Quit options.
- `Gameplay`: The main game scene with the player spaceship, asteroids, stars, score UI, survival timer, heat indicator, shield power-up, background animation, and gameplay music.
- `EndGame`: The game-over scene that displays the final score and provides Play Again, Home, and Quit options.

## 3. Controls

- `Arrow keys` or `WASD`: Move the spaceship.
- `Space`: Shoot lasers.
- Collect stars to increase the score.
- Avoid asteroids to stay alive.
- Shoot asteroids with lasers to destroy them.
- Collect the cyan shield power-up to protect the spaceship for up to 10 seconds or block one asteroid collision.
- Repeated shooting increases weapon heat. When the weapon overheats, the fire rate becomes slower until the weapon cools down.

## 4. Scoring System

- Collecting one star gives `+10` points.
- Colliding with an asteroid without a shield subtracts `10` points and ends the game.
- Colliding with an asteroid while the shield is active destroys the asteroid, consumes the shield, and allows the game to continue.
- The final score is saved with `PlayerPrefs` and displayed in the `EndGame` scene.

## 5. Implemented Features

### 5.1 Main Menu

- Displays the game title `SPACE EXPLORER`.
- Includes a `Play` button to load the Gameplay scene.
- Includes an `Instructions` button to show the how-to-play panel.
- Includes a `Quit` button to exit the game.
- The Quit button works both in Unity Editor Play Mode and in the built application.

### 5.2 Gameplay

- The player can move within the screen boundaries.
- The player can shoot lasers by pressing or holding Space.
- Asteroids spawn randomly and move with random speed, sideways drift, and rotation.
- Stars spawn randomly and can be collected for score.
- The score is displayed in the upper-left corner.
- The survival timer is displayed in the upper-right corner using the `Time: mm:ss` format.
- The weapon heat indicator is displayed below the timer.
- Repeated shooting increases heat. When the heat passes the threshold, the UI shows `OVERHEAT`, the spaceship gets an orange tint/spark effect, and the shooting cooldown increases.
- The background has subtle motion, and an additional moving starfield layer makes the gameplay scene feel more alive.
- Shield power-ups spawn at a low rate and can be collected by the player.

### 5.3 Shield Power-Up

- The shield is a collectible item and does not activate automatically.
- The first shield spawns after about 6 seconds to make testing easier.
- Later shields are checked every 12 seconds with a 20% spawn chance.
- When collected, the shield creates an ellipse-shaped barrier around the whole spaceship.
- The shield lasts up to 10 seconds.
- If the player collides with an asteroid while shielded, the shield blocks the hit, destroys the asteroid, and the game continues.
- When the shield is used or expires, it expands/fades out for 0.5 seconds with a particle effect.

### 5.4 End Game

- Displays the `GAME OVER` title.
- Displays the player's final score.
- Includes a `Play Again` button to restart Gameplay.
- Includes a `Home` button to return to Main Menu.
- Includes a `Quit` button to exit the game.

### 5.5 Audio and Visual Effects

- Main Menu background music uses `yakastreams-retro-gaming-271301.mp3`.
- Gameplay background music uses `fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3`.
- EndGame background music uses `xtremefreddy-game-music-loop-6-144641.mp3`.
- The game has sound effects for laser shooting, star collection, shield pickup/use, and game over.
- The game has particle effects for game over, shield pickup, shield disappearance, and weapon overheat.

## 6. Main Script Structure

| Script | Responsibility |
|---|---|
| `MainMenuManager.cs` | Handles Play, Instructions, and Quit actions in the Main Menu scene. |
| `PlayerController.cs` | Controls player movement, shooting, shield behavior, weapon heat, and collisions with stars/asteroids. |
| `GameManager.cs` | Manages score, survival timer, heat UI, final score saving, and the transition to EndGame. |
| `EndGameManager.cs` | Displays the final score and handles Play Again, Home, and Quit actions. |
| `Spawner.cs` | Spawns asteroids at random positions. |
| `Asteroid.cs` | Moves asteroids downward with sideways drift and rotation. |
| `Laser.cs` | Moves laser shots upward and destroys asteroids on collision. |
| `StarSpawner.cs` | Spawns collectible stars. |
| `Star.cs` | Moves stars downward and destroys them when they leave the screen. |
| `ShieldSpawner.cs` | Spawns shield power-ups at a low rate. |
| `ShieldPowerUp.cs` | Creates the visual and trigger collider for the shield collectible. |
| `GameplayBackgroundMotion.cs` | Adds subtle runtime motion to the gameplay background. |
| `MovingStarfield.cs` | Creates a visible moving starfield layer over the background. |
| `SceneTransitionManager.cs` | Adds fade transitions between scenes. |
| `SoundManager.cs` | Generates and plays procedural sound effects. |
| `GameEffects.cs` | Creates particle effects for gameplay events. |

## 7. Scenes and Build Settings

The project uses three main scenes in Build Settings:

1. `Assets/Scenes/MainMenu.unity`
2. `Assets/Scenes/Gameplay.unity`
3. `Assets/Scenes/EndGame.unity`

Scene flow:

`MainMenu -> Gameplay -> EndGame`

From the `EndGame` scene, the player can:

- Restart `Gameplay`
- Return to `MainMenu`
- Quit the game

## 8. How to Run the Project

1. Open Unity Hub.
2. Add the `SpaceExplorer` project folder.
3. Open the project with Unity `6000.4.6f1`.
4. Open `Assets/Scenes/MainMenu.unity`.
5. Press Play in the Unity Editor.
6. Click `Play` in the Main Menu to start the game.

## 9. Test Checklist

- Main Menu is displayed correctly.
- Play button loads the Gameplay scene.
- Instructions panel can be opened and closed.
- Quit button stops Play Mode in the Unity Editor.
- Player moves with Arrow keys or WASD.
- Space shoots lasers.
- Lasers can destroy asteroids.
- Collecting a star adds `+10` points.
- Score UI updates correctly.
- Survival timer runs in the upper-right corner.
- Weapon heat increases when Space is pressed repeatedly.
- `OVERHEAT` appears when the weapon becomes too hot.
- During overheat, the spaceship shows an orange tint/spark effect.
- During overheat, the fire rate slows down while laser travel speed remains unchanged.
- Shield power-up spawns and can be collected.
- Shield wraps around the spaceship after collection.
- Shield blocks one asteroid collision.
- Shield disappears automatically after about 10 seconds if unused.
- Colliding with an asteroid without a shield loads the EndGame scene.
- EndGame displays the final score.
- Play Again, Home, and Quit buttons work correctly.

## 10. Conclusion

Space Explorer meets the main requirements of Lab 1: it includes three scenes, a main menu, gameplay, an end-game screen, player movement, shooting, random asteroid movement, collectible stars, collision/scoring logic, score display, final score display, and scene transitions.

In addition to the required features, the project includes extra polish such as background music, sound effects, particle effects, moving background, shield power-up, survival timer, and weapon overheat system.
