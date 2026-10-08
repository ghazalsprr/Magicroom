# ✨ Magic Room: Tangram Edition 🧩

An embodied, room-scale Tangram game for attention, planning, and spatial reasoning — built for the **Magic Room** environment.

🎥 **Project introduction video:**  
👉 https://youtu.be/_81DZwDntUg?si=RBXkI99-Qoz_kLeT

---

## 🌟 What Is This Project?

**Magic Room: Tangram Edition** is a Unity-based, projection-driven Tangram game designed for children aged **6–8**, with a particular focus on supporting **attention regulation, planning, and spatial reasoning** in children with ADHD.

Instead of sitting at a screen, children interact using their **whole body**:

- 🧍 Standing on Tangram pieces to select them  
- ✋ Using hand gestures to rotate and flip shapes  
- 🚶 Moving in physical space to place pieces correctly  

The game is played inside a **Magic Room**: a smart, immersive environment that combines **floor and wall projection**, body tracking, and multisensory feedback.

This project was developed as an **academic prototype** within an Advanced User Interface / HCI context.

---

## 🧠 Research & Design Foundations

The interaction design is grounded in:

- **Embodied and spatial interaction**
- The **PASS cognitive model**  
  *(Planning – Attention – Simultaneous – Successive processing)*
- Mediated learning (therapist-in-the-loop)
- Careful control of sensory load to avoid overstimulation

Tangram puzzles are embedded in **story-driven scenarios** (e.g. *Magic Forest*, *Cat Explorer*, *Sleeping Princess*) to maintain engagement and motivation.

---

## 🧩 What the Game Does

The system uses a **clear spatial division of interaction**:

### 🟦 Floor Projection
- Displays Tangram pieces  
- Used for **selection via dwell-time** (standing still on a piece)

### 🟩 Wall Projection
- Displays target silhouettes  
- Shows rotation / flip controls  
- Provides narrative context and feedback  

### 🔄 Core Interaction Flow

1. A Tangram silhouette appears on the wall  
2. Pieces are projected onto the floor  
3. The child selects a piece by standing on it  
4. Orientation is adjusted using hand gestures  
5. The piece is grabbed and moved using body movement  
6. Correct placement snaps into position with audio-visual feedback  
7. The game progresses within a narrative scenario  

---

## 🧱 Relationship to Magic Room Manager (Important!)

⚠️ **This repository is NOT the Magic Room Manager.**

- **Magic Room Manager** handles:
  - room calibration
  - projection mapping
  - sensing & body-tracking infrastructure

- **Magic Room: Tangram Edition** is a **game module built on top of the Magic Room ecosystem**

👉 Think of it like this:

> 🏗️ *Magic Room Manager = the interactive space*  
> 🎮 *Tangram Edition = the game that lives inside it*

---

## 🛠️ Technical Overview

- 🎮 Engine: **Unity**
- 💻 Language: **C#**
- 🧩 Architecture: Unity component-based design
- 🤸 Interaction: gesture-based & body-based (via Magic Room sensing layer)

### Main Functional Modules
- Tangram puzzle management  
- Interaction & manipulation logic  
- Visual feedback & animations  
- Audio feedback & narration triggers  
- Scene & game-state management  

Each Tangram piece is a Unity `GameObject` with attached scripts controlling:
selection, transformation, movement, and placement validation.

---

## 📂 Repository Contents

This repository contains the **full Unity project** of the game:

| Path | Contents |
|---|---|
| `Assets/Scripts/` | Gameplay logic: Tangram pieces, dwell-time selection, rotation/flip, snapping, puzzle completion, rewards |
| `Assets/Scripts/MagiKRoomScripts/` | Integration layer with the Magic Room devices (lights, smart toys, text-to-speech, Kinect, LiDAR, tablet) |
| `Assets/Scenes/` | Intro, menu, game scene (room) and tablet scene (therapist control) |
| `Assets/Sprites`, `Audio`, `Models` | Visual assets, narration and sound feedback, 3D models |
| `Assets/StreamingAssets/` | Room configurations and reward media |
| [`documentation.pdf`](documentation.pdf) | Full project report (requirements, state of the art, UX design, implementation, evaluation) |

Build outputs, Unity caches (`Library/`, `Temp/`), user settings and crash logs are excluded via `.gitignore`.

---

## 🚀 How to Run

1. Install **Unity 6000.2.11f1** (Unity 6) via Unity Hub
2. Clone this repository and open the folder in Unity Hub
3. Open `Assets/Scenes/Init 1.unity` (the first scene in the build settings) and press **Play**

Inside the editor, the Magic Room integration scripts can simulate player movement and the therapist tablet, so the game logic can be explored on a normal computer.
To play it as intended, you need a real **Magic Room environment** (floor + wall projection, body tracking) with the **Magic Room Manager** framework, which is not included here.

---

## 🎥 Gameplay Video

[![Magic Room Gameplay](https://img.youtube.com/vi/GdXRwATgJOQ/0.jpg)](https://youtu.be/GdXRwATgJOQ)

This gameplay video shows real in-room interaction with the Magic Room system, including
gesture-based control, spatial Tangram manipulation, and embodied gameplay.

---

## 📌 Project Status

This is an **academic prototype**, evaluated through a system-level demonstration in a controlled laboratory environment.
It is not a commercial product.
For more details, see the [project report](documentation.pdf).

---

## 👩‍💻 Authors

| | Ghazal Sepehrirad | Hedieh Raeisi |
|---|---|---|
| Initial data preparation | Responsible | Responsible |
| Design and UX | **Responsible** | Contributor |
| Documentation and media | **Responsible** | Contributor |
| Unity implementation | Contributor | **Responsible** |
| System testing | Contributor | **Responsible** |

🎓 Supervised by **Prof. Franca Garzotto** — Politecnico di Milano
