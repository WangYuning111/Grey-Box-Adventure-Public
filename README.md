# Grey Box Adventure

*A first-person 3D exploration game built with Unity — customize your character, explore an interactive world, and discover surprises around every corner.*

---

## 1. Project Overview

**Grey Box Adventure** is a first-person 3D exploration game developed in Unity, created as a course project to demonstrate the practical application of Unity knowledge. Players can customize their character's appearance, then freely explore an interactive environment filled with clickable objects and draggable doors. Designed for casual players and anyone who enjoys light exploration and sandbox-style interaction.

---

## 2. Preview

| Main Menu | Character Customization |
|---|---|
| ![Main Menu](screenshot_menu.jpg) | ![Character Customization](screenshot_customization.jpg) |
| *The main menu with Play, Settings, Credits, and Quit options.* | *Adjust character scale and preview the model before entering the game.* |

| Game Exploration | Interactive Doors |
|---|---|
| ![Game Scene](screenshot_game.jpg) | ![Door Interaction](screenshot_door.jpg) |
| *First-person exploration in the 3D game world.* | *Drag doors open or closed with the mouse for intuitive interaction.* |

| Interactive Objects | Pause Menu |
|---|---|
| ![Interactive Cube](1.jpg) | ![Pause Menu](pause.jpg) |
| *Click objects to trigger visual feedback — hover glow, scale-up, and rotation.* | *Press ESC or P to pause, resume, or return to the main menu.* |

---

## 3. Core Features

- **Character Customization** — Adjust your character's body size via a slider and preview the result in real-time before entering the game.
- **First-Person Exploration** — Walk, look around, and jump freely in a 3D environment with full WASD + mouse control.
- **Interactive Objects** — Click on objects in the world to see visual feedback (hover glow, scale-up, rotation animation).
- **Draggable Doors** — Drag doors open or closed with the mouse; smooth rotation animation with snap-to-state and audio support.
- **Pause System** — Pause the game anytime with ESC or P, resume or return to the main menu.
- **Main Menu** — Complete menu flow with Play, Settings, Credits, and Quit options.

---

## 4. Quick Start

### Environment Requirements

- **Unity** 2022.3.62f3c1 or later
- **Operating System**: Windows / macOS / Linux
- **.NET / C#** (included with Unity)

### Steps

```bash
# 1. Clone the repository
git clone https://github.com/your-username/Grey-Box-Adventure-Public.git
cd Grey-Box-Adventure-Public

# 2. Open the project in Unity Hub
#    Add the project folder, then open it with Unity 2022.3.62f3c1+

# 3. Open the MenuScene and press Play
#    Assets/Scenes/MenuScene.unity
```

> **Note**: Make sure all scenes are registered in **File → Build Settings → Scenes in Build** (MenuScene, CharacterScene, GameScene).

---

## 5. Usage Guide

### Typical Game Flow

1. **Main Menu** → Click "Play" to enter character customization.
2. **Character Customization** → Adjust the scale slider (0.5x – 2.0x), use left/right buttons to reposition the preview model, then click "Confirm" to start the game.
3. **Game Scene** → Explore the world! Use WASD to move, mouse to look around, Space to jump. Click objects to interact, drag doors to open them.
4. **Pause** → Press ESC or P to pause, resume, or return to the menu.

### Controls

| Input | Action |
|---|---|
| W / A / S / D | Move |
| Mouse | Look around |
| Space | Jump |
| Left Click | Interact with objects / drag doors |
| ESC / P | Pause / Resume |

---

## 6. Technical Architecture & Design

### Architecture Diagram

```
┌──────────────┐    ┌───────────────────┐    ┌──────────────┐
│  MenuScene   │───▶│  CharacterScene   │───▶│  GameScene   │
│  (Main Menu) │    │  (Customization)  │    │  (Gameplay)  │
└──────────────┘    └───────────────────┘    └──────────────┘
       │                     │                      │
       ▼                     ▼                      ▼
  UIManager          CharacterCustomization    PlayerController
  SceneLoader         SceneLoader              GameUIManager
                                                InteractableObject
                                                DraggableDoor
```

### Module Breakdown

