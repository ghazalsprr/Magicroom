# 🏠 Magic Room Simulator

A **Unity** simulator of the *Magic Room*, a multisensory smart room with connected lights, smart plugs, interactive smart toys and text-to-speech. It lets interactive applications be developed and tested on a laptop, without the physical room and its hardware.

The simulator recreates the room in 3D and exposes the same kind of **local HTTP services** that the real devices offer, so external apps can send commands to it as if they were talking to the real room. It also includes an interactive **floor Tangram game** played by moving around the room.

---

## Features

### 💡 Smart devices over HTTP
Each device family runs its own HTTP listener inside Unity, reachable on `localhost` and on the machine's local IP:

| Service | Port | What it simulates |
|---|---|---|
| Smart lights | `7070` | Fixed and portable lights with colour and intensity |
| Smart plugs | `7071` | Plugs that switch room appliances (e.g. a bubble machine) on and off |
| Text-to-speech | `7073` | Spoken sentences with several Italian and English voices |
| Smart toys | `7081` | Interactive objects with LEDs, RFID tags, touch events and lighting effects (fade, rainbow…) |

Smart-toy definitions are loaded from JSON configuration files, and the toys can push **events** and **state streams** back to a registered client address.

### 🧩 Floor Tangram game
- Tangram pieces are placed on the floor of the room
- When the player stands on a piece for a few seconds, the matching piece appears on screen
- Pieces can be dragged, rotated (`Q` / `E`) and snapped into place to complete the shape

### 🎮 Interactive control
- Move around the room with `W` `A` `S` `D` / arrow keys and `Page Up` / `Page Down`
- Select any device to open a control panel: change light colour and intensity, toggle plugs, send RFID tags or touch events to toys
- Choose the room configuration from the start menu, exit back to the menu from the simulation, and quit with `Esc`

## Architecture

```
External app ──HTTP──►  Unity simulator
                        ├── LightManagement      :7070 ──► LightController ──► 3D lights
                        ├── SmartPlugManagement  :7071 ──► SmartPlugCommander ──► appliances
                        ├── TextToSpeechManagement :7073 ──► audio playback
                        └── SmartToyManagement   :7081 ──► SmartObjectController ──► toy effects
                                                                   │
                                          events / state streams ◄─┘ (sent back to the app)
```

## Getting started

1. Install **Unity 6000.2.10f1** (Unity 6) via Unity Hub
2. Clone this repository and open the folder in Unity Hub
3. Open `Assets/Scenes/Menu.unity` and press **Play**
4. Pick a room from the menu and start the simulation
5. Send HTTP requests to the ports above from your own application

## Project structure

```
Assets/
├── Scripts/        # device managers, controllers, UI panels, Tangram game logic
├── Scenes/         # init, Menu and the main room scene
├── Prefab/         # lights and Tangram pieces
├── Resources/      # toy configurations, animations and TTS audio
└── Models/         # 3D models and materials
```

## Tech stack

`Unity 6` · `C#` · `Newtonsoft.Json` · `HttpListener` · `Unity UI`
