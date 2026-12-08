# 🏡 Jaat Resident

A fun first-person Unity project: walk around a smart Haryanvi house, flip the lights, ride the lift, open the garage full of cars, and blast **"Jaatta Ka Chhora"** from your Jaat phone.

## ✨ Features

- **First-person controller** – walk, sprint, jump, mouse look.
- **Smart room lighting** – wall switches toggle each room's lights and bulbs; a status panel shows which lights are on.
- **Working lift** – call it, ride between floors, shaft doors open and close on their own.
- **Garage roller shutter** – press the button and the slats roll up into the drum, with motor and end-stop sounds.
- **Garage full of rides** – Tractor, BMW M4, G-Wagon, Jesko, Bullet and Hero bikes.
- **Doors** – open/close with E.
- **Study PC music player** – plays the song on two synced desk speakers and shows play/pause on the monitor.
- **Jaat Phone** – press P to slide up an on-screen phone with a music app (play, pause, seek).

## 🎮 Controls

| Key | Action |
|-----|--------|
| W A S D | Move |
| Shift | Sprint |
| Mouse | Look around |
| Space | Jump |
| E | Use switch / door / lift / PC / garage button |
| P | Jaat phone (music) |
| Esc | Free the mouse |

## 🚀 Getting Started

1. Install [Unity Hub](https://unity.com/download) and **Unity 6000.6.9f1**
   (Mac: Apple Silicon for M1–M4, Intel for older Macs).
2. Clone this repo, then Unity Hub → **Add → Add project from disk** → select the `JaatResident` folder.
   The first open takes 5–15 minutes while Unity imports everything.
3. Open `Assets/Scenes/SmartHouseLighting.unity`, press **Play**, and click the Game view.

## 📁 Project Layout

```
Assets/
├── Scenes/SmartHouseLighting.unity   # main scene
├── SmartHouse/
│   ├── Scripts/    # player, doors, lights, lift, shutter, phone, music
│   ├── Vehicles/   # tractor, cars, bikes
│   ├── Audio/      # song + shutter sounds
│   └── Materials, Meshes, Textures
└── SourceFiles/    # Unity starter assets (third-person controller, input)
```

## 🛠️ Built With

- Unity 6 (6000.6.9f1)
- C#
- Unity Input System, TextMesh Pro