| Layer | Module | Responsibility |
|---|---|---|
| **UI Layer** | `UIManager` | Main menu panel switching (Menu / Settings / Credits) |
| | `GameUIManager` | In-game HUD, pause menu, instructions display |
| | `ButtonTest` / `UIButtonValidator` | Debugging and automated UI validation tools |
| **Scene Layer** | `SceneLoader` | Centralized scene navigation with static helper methods |
| **Gameplay Layer** | `PlayerController` | First-person movement, mouse look, jump, customization application |
| | `CharacterCustomization` | Preview model spawning, scale adjustment, data persistence via PlayerPrefs |
| | `InteractableObject` | Clickable objects with hover/click/rotate behaviors |
| | `DraggableDoor` | Mouse-drag door rotation with smooth animation and audio |
| **Debug Layer** | `CollisionDebug` | Runtime collision and trigger event logging |
| | `SimplePlayer` | Simplified player controller for quick testing |

### Key Design Decisions

- **PlayerPrefs for persistence** — Customization data (scale) is saved via `PlayerPrefs` and also carried through static fields, ensuring it survives game restarts without needing a save file system.
- **Static customization data** — `CharacterCustomization` exposes `SelectedColor`, `SelectedScale`, and `HasCustomization` as static properties, allowing `PlayerController` to apply them without a direct reference.
- **EventTrigger for hold-to-move** — The character preview movement buttons use `EventTrigger` with PointerDown/PointerUp/PointerExit to support continuous movement while held, rather than single-click step movement.
- **Smooth transitions** — All interactive objects use `Mathf.MoveTowards` and `Vector3.Lerp` for smooth animation rather than instant state changes, providing a polished feel.

---

## 7. Core Modules In-Depth

### 7.1 Character Customization System

**File**: `Assets/Scripts/CharacterCustomization.cs`

This module handles the entire pre-game customization flow:

1. **Model Spawning** — Instantiates the `PlayerPreview` prefab at the spawn point, removes conflicting components (Rigidbody, PlayerController) to prevent interference.
2. **Scale Adjustment** — A UI Slider (0.5x – 2.0x) drives real-time scale changes on the preview model.
3. **Position Movement** — Left/Right buttons use Unity's `EventTrigger` system to detect continuous press, moving the preview model horizontally within a clamped range.
4. **Data Persistence** — On confirmation, scale data is saved to both `PlayerPrefs` and static fields for cross-scene access.

```csharp
// Key: Static fields carry customization data across scenes
public static Color SelectedColor { get; private set; } = Color.white;
public static float SelectedScale { get; private set; } = 1f;
public static bool HasCustomization { get; private set; } = false;

// PlayerController applies it on Start()
void ApplyCustomization()
{
    if (CharacterCustomization.HasCustomization)
    {
        transform.localScale = Vector3.one * CharacterCustomization.SelectedScale;
        // Apply color to all renderers...
    }
}
```

### 7.2 Draggable Door System

**File**: `Assets/Scripts/DraggableDoor.cs`

This module implements a physically intuitive door interaction:

1. **Hover Feedback** — On mouse enter, the door changes color and slightly scales up, providing clear visual affordance.
2. **Drag Mechanics** — `OnMouseDrag()` reads horizontal mouse delta (`Input.GetAxis("Mouse X")`) and maps it to the door's Y-axis rotation, clamped between `closeAngle` and `openAngle`.
3. **Snap-to-State** — On mouse release, the door snaps to the nearest state (open/closed) based on whether the current angle exceeds the midpoint.
4. **Smooth Animation** — Even when toggled via click, the door uses `Mathf.MoveTowards` for smooth rotation, and plays an audio clip on state change.

```csharp
void OnMouseDrag()
{
    float dragDelta = Input.GetAxis("Mouse X");
    if (Mathf.Abs(dragDelta) > 0.1f)
    {
        currentAngle += dragDelta * rotationSpeed * 0.1f;
        currentAngle = Mathf.Clamp(currentAngle, closeAngle, openAngle);
        isOpen = currentAngle > (openAngle + closeAngle) / 2f;
    }
}
```

### 7.3 Interactive Object System

**File**: `Assets/Scripts/InteractableObject.cs`

A reusable component for any clickable world object:

- **Hover**: Changes color to `hoverColor` and smoothly scales up with `Vector3.Lerp`.
- **Click**: Toggles between original and `clickedColor`, and optionally starts/stops Y-axis rotation.
- **Validation**: `OnValidate()` enforces reasonable parameter ranges at edit time.

