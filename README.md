# Unity TowerDefender - Development Guide

## 🚀 Getting Started

### Unity Installation
1. **Download Unity Hub**: [https://unity.com/download](https://unity.com/download)
2. **Install Unity Version**: In Unity Hub → Installs → Select **Unity 6000.0.29f1** 
3. **Required Modules**: Ensure **Web/WebGL** modules are installed

## 🔨 Building the Project

### Build Configuration
1. Navigate to **File → Build Profiles** or **File → Build And Run**
2. **Build Profile**: Select **Web Build** (NOT WebGL Build)
3. **Code Optimization**: Choose **Runtime Speed LTO** (Link Time Optimization)

### Code Optimization Options
| Option | Use Case |
|--------|----------|
| **Shorter Build Time** | Quick builds for testing and development |
| **Runtime Speed** | Production builds focused on performance |
| **Disk Size** | Builds optimized for minimal storage requirements |

## 📄 Initial HTML Setup

When building for the first time, Unity generates a basic HTML file. Use this template for your initial `index.html`:

```html
<!DOCTYPE html>
<html lang="en-us">
  <head>
    <meta charset="utf-8">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8">
    <title>Unity Web Player | TowerDefender</title>
  </head>
  <body style="text-align: center; padding: 0; border: 0; margin: 0;">
    <canvas id="unity-canvas" width=1920 height=1080 tabindex="-1" style="width: 1920px; height: 1080px; background: #231F20"></canvas>
    <script src="Build/TowerDefender.loader.js"></script>
    <script>
      if (/iPhone|iPad|iPod|Android/i.test(navigator.userAgent)) {
        // Mobile responsive configuration
        var meta = document.createElement('meta');
        meta.name = 'viewport';
        meta.content = 'width=device-width, height=device-height, initial-scale=1.0, user-scalable=no, shrink-to-fit=yes';
        document.getElementsByTagName('head')[0].appendChild(meta);

        var canvas = document.querySelector("#unity-canvas");
        canvas.style.width = "100%";
        canvas.style.height = "100%";
        canvas.style.position = "fixed";

        document.body.style.textAlign = "left";
      }

      createUnityInstance(document.querySelector("#unity-canvas"), {
        arguments: [],
        dataUrl: "Build/TowerDefender.data.unityweb",
        frameworkUrl: "Build/TowerDefender.framework.js.unityweb",
        codeUrl: "Build/TowerDefender.wasm.unityweb",
        streamingAssetsUrl: "StreamingAssets",
        companyName: "DefaultCompany",
        productName: "TowerDefender",
        productVersion: "0.1.0",
      });
    </script>
  </body>
</html>
```

> **Note**: The `index.html` file does not need to be re-edited after each build.

## 📦 Compression & Deployment

### Brotli Compression (Recommended)
1. Copy build files from `Build/TowerDefender/Build/`
2. Paste files into `app/public/towerdefender/`
3. No code changes required - server handles compression automatically

### Gzip Compression
1. Run `compress-unity.bat` to generate `.gz` files
2. Copy the compressed `.gz` files to your deployment directory
3. Update the Unity instance configuration in `index.html`:

```javascript
createUnityInstance(document.querySelector("#unity-canvas"), {
  dataUrl: "Build/TowerDefender.data.gz",
  frameworkUrl: "Build/TowerDefender.framework.js.gz",
  codeUrl: "Build/TowerDefender.wasm.gz",
  streamingAssetsUrl: "StreamingAssets",
  // ... rest of configuration remains the same
})
```

## 🖥️ Vue.js Integration

### Create Vue Component
Create `towerdefender.vue` to embed the Unity build:

```vue
<template>
  <div>
    <iframe 
      id="towerdefender-frame"
      src="/towerdefender/index.html"
      allow="fullscreen"
      scrolling="no"
      @load="onIframeLoad"
    ></iframe>
    <web-3-util 
      v-if="WebConnected" 
      :connectWalletObj="{ id: 'connectWallet' }" 
      @initDone="applyVariables" 
    />  
  </div>
</template>
```

### Add Routing
Add this route to your Vue router configuration:

```javascript
{
  name: 'tower-defender',
  meta: {},
  path: 'towerdefender',
  component: () => import('src/components/towerdefender.vue')
}
```

## 🌉 JavaScript Bridge (JSLib)

### Communication Flow
**JSLib** serves as the communication bridge between JavaScript and Unity:

```
TowerClientSDK.js ↔ GameSDK.jslib ↔ GameClientSDK.cs
```

- **GameSDK.jslib**: Located in the JS folder, handles data exchange
- **TowerClientSDK.js**: Manages API calls and data from the web application
- **GameClientSDK.cs**: Unity-side script that processes game data

### Usage Example
TowerClientSDK.js sends save data from API → GameSDK.jslib processes it → GameClientSDK.cs receives it in Unity (and vice versa)

## 🌍 Localization

Localization is managed using **Lean Localization** within Unity.

📖 **Documentation**: [https://carloswilkes.com/Documentation/LeanLocalization](https://carloswilkes.com/Documentation/LeanLocalization)

## 🎮 Level Creation Guide

### Quick Level Tutorial
1. Navigate to **MenuScene** in Unity
2. Open **Level Tutorial** system
3. Click any existing level to access level configuration
4. Level files are located at: `Assets/Resources/Data/Level`

### Creating New Levels
- **Duplicate Method**: Right-click existing level → Duplicate
- **Create New**: Right-click in Project tab → **Create/Level/CreateLevel**

## ⚙️ Level Configuration

### Basic Settings
| Property | Description |
|----------|-------------|
| **Generate Waves Automatically** | Creates random enemies based on Mob Prefabs list |
| **Level Name** | Display name for the level |
| **Level Index** | Unique identifier (ID) |
| **Star** | Level difficulty/grade rating |
| **HasGold** | Enable gold rewards for completion |
| **Has Mats** | Enable material rewards for completion |

### Wave Configuration
| Property | Description |
|----------|-------------|
| **Difficulty** | Controls spawn rate of higher-tier enemies |
| **Number of Waves** | Total waves in the level |
| **Max Mobs Per Wave** | Maximum enemies per wave |
| **Mob Increase Per Wave** | Percentage increase in enemy count |
| **Time to Next Enemy** | Delay between individual enemy spawns (seconds) |
| **Time to Next Group** | Delay between enemy groups (seconds) |
| **Time To Next Wave** | Delay between waves (seconds) |

### Advanced Configuration
- **Mob Prefabs**: List of available enemies (located in `Assets/Prefabs/3D/Mobs`)
- **Enemy Wave List**: Manual wave control when automatic generation is disabled
- **Level Path**: Defines movement route for Level Selection Screen

---

## 📝 Development Notes

- Always test builds with both compression methods before deployment
- Use Quick Build for rapid iteration during development
- Use Runtime Speed optimization for production builds
- Ensure mobile responsiveness is tested on actual devices
- Level balancing should be tested across different difficulty settings