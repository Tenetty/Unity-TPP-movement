# 🎮 Unity TPP Character Controller (State Machine)

A simple **third-person movement system** built in Unity using a **state machine**.  
This project includes basic player controls and a simple enemy damage system.

---

## ✨ Features
- Player States:
  - Idle
  - Walk
  - Run
  - Jump
  - Attack
- Enemy:
  - Basic damage script

---

## 🛠️ Tech Stack
- Unity (2021/2022+ recommended)
- C# Scripts
- State Machine pattern

---

## 📂 Project Structure
```

/Assets
├── Scripts
│   ├── Player
│   │   ├── StateMachine.cs
│   │   ├── PlayerIdleState.cs
│   │   ├── PlayerWalkState.cs
│   │   ├── PlayerRunState.cs
│   │   ├── PlayerJumpState.cs
│   │   └── PlayerAttackState.cs
│   └── Enemy
│       └── EnemyDamage.cs
└── Prefabs / Animations (if any)

````

---

## 🚀 Getting Started
1. Clone this repository:
   ```bash
   git clone https://github.com/your-username/your-repo-name.git
    ```

2. Open the project in **Unity Hub**.
3. Load the demo scene and hit **Play**.

---

## 🎮 Controls

* **WASD** → Move
* **Shift** → Run
* **Space** → Jump
* **Left Mouse Button** → Attack

---

## 📌 Notes

* This is a **basic prototype** for learning purposes.
* You can extend it with more states (dodge, crouch, roll, etc.).

---

## 🤝 Contributing

Feel free to fork the repo and improve on it.


```