---

## 8. Development Challenges

### Challenge 1: Cross-Scene Data Transfer for Customization

**Problem**: The character customization happens in `CharacterScene`, but the customized data needs to be applied to the player in `GameScene`. Unity's default scene loading destroys all previous scene objects.

**Attempts**:
1. *DontDestroyOnLoad* — Would require a persistent manager GameObject, overkill for a small amount of data.
2. *ScriptableObject* — Clean but adds complexity for just two float values.

**Final Solution**: Combined static fields + `PlayerPrefs`:
- Static fields on `CharacterCustomization` carry data immediately across scenes.
- `PlayerPrefs` provides persistence if the game is restarted.
- `PlayerController.ApplyCustomization()` checks both sources on `Start()`.

### Challenge 2: Hold-to-Move Button Behavior

**Problem**: The character preview movement buttons need to move the model continuously while held down, not just on each click. Unity's built-in `Button.onClick` only fires on release.

**Attempts**:
1. *Coroutine while loop* — Required manual tracking of button state, prone to edge cases.
2. *IPointerDownHandler/IPointerUpHandler interfaces* — Wordy and requires separate handling.

**Final Solution**: Used Unity's `EventTrigger` component with three event types:
- `PointerDown` → sets `isMovingLeft` or `isMovingRight` to `true`
- `PointerUp` and `PointerExit` → sets to `false`
- `Update()` reads the bool flags and applies movement each frame

This provides responsive, continuous movement with clean edge-case handling (e.g., if the mouse leaves the button while pressed).

---

## 9. Project Structure

```
Grey-Box-Adventure-Public/
├── Assets/
│   ├── Materials/                 # Game materials (ground, rock, tree, door, player)
│   ├── Prefabs/
│   │   └── PlayerPreview.prefab   # Player model for customization preview
│   ├── Scenes/
│   │   ├── MenuScene.unity        # Main menu scene
│   │   ├── CharacterScene.unity   # Character customization scene
│   │   └── GameScene.unity        # Main gameplay scene
│   ├── Scripts/
│   │   ├── PlayerController.cs    # First-person controller (movement, look, jump)
│   │   ├── CharacterCustomization.cs # Customization UI and logic
│   │   ├── InteractableObject.cs  # Clickable world objects
│   │   ├── DraggableDoor.cs       # Drag-to-open door system
│   │   ├── UIManager.cs           # Main menu UI
│   │   ├── GameUIManager.cs       # In-game HUD and pause menu
│   │   ├── SceneLoader.cs         # Scene navigation helper
│   │   ├── SimplePlayer.cs        # Simplified player (testing)
│   │   ├── CollisionDebug.cs      # Debug collision logging
│   │   ├── ButtonTest.cs          # Button click debugging
│   │   └── UIButtonValidator.cs   # Automated UI validation tool
│   └── TextMesh Pro/              # Text rendering package
├── Packages/
│   └── manifest.json              # Package dependencies
├── ProjectSettings/               # Unity project settings
└── README.md
```

---

## 10. Technology Stack

| Category | Technology |
|---|---|
| **Game Engine** | Unity 2022.3.62f3c1 |
| **Language** | C# |
| **UI System** | Unity uGUI + TextMesh Pro 3.0.7 |
| **Level Design** | ProBuilder 5.2.4 |
| **Animation** | Unity Timeline 1.7.7 |
| **Scripting** | Unity Visual Scripting 1.9.4 |

---

## 11. License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.

---

## 12. Background

Developed as a course project, serving as a simple hands-on application of Unity knowledge acquired through coursework.

---

## Credits

**Producer & Developer**: Wang Yuning (王昱宁)

---

<br>
<br>
<br>

---

# Grey Box Adventure（灰盒探险）

*一款基于 Unity 的第一人称 3D 探索游戏 — 自定义角色、探索可交互世界、发现每个角落的惊喜。*

---

## 1. 项目概述

**Grey Box Adventure** 是一款使用 Unity 开发的第一人称 3D 探索游戏，作为课程设计项目，展示了 Unity 知识学习后的简单应用。玩家可以自定义角色外观，然后自由探索一个充满可点击物体和可拖拽门的交互式环境。适合休闲玩家和喜欢轻度探索与沙盒式互动的任何人。

