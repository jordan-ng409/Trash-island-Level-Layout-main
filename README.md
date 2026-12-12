# Trash Island

![Trash Island gameplay](docs/screenshot.png)

> You've crash landed on Trash Island. Find your plane parts scattered across the map, reunite with your dog, and escape the island with your life!

**Trash Island** is a 3D third-person horror and stealth game for PC, built in Unity for a C# data structures course. It is inspired by the movie *Isle of Dogs*. The player explores a maze-like island buried in wreckage, collects the five parts needed to repair a crashed plane, finds a lost dog that then follows them, and returns to the plane while avoiding the guards that patrol the island.

| | |
|---|---|
| **Genre** | 3D third-person action-adventure with collection and escape objectives |
| **Platform** | PC (keyboard and mouse) |
| **Unity version** | 6.3 LTS (6000.3.23f1), Universal Render Pipeline (URP) |
| **Language** | C# |

## Links

- **Game Design Document:** [Trash Island Game Design Document (PDF)](docs/Trash_Island_Game_Design_Document.pdf)
- **Technical video presentation:** _YouTube link coming soon_
- **Team portfolios:**
  - Jordan: [github.com/jordan-ng409](https://github.com/jordan-ng409)
  - Gatai: [github.com/Gatmandu](https://github.com/Gatmandu)
  - Naftal: [github.com/M0S0T1](https://github.com/M0S0T1)

## Features

- **Collect and escape loop:** find 5 plane parts, find the dog, and return to the plane to win. Reaching the plane without everything shows a "The plane needs more parts." message.
- **Randomized parts:** parts spawn at random positions from a list of spawn points, glow so the player can spot them, and snap to the terrain surface.
- **Objective system:** the on-screen objective updates as the game progresses, using a queue of objectives.
- **Ledge climbing:** the player can grab a ledge and climb up, using raycasts to detect the wall and the surface above it.
- **Friend dog:** the dog appears after 3 parts, starts following when touched, walks when close and runs to catch up when the player gets ahead.
- **Guards with pathfinding:** guards patrol random points and chase the player when they come within range, using Unity's NavMesh and NavMesh Agents.
- **Combat and health:** the player punches with left click, guards deal damage with a cooldown, and a health bar changes color as health drops. Guards and the player share a common base class and damage interface.
- **Animation:** player and guard animations (idle, walk, run, strafe, crouch, jump, punch, hit reactions, pickup) driven by Animator Controllers and blend trees.
- **Camera:** third-person camera with a key to switch to first person, built with Cinemachine.
- **Minimap:** hold M to show a minimap with the player's position.
- **Game flow and UI:** intro screen, pause menu with a help page, main menu, and win and lose screens. The win screen shows total time and how many times the map was opened.
- **Audio:** sound effects for key events such as collecting parts, finding the dog, winning and losing.

## Controls

| Input | Action |
|---|---|
| W / A / S / D | Move |
| Shift | Sprint |
| C | Crouch |
| Space | Jump (also starts the game from the intro screen) |
| Left click | Punch |
| V | Switch between first and third person |
| M (hold) | Show the minimap |
| Esc or P | Pause menu |

## Getting started

### Requirements

- [Unity Hub](https://unity.com/download) and **Unity 6.3 LTS, version 6000.3.23f1**, with Windows Build Support
- Git, or [GitHub Desktop](https://desktop.github.com/)
- A PC with a mouse and keyboard

### Open the project

1. Clone the repository (do not download it as a ZIP file):
   ```
   git clone https://github.com/jordan-ng409/Trash-island-Level-Layout-main.git
   ```
2. In Unity Hub, click **Add → Add project from disk**, and choose the cloned folder.
3. Open the project with Unity **6000.3.23f1**. If Unity Hub asks to install that version, accept.
4. Wait for the first import to finish. It can take several minutes, because Unity rebuilds its `Library` folder and restores the packages (Cinemachine, Input System, AI Navigation, TextMeshPro and URP).
5. If Unity opens in **Safe Mode**, check the Console for errors, fix or report them, then click **Exit Safe Mode**.

### Play

1. Open the **MainMenu** scene from `Assets/Scenes` and press **Play**.
2. To go straight into the level, open the **Island_Graybox** scene and press **Play**.
3. Press Space on the intro screen and follow the on-screen objective.

### Troubleshooting

- **Guards don't move:** open the level scene and re-bake the NavMesh (select the object with the **NavMesh Surface** component and click **Bake**).
- **Pink or missing materials:** make sure the project uses the Universal Render Pipeline, and use **Edit → Rendering → Materials → Convert Selected Built-in Materials to URP** if needed.
- **A script reports a missing reference:** open the scene, select the object named in the error and check that its slots are filled.

## Technologies

- **Engine:** Unity 6.3 LTS with the Universal Render Pipeline
- **Language and editor:** C# in Visual Studio
- **Unity packages:** Cinemachine, Input System, AI Navigation (NavMesh), TextMeshPro
- **Animation:** Mixamo clips, Humanoid rigs, Animator Controllers and blend trees
- **Version control:** Git and GitHub (feature branches, pull requests and merge commits)

## Code design and data structures

This project was built for a data structures course, so the code uses a few core concepts on purpose:

- **Queue:** the objective manager stores the objectives in a queue and shows them in order.
- **List:** parts and the dog are placed using lists of spawn points, with `RemoveAt` to avoid repeats.
- **Enum:** a `GameState` enum (Intro, Playing, Won, Lost) controls the flow of the game.
- **Inheritance and interface:** a `Character` base class is shared by the player and enemies, and an `IDamageable` interface defines how things take damage.

## Project structure

```
Assets/
  Animations/     Mixamo animation clips and Animator Controllers
  Audio/          Sound effects
  Prefabs/        Player, guard, dog and part prefabs
  Scenes/         Main menu and game scenes
  Scripts/        All C# gameplay scripts
Packages/         Unity package manifest
ProjectSettings/  Unity project settings
docs/             Game Design Document and README images
```

## Team and contributions

| Member | Contributions |
|---|---|
| **Jordan** ([@jordan-ng409](https://github.com/jordan-ng409)) | Game manager and game states, level and map design, UI and HUD, minimap, pause and main menus, win and lose screens, the friend dog (spawning and following), animation integration (Animator Controllers and scripts), audio, polishing and repository maintenance |
| **Gatai** ([@Gatmandu](https://github.com/Gatmandu)) | Player movement code and animations |
| **Naftal** ([@M0S0T1](https://github.com/M0S0T1)) | Enemy code, guard detection and tracking |

## Asset acknowledgments

This project uses third-party assets. All rights belong to their original creators. They are included only so the project can be opened and evaluated for this course, and any asset will be removed on request.

| Asset | Used for | Creator and link |
|---|---|---|
| Mixamo animations | Player and guard animations | Adobe Mixamo, [mixamo.com](https://www.mixamo.com) |
| RSG DogsPack | Dog model | RetroStyleGames, [Asset Store](https://assetstore.unity.com/packages/3d/characters/animals/german-shepherd-3d-model-367458) |
| Crash-Landed Ship | The crashed plane | Paladin Dog Productions, [Asset Store](https://assetstore.unity.com/packages/3d/environments/sci-fi/crash-landed-ship-57065) |
| URP GanzSE Free Modular Character (Fantasy Low Poly Pack) | Player and guard models | GanzSE, [Asset Store](https://assetstore.unity.com/packages/3d/characters/humanoids/fantasy/ganzse-free-modular-character-fantasy-low-poly-pack-321521) |
| URP WasteOvergrowth | Environment | Sente-Assembly, [Asset Store](https://assetstore.unity.com/packages/3d/environments/wasteovergrowth-comprehensive-trash-and-waste-pack-290387) |
| Low Poly Character Pack | Character models | Floreswa, [Asset Store](https://assetstore.unity.com/packages/3d/characters/humanoids/low-poly-character-pack-357288) |
| Textures Free | Ground and surface textures | Objective Environment, [Asset Store](https://assetstore.unity.com/packages/2d/textures-materials/floors/textures-free-122421) |
| Starter Assets and Standard Assets | Unity sample assets | Unity Technologies |
| Mini First Person Controller | First-person controller | Simi Canari, [Asset Store](https://assetstore.unity.com/packages/tools/input-management/mini-first-person-controller-174710) |
| Sound effects | Gameplay audio | Sourced from YouTube |

## License

The original code and design in this repository were created for a university course. Third-party assets keep their own licenses, as listed above.
