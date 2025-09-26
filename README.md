# 🎯 NeoFPS Prototype - Professional First-Person Shooter

<div align="center">

![Unity](https://img.shields.io/badge/Unity-2020.3.19f1-black?style=for-the-badge&logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![NeoFPS](https://img.shields.io/badge/NeoFPS-Framework-blue?style=for-the-badge)
![License](https://img.shields.io/badge/License-Educational-green?style=for-the-badge)

**A production-grade first-person shooter prototype built with Unity and the NeoFPS framework**

_Created: September 26, 2025_

[🎮 Demo](#-demo) • [🚀 Features](#-features) • [🛠️ Installation](#️-installation) • [📖 Documentation](#-documentation)

</div>

---

## 📋 **Project Overview**

This is a comprehensive first-person shooter prototype developed as part of an Advanced Computer Lab course. Built using Unity 2020.3.19f1 and the professional NeoFPS framework, this project demonstrates production-grade game development practices, advanced FPS mechanics, and polished user experience design.

The project showcases a complete game pipeline from main menu navigation to character selection, parkour-based gameplay, and victory conditions - all implemented with industry-standard architecture and best practices.

## 🎮 **Demo**

### **Game Flow**

```
Main Menu → Character Selection → Parkour Level → Victory Screen
     ↓              ↓                  ↓              ↓
Menu System    Character Setup    FPS Gameplay    Win Condition
```

### **Key Gameplay Elements**

- **First-Person Movement**: Smooth, responsive character control with parkour mechanics
- **Advanced Camera System**: Professional-grade first-person camera with effects
- **Interactive UI**: Polished menu systems with animations and transitions
- **Win Conditions**: Trigger-based level completion system

## 🚀 **Features**

### **🎯 Core Gameplay**

- ✅ **Professional FPS Framework**: Built on NeoFPS - industry-standard toolkit
- ✅ **Motion Graph System**: Visual finite state machine for complex movement
- ✅ **Advanced Camera Controls**: Layered effects, FOV controls, and smooth transitions
- ✅ **Modular Architecture**: Component-based systems for scalability

### **🎨 User Interface**

- ✅ **Main Menu System**: Professional menu with scene navigation
- ✅ **Character Selection**: Interactive character choosing interface
- ✅ **Pause System**: ESC-key toggle with time scaling
- ✅ **Victory Screen**: Trigger-based win condition display

### **⚙️ Technical Systems**

- ✅ **Save/Load System**: Complete game state persistence
- ✅ **Audio Management**: Multi-layered audio with volume controls
- ✅ **Input System**: Customizable key bindings and gamepad support
- ✅ **Post-Processing**: Visual effects and rendering enhancements

### **🎮 Player Configuration**

- ✅ **Movement Controls**: WASD + mouse look (fully customizable)
- ✅ **Visual Settings**: Crosshair customization, head bob, FOV
- ✅ **Gameplay Options**: Auto-reload, weapon switching preferences

## 🛠️ **Installation**

### **Prerequisites**

- Unity 2020.3.19f1 LTS or later
- Git for version control
- Windows 10/11 (primary target platform)

### **Setup Instructions**

1. **Clone the Repository**

   ```bash
   git clone https://github.com/[your-username]/UnityFPS-NEOfps-Prototype.git
   cd UnityFPS-NEOfps-Prototype
   ```

2. **Open in Unity**

   - Launch Unity Hub
   - Click "Open" and select the project folder
   - Unity will automatically import all dependencies

3. **Configure Build Settings**

   - Go to `File > Build Settings`
   - Ensure scenes are added in correct order:
     - `mainmenu.unity` (Index 0)
     - `ChooseCharacters.unity` (Index 1)
     - `Parkour.unity` (Index 2)

4. **Run the Project**
   - Press Play in Unity Editor, or
   - Build and run for your target platform

## 📁 **Project Structure**

```
UnityFPS-NEOfps-check/
├── Assets/
│   ├── NeoFPS/                 # Complete NeoFPS Framework
│   │   ├── Core/              # Core systems (Character, Weapons, Camera)
│   │   ├── Samples/           # Demo scenes and examples
│   │   └── Resources/         # Configuration files
│   ├── Scenes/                # Custom game scenes
│   │   ├── Parkour.unity      # Main gameplay level
│   │   └── SampleScene.unity  # Testing scene
│   ├── ui/                    # Custom UI systems
│   │   ├── scripts/           # UI controller scripts
│   │   ├── Animation/         # UI animations
│   │   └── UI Folder/         # Scene files
│   └── TextMesh Pro/          # Text rendering system
├── ProjectSettings/           # Unity project configuration
├── Packages/                  # Package dependencies
└── README.md                  # This file
```

## 🎯 **Technical Architecture**

### **Framework Integration**

- **NeoFPS Core**: Professional FPS toolkit with 1900+ lines of framework code
- **Motion Graphs**: Visual state machine for character movement
- **Modular Weapons**: Component-based firearm system
- **Save System**: Complete game state persistence

### **Custom Implementation**

- **MenuController.cs**: Main menu navigation and scene management
- **PauseMenuController.cs**: In-game pause functionality with time scaling
- **Win.cs**: Victory condition trigger system

### **Dependencies**

- Unity Post-Processing Stack v2 (3.2.0)
- TextMeshPro (3.0.6)
- Unity Timeline (1.4.8)
- NeoFPS Framework (Professional)

## 🎮 **Controls**

| Action        | Key Binding    |
| ------------- | -------------- |
| Move Forward  | W              |
| Move Backward | S              |
| Strafe Left   | A              |
| Strafe Right  | D              |
| Jump          | Space          |
| Run           | Left Shift     |
| Pause Menu    | Escape         |
| Mouse Look    | Mouse Movement |

_All controls are fully customizable through the in-game settings._

## 📊 **Performance Specifications**

- **Target Resolution**: 1920x1080 (Fullscreen)
- **Target FPS**: 60+ FPS
- **Unity Version**: 2020.3.19f1 LTS
- **Rendering Pipeline**: Built-in with Post-Processing
- **Platform**: Windows PC (Primary), Cross-platform capable

## 🔧 **Development**

### **Adding New Features**

1. Follow NeoFPS documentation for framework-specific implementations
2. Use the Motion Graph system for character movement modifications
3. Implement new UI elements in the `ui/` folder structure
4. Test thoroughly in both Editor and Build modes

### **Best Practices**

- Maintain modular architecture using NeoFPS components
- Follow Unity naming conventions
- Use assembly definitions for code organization
- Implement proper error handling and logging

## 📖 **Documentation**

### **External Resources**

- [NeoFPS Official Documentation](https://docs.neofps.com)
- [Unity 2020.3 LTS Documentation](https://docs.unity3d.com/2020.3/Documentation/Manual/)
- [NeoFPS Community Discord](https://discord.neofps.com)

### **Learning Resources**

- NeoFPS includes comprehensive sample scenes
- Built-in tutorial systems and documentation
- Active community support and examples

## 🤝 **Contributing**

This is an educational project, but contributions and suggestions are welcome:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 **License**

This project is created for educational purposes as part of an Advanced Computer Lab course. The NeoFPS framework is licensed separately and requires appropriate licensing for commercial use.

**Educational Use**: ✅ Permitted  
**Commercial Use**: Requires NeoFPS commercial license

## 🎓 **Academic Context**

**Course**: Advanced Computer Lab (Unity)  
**Semester**: 9  
**Project**: Three  
**Focus**: Professional FPS game development with industry-standard frameworks

This project demonstrates mastery of:

- Advanced Unity development techniques
- Professional game framework integration
- UI/UX design and implementation
- Game architecture and best practices

---

<div align="center">

**Built with ❤️ using Unity and NeoFPS**

_For questions or support, please open an issue or contact the development team._

</div>
