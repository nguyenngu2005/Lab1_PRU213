# Space Explorer - Lab 1

Space Explorer is a simple 2D Unity game for the PRU213 Lab 1 assignment. The player controls a spaceship, avoids asteroids, collects stars for points, and can shoot lasers to destroy incoming asteroids.

## Scenes

- `MainMenu`: Shows the game title, Play button, Instructions button, and Quit button.
- `Gameplay`: Contains the spaceship, background, score display, asteroid spawner, star spawner, and gameplay manager.
- The gameplay background drifts during play, with an extra moving starfield layer to make the space scene feel alive.
- Gameplay UI shows score on the upper left, survival time on the upper right, and weapon heat under the timer.
- `EndGame`: Shows the final score and provides Play Again, Home, and Quit options.
- Menu and EndGame text use a dark overlay and text shadow for better readability.
- UI canvases use Constant Pixel Size and Pixel Perfect rendering so text stays sharper in the Game view.

## Controls

- Arrow keys or WASD: Move the spaceship.
- Space: Shoot laser.
- Shooting repeatedly builds weapon heat. At high heat the UI shows `OVERHEAT`, the ship emits sparks, and the fire rate slows down until the weapon cools. Laser travel speed stays unchanged.
- Rare shield power-ups appear during gameplay as cyan rings. The first one appears after about 6 seconds for easier testing; after that, the spawner checks every 12 seconds with a 20% chance. Collecting one creates a large shield around the whole spaceship for about 10 seconds; it protects from one asteroid hit, then expands/fades out with a particle effect before disappearing. If it is not used within 10 seconds, it expires with the same disappearing effect.
- Quit buttons stop Play Mode in the Unity Editor and quit the application in a built player.
- Laser shots, star collection, shield pickup/use, and game over all play procedural sound effects.
- Main Menu background music uses `yakastreams-retro-gaming-271301.mp3`.
- Gameplay background music uses `fassounds-play-time-fun-upbeat-gaming-birthday-music-259703.mp3`.
- EndGame background music uses `xtremefreddy-game-music-loop-6-144641.mp3`.

## Scoring

- Collect a star: +10 points.
- Hit an asteroid without shield: -10 points, then the game ends.
- Hit an asteroid with shield: the asteroid is destroyed, the shield plays a short disappearing effect, and the game continues. The shield also expires automatically after about 10 seconds.
- The final score is stored with `PlayerPrefs` and displayed in the EndGame scene.

## Main Scripts

- `PlayerController`: Handles movement, shooting, star collection, shield pickup, shield wrap/fade visuals, and asteroid collision.
- `GameManager`: Tracks score, survival time, weapon heat UI, and transitions to EndGame.
- `EndGameManager`: Displays the final score and handles EndGame buttons.
- `MainMenuManager`: Handles Main Menu buttons and the instructions panel.
- `Asteroid`: Moves asteroids with random speed, sideways drift, and rotation.
- `Laser`: Moves laser shots upward and destroys asteroids on trigger collision.
- `Spawner`: Spawns asteroids at random horizontal slots.
- `StarSpawner`: Spawns collectible stars at random horizontal slots.
- `Star`: Moves stars downward and destroys them when they leave the play area.
- `ShieldSpawner`: Spawns low-rate shield power-ups; the player must collect them before the shield activates.
- `ShieldPowerUp`: Creates the shield collectible visuals, trigger collider, and downward movement.
- `GameplayBackgroundMotion`: Adds subtle runtime movement to the gameplay background.
- `MovingStarfield`: Adds a visible scrolling layer of small stars over the gameplay background.
- `SceneTransitionManager`: Adds a fade transition when moving between scenes.
- `SoundManager`: Generates and plays laser, star, shield, and game-over sound effects.
- `GameEffects`: Spawns small particle bursts for shield pickup, shield disappearance, overheat puffs, and game over.
- `Lab1AudioSetup`: Editor-only setup that attaches the requested music files without changing the current UI layout.
- `Lab1FeatureSetup`: Editor-only setup that attaches the moving background and shield spawner without changing the current menu/UI layout.

## Setup Notes

`Assets/Editor/Lab1SceneSetup.cs` was used to configure the lab scenes automatically. It creates Main Menu UI, adds the Gameplay score display, connects EndGame button events, adds scene transition managers, and ensures the three lab scenes are enabled in Build Settings.