---

## 2. 效果预览

| 主菜单 | 角色自定义 |
|---|---|
| ![主菜单](screenshot_menu.jpg) | ![角色自定义](screenshot_customization.jpg) |
| *主菜单界面，包含 Play、Settings、Credits 和 Quit 选项。* | *在进入游戏前调整角色体型并预览模型。* |

| 游戏场景探索 | 交互式门 |
|---|---|
| ![游戏场景](screenshot_game.jpg) | ![门交互](screenshot_door.jpg) |
| *在 3D 游戏世界中进行第一人称探索。* | *用鼠标拖拽开关门，享受直观的交互体验。* |

| 交互式物体 | 暂停菜单 |
|---|---|
| ![交互方块](1.jpg) | ![暂停菜单](pause.jpg) |
| *点击物体触发视觉反馈 — 悬停发光、放大和旋转动画。* | *按 ESC 或 P 暂停游戏，可恢复或返回主菜单。* |

---

## 3. 核心功能

- **角色自定义** — 通过滑块调整角色体型大小，实时预览效果后再进入游戏。
- **第一人称探索** — 在 3D 环境中自由行走、环顾四周和跳跃，支持完整的 WASD + 鼠标操作。
- **交互式物体** — 点击世界中的物体可看到视觉反馈（悬停发光、放大、旋转动画）。
- **可拖拽门** — 用鼠标拖拽开关门；平滑旋转动画，松手自动吸附到最近状态，并支持音效。
- **暂停系统** — 随时按 ESC 或 P 暂停游戏，可恢复或返回主菜单。
- **主菜单** — 完整的菜单流程，包含 Play、Settings、Credits 和 Quit 选项。

---

## 4. 快速开始

### 环境要求

- **Unity** 2022.3.62f3c1 或更高版本
- **操作系统**：Windows / macOS / Linux
- **.NET / C#**（Unity 自带）

### 步骤

```bash
# 1. 克隆仓库
git clone https://github.com/your-username/Grey-Box-Adventure-Public.git
cd Grey-Box-Adventure-Public

# 2. 在 Unity Hub 中打开项目
#    添加项目文件夹，使用 Unity 2022.3.62f3c1+ 打开

# 3. 打开 MenuScene 并点击 Play
#    Assets/Scenes/MenuScene.unity
```

> **注意**：确保所有场景已在 **File → Build Settings → Scenes in Build** 中注册（MenuScene、CharacterScene、GameScene）。

---

## 5. 使用说明

### 典型游戏流程

1. **主菜单** → 点击 "Play" 进入角色自定义。
2. **角色自定义** → 调整缩放滑块（0.5x – 2.0x），使用左右按钮移动预览模型位置，点击 "Confirm" 开始游戏。
3. **游戏场景** → 探索世界！WASD 移动，鼠标环顾，空格跳跃。点击物体交互，拖拽门打开。
4. **暂停** → 按 ESC 或 P 暂停，可恢复或返回菜单。

### 操作说明

| 输入 | 动作 |
|---|---|
| W / A / S / D | 移动 |
| 鼠标 | 环顾四周 |
| 空格 | 跳跃 |
| 鼠标左键 | 与物体交互 / 拖拽门 |
| ESC / P | 暂停 / 恢复 |

---

## 6. 技术架构与设计

### 架构图

```
┌──────────────┐    ┌───────────────────┐    ┌──────────────┐
│  MenuScene   │───▶│  CharacterScene   │───▶│  GameScene   │
│  (主菜单)     │    │  (角色自定义)      │    │  (游戏玩法)   │
└──────────────┘    └───────────────────┘    └──────────────┘
       │                     │                      │
       ▼                     ▼                      ▼
  UIManager          CharacterCustomization    PlayerController
  SceneLoader         SceneLoader              GameUIManager
                                                InteractableObject
                                                DraggableDoor
```

### 模块划分

