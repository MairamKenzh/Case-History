# Architecture

This document describes how the code of *Case History* is organised. All
gameplay code lives in `Assets/Scripts/` (8 scripts, about 250 lines).

## Main idea: components that talk through events

Each script does one job and is attached to a GameObject in the scene. Scripts
do not hold references to each other. Instead, a script **raises a static C#
event** (`public static event Action<...>`) and any other script that cares
**subscribes** to it in `OnEnable` and unsubscribes in `OnDisable`.

Why this way:

- Objects in the scene know nothing about the UI, so a new clue or item can be
  added without changing any other script.
- The UI can be replaced or removed without breaking gameplay.
- Each script is small and easy to read and test.

The trade-off is that static events are global: there is one inventory and one
description box per scene. That is fine for this game's scope.

## Input

Mouse input goes through Unity's **EventSystem**. The main camera has a
**Physics 2D Raycaster**, so objects with a `Collider2D` receive pointer
events (`IPointerEnterHandler`, `IPointerExitHandler`, `IPointerClickHandler`).
UI elements (inventory slots) receive the same events through the Canvas
Graphic Raycaster. There is no custom input code.

## Scripts

### World objects

| Script | Attached to | Responsibility | Raises | Listens to |
|---|---|---|---|---|
| `Interactable` | Any object you can examine (Clock, Key) | Detects hover and click; holds the description text | `HoverStarted`, `HoverEnded`, `DescriptionRequested(string)` | Unity pointer events |
| `Pickup` | Items in the world (Key) | On click, reports the item and hides the object | `PickedUp(ItemData)` | Unity pointer click |

### Data

| Script | Type | Responsibility |
|---|---|---|
| `ItemData` | ScriptableObject | Describes an item: `DisplayName`, `Icon`, `Description`. Created through **Create → Case History → Item**; assets live in `Assets/Data/Items/`. |

### Managers and logic

| Script | Attached to | Responsibility | Raises | Listens to |
|---|---|---|---|---|
| `Inventory` | Managers | Keeps the list of collected items (no duplicates) and the selected item; clicking the selected item again deselects it | `ItemAdded(ItemData)`, `SelectionChanged(ItemData)` | `Pickup.PickedUp`, `InventorySlot.Clicked` |
| `CursorManager` | Managers | Switches to the "look" cursor while hovering an interactable, back to default after | — | `Interactable.HoverStarted`, `HoverEnded` |

### UI

| Script | Attached to | Responsibility | Raises | Listens to |
|---|---|---|---|---|
| `DescriptionBox` | Canvas / DescriptionText | Shows the description text and clears it after `showDuration` seconds (3 s) | — | `Interactable.DescriptionRequested` |
| `InventoryUI` | Canvas / InventoryBar | Creates a slot from the `ItemSlot` prefab for each new item; highlights the selected one | — | `Inventory.ItemAdded`, `SelectionChanged` |
| `InventorySlot` | `ItemSlot` prefab | Shows one item icon; reports clicks; tints itself when selected | `Clicked(ItemData)` | Unity pointer click |

## Event flow

```mermaid
flowchart LR
    subgraph World
        I[Interactable]
        P[Pickup]
    end
    subgraph Logic
        INV[Inventory]
        CM[CursorManager]
    end
    subgraph UI
        DB[DescriptionBox]
        IUI[InventoryUI]
        S[InventorySlot]
    end

    I -- HoverStarted / HoverEnded --> CM
    I -- DescriptionRequested --> DB
    P -- PickedUp --> INV
    S -- Clicked --> INV
    INV -- ItemAdded --> IUI
    INV -- SelectionChanged --> IUI
    IUI -- creates / highlights --> S
```

### Example: picking up the key

1. The player clicks the Key. It has both `Interactable` and `Pickup`.
2. `Interactable` raises `DescriptionRequested`, and `DescriptionBox` shows the text.
3. `Pickup` raises `PickedUp(Key_Room12)` and hides the Key object.
4. `Inventory` adds the item and raises `ItemAdded`.
5. `InventoryUI` creates a new `InventorySlot` with the key icon.
6. Clicking the slot raises `InventorySlot.Clicked` → `Inventory` updates the
   selection → `SelectionChanged` → `InventoryUI` highlights the slot.

## Scene setup (`SampleScene`)

```
Main Camera        Camera + Physics 2D Raycaster
Global Light 2D    URP 2D light
Clock              Sprite + BoxCollider2D + Interactable
Key                Sprite + BoxCollider2D + Interactable + Pickup
Canvas
├── DescriptionText  TextMeshPro + DescriptionBox
└── InventoryBar     layout container + InventoryUI
EventSystem        EventSystem + Input System UI module
Managers           CursorManager + Inventory
```

## Extending the game

- **New item**: create an `ItemData` asset, put `Pickup` + `Interactable` on a
  sprite with a collider. No code needed.
- **Using items on objects** (next step): a new component on scene objects
  (for example `ItemTarget`) can read the currently selected item from
  `Inventory.SelectionChanged` and react on click when the right item is
  selected.
- **New UI**: subscribe to the existing events; gameplay scripts do not change.
