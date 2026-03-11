# Unity Card Match Game Prototype

## 🎯 Project Purpose

This project is a **functional prototype of a card-match memory game** developed in Unity 2021 LTS.  
The purpose is to showcase gameplay implementation skills, including **smooth animations, scoring, saving/loading, and sound effects**, built entirely from scratch.

This project demonstrates:

- Writing clean, modular code.
- Implementing gameplay systems without relying on prebuilt frameworks.
- Handling UI, animation, and user interaction efficiently.
- Optimizing a small-scale game for desktop and mobile.

---

## 🕹 Gameplay Overview

- Flip cards to find matching pairs.  
- Supports multiple grid sizes depending on difficulty:  
  - Easy: 4x2  
  - EasyMedium: 3x4  
  - Medium: 4x4  
  - MediumHard: 6x5  
  - Hard: 6x6  
- All cards are scaled to fit the container automatically.  
- Matches are tracked with a **scoring system**.  
- Game progress can be saved and resumed.  
- Includes **sound effects** for flip, match, mismatch, and game completion.  
- Game ends when all pairs are matched, showing a **Win Panel** with stats.  

---

## ⚙ Features

1. **Card System**
   - Cards are instantiated dynamically based on difficulty.  
   - Supports smooth flip animations.  
   - Matching and mismatching handled in real-time.  
   - Multiple card selections allowed during ongoing animations.

2. **Grid System**
   - Auto-generates cards and pairs.  
   - Dynamically resizes based on grid layout and screen size.  

3. **Save/Load**
   - Player progress, flipped cards, matched cards, timer, and turns are persisted via `PlayerPrefs`.  
   - Resume game functionality restores previous state.

4. **Bottom Bar**
   - Displays timer, turns, and matched pairs.  
   - Timer automatically updates and stops on game completion.

5. **UI Panels**
   - Difficulty selection, gameplay, and win panels.  
   - Smooth fade transitions between panels.

6. **Sound Effects**
   - Flip, match, mismatch, and level finish sounds are integrated.  

---

## 🧩 Assets Used

- **UI Artwork Only**: All visual elements are sourced from the **Unity Asset Store**.  
  - **Asset Pack**: [2D Mobile Game UI Kit](https://assetstore.unity.com/packages/2d/gui/2d-mobile-game-ui-kit-355774)  
  - Includes buttons, panels, and UI icons.  
  - **No gameplay code or logic** is used from the asset pack — all game systems are implemented from scratch.  

---

## 💾 Technical Details

- Developed in **Unity 2021 LTS**.  
- Written in **C#**, using only Unity’s built-in components.  
- Supports desktop and mobile platforms (Android/iOS).  
- Uses **singleton patterns** for manager classes like `GameManager` and `AudioManager`.  
- Smooth card animations handled using **Coroutines**.  
- Grid system automatically scales for different resolutions.  

---

## 🎵 Sound Effects

- Card Flip  
- Match  
- Mismatch  
- Level Completion  

*All audio is integrated via a single AudioManager for consistency.*

---

## 🔧 How to Run

1. Open the project in **Unity 2021 LTS**.  
2. Open the scene `SampleScene` (or equivalent main game scene).  
3. Press **Play** in the Unity Editor.  
4. Select a difficulty and start matching cards.  
5. Flip cards and try to match all pairs.  
6. After winning, the **Win Panel** shows game stats: Time, Turns, Matches.