| 层级 | 模块 | 职责 |
|---|---|---|
| **UI 层** | `UIManager` | 主菜单面板切换（菜单 / 设置 / 制作人员） |
| | `GameUIManager` | 游戏内 HUD、暂停菜单、操作提示显示 |
| | `ButtonTest` / `UIButtonValidator` | 调试和自动化 UI 验证工具 |
| **场景层** | `SceneLoader` | 集中式场景导航，含静态辅助方法 |
| **玩法层** | `PlayerController` | 第一人称移动、鼠标视角、跳跃、自定义数据应用 |
| | `CharacterCustomization` | 预览模型生成、缩放调整、通过 PlayerPrefs 持久化数据 |
| | `InteractableObject` | 可点击物体，含悬停/点击/旋转行为 |
| | `DraggableDoor` | 鼠标拖拽旋转门，含平滑动画和音效 |
| **调试层** | `CollisionDebug` | 运行时碰撞和触发器事件日志 |
| | `SimplePlayer` | 简化版玩家控制器，用于快速测试 |

### 关键设计取舍

- **PlayerPrefs 持久化** — 自定义数据（缩放）通过 `PlayerPrefs` 保存，同时通过静态字段传递，无需存档文件系统即可在重启后保留。
- **静态自定义数据** — `CharacterCustomization` 将 `SelectedColor`、`SelectedScale`、`HasCustomization` 暴露为静态属性，使 `PlayerController` 无需直接引用即可应用。
- **EventTrigger 实现按住移动** — 角色预览移动按钮使用 `EventTrigger` 的 PointerDown/PointerUp/PointerExit 来支持按住持续移动，而非单次点击步进。
- **平滑过渡** — 所有交互物体使用 `Mathf.MoveTowards` 和 `Vector3.Lerp` 实现平滑动画，而非瞬间状态切换，提升操作手感。

---

## 7. 核心模块详解

### 7.1 角色自定义系统

**文件**：`Assets/Scripts/CharacterCustomization.cs`

该模块负责整个游戏前的自定义流程：

1. **模型生成** — 在生成点实例化 `PlayerPreview` 预制体，移除冲突组件（Rigidbody、PlayerController）以防干扰。
2. **缩放调整** — UI Slider（0.5x – 2.0x）驱动预览模型的实时缩放变化。
3. **位置移动** — 左/右按钮使用 Unity 的 `EventTrigger` 系统检测持续按压，在限定范围内水平移动预览模型。
4. **数据持久化** — 确认时，缩放数据同时保存到 `PlayerPrefs` 和静态字段，实现跨场景访问。

```csharp
// 关键：静态字段跨场景传递自定义数据
public static Color SelectedColor { get; private set; } = Color.white;
public static float SelectedScale { get; private set; } = 1f;
public static bool HasCustomization { get; private set; } = false;

// PlayerController 在 Start() 中应用
void ApplyCustomization()
{
    if (CharacterCustomization.HasCustomization)
    {
        transform.localScale = Vector3.one * CharacterCustomization.SelectedScale;
        // 应用颜色到所有渲染器...
    }
}
```

### 7.2 可拖拽门系统

**文件**：`Assets/Scripts/DraggableDoor.cs`

该模块实现了直观的物理门交互：

1. **悬停反馈** — 鼠标进入时，门改变颜色并略微放大，提供清晰的视觉提示。
2. **拖拽机制** — `OnMouseDrag()` 读取水平鼠标增量（`Input.GetAxis("Mouse X")`）并映射到门的 Y 轴旋转，限制在 `closeAngle` 和 `openAngle` 之间。
3. **吸附到状态** — 鼠标释放时，门根据当前角度是否超过中点，自动吸附到最近状态（开/关）。
4. **平滑动画** — 即使通过点击切换，门也使用 `Mathf.MoveTowards` 实现平滑旋转，并在状态变化时播放音效。

```csharp
void OnMouseDrag()
{
    float dragDelta = Input.GetAxis("Mouse X");
    if (Mathf.Abs(dragDelta) > 0.1f)
    {
        currentAngle += dragDelta * rotationSpeed * 0.1f;
        currentAngle = Mathf.Clamp(currentAngle, closeAngle, openAngle);
        isOpen = currentAngle > (openAngle + closeAngle) / 2f;
    }
}
```

### 7.3 交互式物体系统

**文件**：`Assets/Scripts/InteractableObject.cs`

一个可复用的组件，适用于任何可点击的世界物体：

