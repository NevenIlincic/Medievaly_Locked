# Medievaly Locked

> **3D Escape Room inspired Mobile VR Game**

[![Engine](https://img.shields.io/badge/Engine-Unity%202022.3.62f3-478CBF?logo=unity&logoColor=white)](#)
[![Platform](https://img.shields.io/badge/Platform-Mobile-blue)](#)
[![Status](https://img.shields.io/badge/Status-Finished-success)](#)

<!-- <a href="https://mexa123.itch.io/commanders-defense">
  <img src="https://cdn.simpleicons.org/itchdotio/FA5C5C" alt="itch.io" width="24" height="24" valign="middle" />
  Itch.io game page
</a>
<br> -->
<a href="https://youtu.be/4gq_DRNFZq4">
  <img src="https://cdn.simpleicons.org/youtube/FF0000" alt="YouTube" width="24" height="24" valign="middle" />
  YouTube gameplay preview video
</a>

---

## Gameplay Preview (mobile)

![Gameplay preview](./docs/Mobile_Preview.gif)

| Main Menu | Tutorial |
| :---: | :---: |
| ![Screenshot 1](./docs/Main_Menu.png) | ![Screenshot 2](./docs/Tutorial.png) | ![Screenshot 3](./docs/create_lobby_menu.png) |

| Level Image 1 | Level Image 2 | Level Image 3 |
| :---: | :---: | :---: |
| ![Screenshot 4](./docs/Image_1.png) | ![Screenshot 5](./docs/Image_2.png) | ![Screenshot 6](./docs/Image_3.png) |

---

## Key game features

- Mobile VR with Cardboard XR plugin.
- Find the code to complete the level.
- The HUD follows the player around his waist area.
- Player interacts with HUD and objects by glazing.
- Settings for the HUD height, glaze time activation and HUD activation.
- Two types of movement:
    - Teleportation to a desired position.
    - Predefined path (riding a minecart).

---

## Technical focus

- **Main project focus:** Project was implemented as part of the subject "Sistemi Virtuelne Realnosti" (Virtual Reality Systems) where the task was to create an application for Mobile VR using Unity Game Engine with Cardboard XR plugin.
- **Structure:**
    - **Controllers:** Classes in charge of managing multiple objects.
        - `HUD Controller` - controls HUD buttons.
        - `Light Controller` - controls light sources within the level.
        - `Railway Controller` - controls minecart riding.
        - `Dark Bottles Controller` - manages dark (red) bottles that are visible only in the dark.
        - `Light Bottles Controller` -  controls light (blue) bottles that are visible only in the light.
        - `Floor Controller` - controls layer of the floor object and the visibility of markers. 
        - `Place Object Controller` - controls the position at which the held object is placed.
        - `Exit Code Controller` - generates random 5 digit code.
        - `Settings Controller` - controls game settings (HUD height, HUD activation angle, glaze time duration).
        - `Level Controller` - controls when to call fade in/out effect.
        - `FadeInOutController` - controls fade in/out effects.
    - **Interactable:** - Abstract class that holds logic for interacting with HUD buttons and pickable objects.
    - **AudioManager:** Static singleton class that manages game audio.
- **Encountered difficulties:** This game is the first project created using the Unity Game Engine. The biggest challenge was getting familiar with the engine itself.
---

## Assets
- **2D Sprites:**
    - [Figma](https://www.figma.com/)
- **Models:** 
    -   [Low Poly Forest Survival Starter Pack Lite](https://assetstore.unity.com/packages/3d/props/low-poly-forest-survival-starter-pack-lite-334794),  
    - [Rpg Poly Pack Lite](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410#description),
    - [Polygon City Pack Environment and Interior Free](https://assetstore.unity.com/packages/3d/polygon-city-pack-environment-and-interior-free-101685 )
    - [Low Poly Atmospheric Locations Pack](https://assetstore.unity.com/packages/3d/environments/landscapes/low-poly-atmospheric-locations-pack-278928)
    - [True Track System Spline Merger](https://assetstore.unity.com/packages/tools/utilities/true-track-system-spline-merger-320964#content)
    - [Low Poly Simple Medieval Props](https://assetstore.unity.com/packages/3d/props/low-poly-simple-medieval-props-258397)
- **Audio:**
    - [Celtic Medieval Music](https://pixabay.com/music/celtic-medieval-music-593694) - Background Music
    - [Minecart Sound](https://pixabay.com/sound-effects/film-special-effects-orecart-move-1-100470)
    - [Sound effects](https://www.bfxr.net/) - Bfxr
