# Grind City - Prototype Assembly Guide

Welcome to the Grind City prototype! You've generated all the scripts, and now it's time to assemble them in the Unity Editor. Follow this guide carefully to bring the game to life.

## 1. Initial Setup

Before you begin, make sure you have completed all the steps in `PROJECT_SETUP.md`, including:
- Creating the Unity Project with URP.
- Importing all required assets (DOTween, Photon, etc.).
- Creating the recommended folder structure inside `Assets/_Project/`.

## 2. Creating Game Data (ScriptableObjects)

Our game is data-driven. We need to create the assets that hold the information for our roles, properties, and events.

### **VERY IMPORTANT: The `Resources` Folder**
The `EventManager` dynamically loads all event cards at runtime. For this to work, the folder containing the event assets **MUST** be inside a folder named `Resources`.

1.  In `Assets`, create a new folder named `Resources`.
2.  Move your entire `_Project/ScriptableObjects` folder into `Assets/Resources`.
3.  The final path should look like: `Assets/Resources/ScriptableObjects/Events/`.

Now, let's create the assets:

1.  **Character Roles**:
    - In the Project window, navigate to `Assets/Resources/ScriptableObjects/CharacterRoles`.
    - Right-click -> **Create > Grind City > Character Role**.
    - Create at least one role. Let's call it "Street Prophet".
    - Select the new asset and fill in the details in the Inspector (e.g., `CredGainMultiplier = 1.1`).

2.  **Properties**:
    - Navigate to `Assets/Resources/ScriptableObjects/Properties`.
    - Right-click -> **Create > Grind City > Property Data**.
    - Create a few property assets (e.g., "Trap House", "Recording Studio").
    - Fill in their details: `PropertyName`, `PurchaseCost`, `BaseRent`, etc.

3.  **Events**:
    - Navigate to `Assets/Resources/ScriptableObjects/Events`.
    - Right-click -> **Create > Grind City > Event Card Data**.
    - Create a few event cards as described in the original `PROJECT_SETUP.md`.

## 3. Creating Core Prefabs

Prefabs allow us to reuse configured objects.

1.  **Player Prefab**:
    - Create a 3D **Capsule**. Name it `Player`.
    - Attach the `PlayerController.cs` script.
    - Drag the `Player` object into `Assets/_Project/Prefabs/Characters/` to create the prefab.

2.  **Tile Prefabs**:
    - Create a 3D **Cube**. Name it `PropertyTile`.
    - Attach the `PropertyTile.cs` script.
    - Drag it into `Assets/_Project/Prefabs/Tiles/`.
    - Repeat for `EventTile`, `GoToJailTile`, and `GoTile`, attaching the correct scripts.

3.  **UI Popups**:
    - In your `CityMap` scene, create a new UI Panel: **GameObject > UI > Panel**. Name it `PropertyPurchasePopup`.
    - Attach the `PropertyPopupUI.cs` script to it. Add Text, Image, and Button components as children of the panel. Drag them to the corresponding fields in the `PropertyPopupUI` script inspector.
    - Drag the configured `PropertyPurchasePopup` object into `Assets/_Project/Prefabs/UI/` to create a prefab. Set the prefab to be inactive by default.
    - Repeat this entire process for the `EventPopup`, using the `EventPopupUI.cs` script.

## 4. Scene Setup: `MainMenu`

(Instructions unchanged from before)
1.  Create a new scene: **File > New Scene**. Save it as `MainMenu` in `Assets/_Project/Scenes/`.
2.  Create a UI Canvas, "Start" and "Quit" buttons.
3.  Create a `MainMenuController` GameObject and attach the script.
4.  Hook up the button `onClick` events to the script's public methods.
5.  Save the scene.

## 5. Scene Setup: `CityMap` (Core Gameplay)

(Instructions are mostly the same, but with more detail on UI popups)

1.  Create a new scene and save it as `CityMap`.
2.  **Create Managers**: Create empty GameObjects for `GameManager`, `BoardManager`, `UIManager`, `EventManager`, `CameraController` and attach their scripts.
3.  **Lay out the Board**: Create 40 `Waypoint` transforms for the player path.
4.  **Configure `BoardManager`**: Assign the `Tile Waypoints`, `Tiles`, and `Jail` info.
5.  **Place the Tiles**: Place your 40 tile prefabs at the waypoint positions and configure them (e.g., assign `PropertyData` to property tiles).
6.  **Configure `GameManager`**: Assign the `Player Prefab`, `Character Roles`, and all other managers.
7.  **Set up the UI**:
    - Create the main HUD Canvas with all the text elements and the dice button.
    - Drag the `PropertyPurchasePopup` and `EventPopup` prefabs from your project folder into the scene, under the Canvas.
    - Select the `UIManager` GameObject. Drag all the HUD elements and the two popup panels into their respective fields in the Inspector.
    - Make sure the popup prefabs in the scene are set to inactive.
8.  **Set up the Camera**: Create a `CinemachineVirtualCamera`, configure it for a 2.5D view, and assign it to the `CameraController`.
9.  **Build Settings**: Add `MainMenu` (index 0) and `CityMap` (index 1) to the build settings.

## 6. Run the Game!

You've done it! Save the `CityMap` scene and press the **Play** button.

**What to Expect**:
- The game starts, a player is created, and the camera follows them.
- You can click the dice roll button. The player will move.
- If you land on an unowned property, the purchase popup will appear. You can buy it or pass.
- If you land on an event tile, the event popup will appear.
- The game will now flow correctly between turns. Good luck!
