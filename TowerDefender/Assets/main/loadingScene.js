import combo from './combinations';
import CONSTANTS from "../../../statics/constants";

class LoadingScene extends Phaser.Scene {
    constructor() {
      super({ key: 'LoadingScene' });
    }
  
    preload() {
      // Display loading text
      const width = this.cameras.main.width;
      const height = this.cameras.main.height;
      // const loadingText = this.make.text({
      //   x: width / 2,
      //   y: height / 2 - 50,
      //   text: 'Loading...',
      //   style: {
      //     font: '20px monospace',
      //     fill: '#ffffff'
      //   }
      // }).setOrigin(0.5, 0.5);
  
      // Display a progress bar
      const progressBox = this.add.graphics();
      const progressBar = this.add.graphics();
      progressBox.fillStyle(0x292C36, 1);
      progressBox.fillRect(100, 270, 320, 50);
  
      const percentText = this.make.text({
        x: width / 2,
        y: height / 2 - 5,
        text: '0%',
        style: {
          font: '18px monospace',
          fill: '#ffffff'
        }
      }).setOrigin(0.5, 0.5);
  
      this.load.on('progress', (value) => {
        percentText.setText(parseInt(value * 100) + '%');
        progressBar.clear();
        progressBar.fillStyle(0x9c27b0, 1);
        progressBar.fillRect(110, 280, 300 * value, 30);
      });
  
      this.load.on('complete', () => {
        progressBar.destroy();
        progressBox.destroy();
        percentText.destroy();
      });
  
      // Load assets here
      const assetsFolder = 'robot-dog';
      const theme = CONSTANTS.gameTilesTheme;
      // const spriteSheetMap
    
      for (var gemTypeIndex = 0; gemTypeIndex < 8; gemTypeIndex++) {
        for (const gem in combo.spriteSheetMap) {
          if (combo.spriteSheetMap.hasOwnProperty(gem)) {
            console.log('loading asset: ', `combo-${gemTypeIndex}-${combo.spriteSheetMap[gem].specialType}`);
            console.log('loading asset path: ',  `assets/${assetsFolder}/theme/${theme}/special-bebe-gems/${gemTypeIndex}/${combo.spriteSheetMap[gem].fileName}`);
            this.load.image(
              `combo-${gemTypeIndex}-${combo.spriteSheetMap[gem].specialType}`,
              `assets/${assetsFolder}/theme/${theme}/special-bebe-gems/${gemTypeIndex}/${combo.spriteSheetMap[gem].fileName}`
            );
          }
        }
      }
      // this.load.spritesheet("combo-tiles", `assets/${assetsFolder}/special-gems/combination-gems.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.spritesheet("tiles", `assets/${assetsFolder}/theme/${theme}/spritesheet-gems-64.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.image("tiles-bg", `assets/${assetsFolder}/tile-bg-light.png`);
      this.load.image("particle", `assets/${assetsFolder}/particle.png`);
      this.load.spritesheet("lightningFX", `assets/${assetsFolder}/theme/${theme}/lightningsheet.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.spritesheet("mergeGemFX", `assets/${assetsFolder}/theme/${theme}/gemfxspritesheet_blue.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.spritesheet("pop-anim", "assets/pop-anim.png", { frameWidth: 64, frameHeight: 64 });
      this.load.spritesheet("match-special-gem-anim", `assets/${assetsFolder}/explode-neon.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.spritesheet("match-explode-anim", `assets/${assetsFolder}/explode-anim.png`, { frameWidth: 64, frameHeight: 64 });
      this.load.image("selectedTile", "assets/selectedTileFrame.png");
      this.load.image('immovable-tiles', `assets/${assetsFolder}/theme/${theme}/immovable-gem.png`);
      this.load.audio("pop1", `assets/${assetsFolder}/sfx/pop1.flac`);
      this.load.audio("special-match", `assets/${assetsFolder}/sfx/special-match.wav`);
      this.load.audio("game-bgm", `assets/${assetsFolder}/sfx/game-bgm.mp3`);
      this.load.audio("voice-excellent", `assets/${assetsFolder}/sfx/excellent.mp3`);
    }
  
    create() {
      // Start the MainScene once assets are loaded
      this.scene.start('MainScene');
    }
  }
  
  export default LoadingScene;
  