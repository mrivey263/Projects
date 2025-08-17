# Grind City - Unity Project Setup Guide

This guide will walk you through setting up the Unity project for "Grind City".

## 1. Create a New Unity Project

1.  Open **Unity Hub**.
2.  Ensure you have **Unity 2022.3 LTS** (or a later 2022.x version) installed.
3.  Click **New Project**.
4.  Select the **3D (URP)** template. If it's not available, select the `3D Core` template and we will install URP manually in the next steps.
5.  Set the **Project Name** to "Grind City".
6.  Choose a location and click **Create Project**.

## 2. Install Required Packages

If you did not start with the URP template, or to confirm everything is installed:

1.  In Unity, go to **Window > Package Manager**.
2.  In the top-left of the Package Manager window, make sure **Packages: Unity Registry** is selected.
3.  Find and install the following packages:
    *   **Universal RP** (If not already installed)
    *   **Cinemachine** (For camera control)
    *   **TextMeshPro** (Should be installed by default, but confirm)
    *   **Input System** (For modern input handling)

## 3. Import Assets from the Asset Store

1.  Go to **Window > Asset Store**. The Asset Store may open in a browser window.
2.  Search for and "Add to My Assets" the following **free** packages. Then, in the Unity Editor's Package Manager (under **Packages: My Assets**), download and import them into your project.
    *   **DOTween (HOTween v2)**: Essential for animations. After importing, a "DOTween Utility Panel" will appear. Click **Setup DOTween...** to complete the installation.
    *   **Photon PUN 2 - FREE**: For multiplayer hooks. You can skip the setup wizard for now.
    *   **Filebase**: This asset gives you access to a library of free assets. We'll use it to get a suitable isometric tile palette.
        *   After importing Filebase, open it from **Window > Filebase**.
        *   Create a free account.
        *   Search for an isometric or city-themed tile palette that fits the "Grind City" aesthetic (e.g., "Pixel Isometric Tile Set" or similar). Download and import it.

## 4. Recommended Project Folder Structure

To keep the project organized, create the following folders under the main `Assets` directory:

```
Assets/
|-- _Project/
|   |-- Animations/
|   |-- Audio/
|       |-- Music/
|       |-- SFX/
|   |-- Fonts/
|   |-- Materials/
|   |-- Models/
|   |-- Prefabs/
|       |-- Characters/
|       |-- Environment/
|       |-- Tiles/
|       |-- UI/
|   |-- Scenes/
|   |-- ScriptableObjects/
|       |-- CharacterRoles/
|       |-- Events/
|       |-- Properties/
|   |-- Scripts/
|       |-- Core/
|       |-- Managers/
|       |-- Player/
|       |-- TileLogic/
|       |-- UI/
|   |-- Shaders/
|   |-- Sprites/
|   |-- Textures/
|-- DOTween/
|-- Photon/
|-- TextMesh Pro/
|-- ... (Other imported asset folders)
```

**Why this structure?**
-   Placing all your custom assets in a `_Project` folder keeps them separate from imported packages, making updates and organization much easier.
-   Sub-folders for each asset type are self-explanatory and standard practice.

Once you have completed these steps, your project will be ready for the code and scene setup.
