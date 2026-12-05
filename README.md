# Feline Fate

A 2D Western-themed cat card duel game built with **Unity 2021.3.19f1**.

Outsmart rival cats across three levels by playing cards onto the shared board, triggering shots when matching cards are already on the field, and managing your deck before it runs out.

---

## Gameplay & Rules

- **Turn-Based Card Duel**: Each match begins with a coin flip deciding whether the player or AI acts first.
- **Place or Shoot (Discard)**:
  - Dragging a card onto the board **when that card is not yet on the board** places it onto the field and ends your turn.
  - Dragging a card onto the board **when that card is already on the board** fires a shot, discarding it to deal **1 damage** to the opponent and letting you play again.
  - **3-Discard Heal**: Discarding **3 cards** in a single turn heals **1 heart** and passes the turn to the opponent.
- **Win / Loss Conditions**:
  - Reduce the opponent's health to **0** to win the match and advance to the next stage.
  - If the shared deck runs out of cards, the player with more remaining health wins.

---

## Controls

| Input | Action |
| :--- | :--- |
| **Mouse Hover** | Inspect card artwork |
| **Left Click + Drag** | Drag a card onto the board to place or discard |
| **`R`** | Restart the current match |

---

## Features

- **3 Progressive Levels** (`1`, `2`, `3`) with distinct AI difficulty tuning.
- **Narrative Flow**: Main Menu → Backstory → 3 Duel Stages → Credits.
- **Main Menu & Options**: Resolution selector, fullscreen toggle, and master volume control via Unity `AudioMixer`.
- **Smooth Card Animations**: Projectile and UI tweening powered by **DOTween**.
- **Heart-Based Health System**: Dynamic heart container HUD for both player and AI.

---

## Tech Stack & Packages

- **Engine**: Unity `2021.3.19f1`
- **UI**: Unity UI (`com.unity.ugui`), TextMeshPro (`com.unity.textmeshpro` 3.0.6)
- **Animation**: DOTween (Demigiant)
- **2D**: Unity 2D Feature (`com.unity.feature.2d` 1.0.0)

---

## Project Structure

```text
Assets/
├── Cards/                  # ScriptableObject card definitions (1.asset – 9.asset)
├── HealthHeartSystem/      # Heart HUD controller and prefabs
├── MenuStuff/              # Main menu and options menu scripts & prefabs
├── Plugins/Demigiant/      # DOTween plugin modules
├── prefabs/                # Card, PlayerCard, and CardProjectile prefabs
├── Scenes/                 # mainmenu, BackStoryScene, 1, 2, 3, Credits
└── scripts/                # Core gameplay scripts (PlayManager, Board, CardLogic, AudioManager, etc.)
```

---

## Getting Started

### Prerequisites

- **Unity Hub** with **Unity `2021.3.19f1`** installed.

### Running Locally

1. Clone the repository:
   ```bash
   git clone https://github.com/alpisala02/Feline_Fate.git
   ```
2. Open **Unity Hub**, click **Add**, and select the cloned `Feline_Fate` folder.
3. Open the project in Unity `2021.3.19f1`.
4. Open `Assets/Scenes/mainmenu.unity` and press **Play** in the Unity Editor.

---

## Scene Build Order

1. `Assets/Scenes/mainmenu.unity`
2. `Assets/Scenes/BackStoryScene.unity`
3. `Assets/Scenes/1.unity`
4. `Assets/Scenes/2.unity`
5. `Assets/Scenes/3.unity`
6. `Assets/Scenes/Credits.unity`
