# Case History

A 2D point-and-click detective game set in a hospital, built with Unity 6.
The player explores rooms, examines objects, collects clues and items, and
pieces together what happened, one case file at a time.

> Diploma project, program "Foundation of Creative Industry".
> Status: early prototype (one test scene).

## Concept

Something happened in the hospital, and the records do not add up. The player
works like a detective: every object can hold a detail that does not fit, such
as a clock that stopped at 3:15, or a key tagged "12" with the word "Ward"
scratched out. The game is built around observation and deduction, not reflexes.

Core loop:

1. **Look**: hover over the scene; the cursor changes on anything you can inspect.
2. **Examine**: click an object to read a short description.
3. **Collect**: pick up items; they go to the inventory bar.
4. **Use** *(planned)*: select an item and use it on something in the scene.

## Current features

- Hover detection with a custom "look" cursor
- Click to examine, with an on-screen description that hides after a few seconds
- Picking up items into an inventory
- Inventory bar UI with item icons
- Selecting / deselecting an item in the inventory (highlight)
- Items defined as data assets (ScriptableObjects), not hard-coded

## Requirements

| Tool | Version |
|---|---|
| Unity Editor | **6000.3.14f1** (Unity 6.3) |
| Render pipeline | Universal Render Pipeline 2D (17.3.0) |
| Key packages | Input System 1.19, uGUI 2.0, TextMeshPro, 2D Sprite |
| IDE (optional) | Visual Studio or JetBrains Rider |

## How to run

1. Install **Unity Hub** and Unity **6000.3.14f1** (other 6000.3.x versions should also open the project).
2. Clone the repository:
   ```bash
   git clone https://github.com/MairamKenzh/Case-History.git
   ```
3. In Unity Hub choose **Add → Add project from disk** and select the `Case-History` folder.
   The first import takes a few minutes while Unity rebuilds the `Library` folder.
4. If TextMeshPro asks to import **TMP Essentials**, accept.
5. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

To make a build: **File → Build Profiles**, add `SampleScene`, choose the
platform (Windows / macOS) and press **Build**.

## Controls

| Action | Input |
|---|---|
| Inspect an object | Move the mouse over it (cursor changes) |
| Examine | Left click on the object |
| Pick up an item | Left click on the item |
| Select / deselect an item | Left click on its slot in the inventory bar |

## Project structure

```
Assets/
├── Art/UI/            # cursor and item icon sprites
├── Data/Items/        # item assets (ItemData ScriptableObjects)
├── Prefabs/           # ItemSlot prefab for the inventory bar
├── Scenes/            # SampleScene, the current test room
├── Scripts/           # all gameplay C# code (see docs/ARCHITECTURE.md)
├── Settings/          # URP 2D renderer and pipeline settings
└── TextMesh Pro/      # TMP fonts and resources
Packages/              # Unity package manifest
ProjectSettings/       # Unity project settings and editor version
docs/
└── ARCHITECTURE.md    # how the code is organised
```

## Adding a new item

1. In the Project window: **Create → Case History → Item**.
2. Fill in *Display Name*, *Icon* and *Description*, and save it in `Assets/Data/Items/`.
3. Place a sprite in the scene, add a **BoxCollider2D**, a **Pickup** component
   (assign the item asset) and an **Interactable** component (write its description).

## Adding an object to examine

Add a sprite to the scene with a **BoxCollider2D** and an **Interactable**
component, and write the text in its *Description* field. The camera's
**Physics 2D Raycaster** is what lets the mouse "see" 2D colliders.

## Architecture

The scripts are small components that talk through C# events instead of
referencing each other directly. See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).

## Roadmap

- [ ] Use a selected item on an object (key → door)
- [ ] Several rooms and transitions between them
- [ ] Case file / notebook with found clues
- [ ] Dialogue with characters
- [ ] Save and load
- [ ] Automated tests (Unity Test Framework)

## Author

Mairam Kenzhebekkyzy, [@MairamKenzh](https://github.com/MairamKenzh)
