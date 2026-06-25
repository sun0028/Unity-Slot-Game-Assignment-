# Unity Slot Game Assignment

## 🎮 Playable Demo
The WebGL build is located in the `/Builds` folder.

## ✨ Features Implemented
-  **Winning Logic:** RNG-based system that detects matching symbols across all three reels.
- **Smooth Reel Animations:** Custom C# looping logic with a "Snap-to-Grid" feature for a mechanical feel.
-  **Interactive Handle:** Lever pull animation using Sprite Swapping (slot-machine2 to slot-machine3).
-  **Jackpot Glow:** A visual feedback system where the Jackpot header flickers yellow upon winning.
-  **Clean UI:** Implemented `RectMask2D` to ensure symbols are only visible within the machine window.

## 🛠️ Technical Details
- **Engine:** Unity 6
- **Scripting:** C# (VS Code)
- **Architecture:** Decoupled logic using a Controller-Reel pattern.