- **悬停**：切换为 `hoverColor` 并使用 `Vector3.Lerp` 平滑放大。
- **点击**：在原始颜色和 `clickedColor` 之间切换，可选启动/停止 Y 轴旋转。
- **验证**：`OnValidate()` 在编辑时强制参数范围合理。

---

## 8. 难点攻克

### 难点 1：角色自定义数据的跨场景传递

**问题**：角色自定义在 `CharacterScene` 中进行，但自定义数据需要在 `GameScene` 中应用到玩家身上。Unity 默认的场景加载会销毁前一场景的所有对象。

**尝试**：
1. *DontDestroyOnLoad* — 需要一个持久化管理器 GameObject，对于少量数据来说过于复杂。
2. *ScriptableObject* — 方案干净，但仅为两个 float 值增加复杂度。

**最终方案**：结合静态字段 + `PlayerPrefs`：
- `CharacterCustomization` 上的静态字段即时跨场景传递数据。
- `PlayerPrefs` 提供重启后的持久化。
- `PlayerController.ApplyCustomization()` 在 `Start()` 中检查两个来源。

### 难点 2：按住移动按钮的连续行为

**问题**：角色预览移动按钮需要在按住时连续移动模型，而非仅在点击时触发。Unity 内置的 `Button.onClick` 仅在释放时触发。

**尝试**：
1. *协程 while 循环* — 需要手动追踪按钮状态，容易出现边界情况问题。
2. *IPointerDownHandler/IPointerUpHandler 接口* — 代码冗长，需要分别处理。

**最终方案**：使用 Unity 的 `EventTrigger` 组件，配置三种事件类型：
- `PointerDown` → 设置 `isMovingLeft` 或 `isMovingRight` 为 `true`
- `PointerUp` 和 `PointerExit` → 设置为 `false`
- `Update()` 每帧读取 bool 标志并应用移动

这提供了响应迅速、连续流畅的移动体验，并妥善处理了边界情况（如鼠标在按住时离开按钮）。

---

## 9. 项目结构一览

```
Grey-Box-Adventure-Public/
├── Assets/
│   ├── Materials/                 # 游戏材质（地面、岩石、树木、门、玩家）
│   ├── Prefabs/
│   │   └── PlayerPreview.prefab   # 自定义预览用的玩家模型
│   ├── Scenes/
│   │   ├── MenuScene.unity        # 主菜单场景
│   │   ├── CharacterScene.unity   # 角色自定义场景
│   │   └── GameScene.unity        # 主游戏场景
│   ├── Scripts/
│   │   ├── PlayerController.cs    # 第一人称控制器（移动、视角、跳跃）
│   │   ├── CharacterCustomization.cs # 自定义 UI 和逻辑
│   │   ├── InteractableObject.cs  # 可点击世界物体
│   │   ├── DraggableDoor.cs       # 拖拽开门系统
│   │   ├── UIManager.cs           # 主菜单 UI
│   │   ├── GameUIManager.cs       # 游戏内 HUD 和暂停菜单
│   │   ├── SceneLoader.cs         # 场景导航辅助
│   │   ├── SimplePlayer.cs        # 简化版玩家（测试用）
│   │   ├── CollisionDebug.cs      # 调试碰撞日志
│   │   ├── ButtonTest.cs          # 按钮点击调试
│   │   └── UIButtonValidator.cs   # 自动化 UI 验证工具
│   └── TextMesh Pro/              # 文本渲染包
├── Packages/
│   └── manifest.json              # 包依赖
├── ProjectSettings/               # Unity 项目设置
└── README.md
```

---

## 10. 技术栈与依赖

| 类别 | 技术 |
|---|---|
| **游戏引擎** | Unity 2022.3.62f3c1 |
| **语言** | C# |
| **UI 系统** | Unity uGUI + TextMesh Pro 3.0.7 |
| **关卡设计** | ProBuilder 5.2.4 |
| **动画** | Unity Timeline 1.7.7 |
| **可视化脚本** | Unity Visual Scripting 1.9.4 |

---

## 11. 许可证

本项目基于 MIT 许可证开源。详见 [LICENSE](LICENSE) 文件。

---

## 12. 项目背景

作为课程设计项目开发，是对 Unity 课程所学知识的简单实践应用。

---

## 制作人员

**制作人 & 开发者**：Wang Yuning（王昱宁）