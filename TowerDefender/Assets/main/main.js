import GameLogic from "./gameLogic";
import Combinations from "./combinations";
import { EventBus, GlobalState } from "./EventBus";
import utils from "./utils";
import stages from "./stages";
import LoadingScene from "./loadingScene";
import CONSTANTS from "../../../statics/constants";
import SpecialCombinations from "./specialCombinations";
import MergeVFX from './mergeVFX';

class MainScene extends Phaser.Scene {
  constructor() {
    super({ key: "MainScene" });
    //default config
    this.tilesConfig = {
      rows: 8,
      cols: 8,
      tileSize: 64, // 64x64 square
      tilePadding: 2, // padding for each tile
      rectPadding: 1, // padding for the background of each tile
    };
    this.gameSettings = {
      numOfTypes: 5,
      assetsFolder: "robot-dog",
    };
    this.finalMatching = false;
    this.mergeVFX = null;

    // Add tracking for gem matches
    this.gemMatches = {};
    this.specialGems = {
      HORIZONTAL: 0,
      VERTICAL: 0,
      BOMB: 0
    };
    this.isDoubleActivating = false;
  }

  preload() {
    this.mergeVFX = new MergeVFX(this);
    this.load.spritesheet('mergeGemFX', 'path/to/gemfxspritesheet_blue.png', { frameWidth: 64, frameHeight: 64 });
    this.load.image('particle', 'path/to/particle.png');
    this.load.spritesheet('tiles', 'path/to/tiles_spritesheet.png', { frameWidth: 64, frameHeight: 64 });
  }

  preloadAnimations() {
    this.anims.create({
      key: "bubblePop",
      frames: this.anims.generateFrameNumbers("pop-anim", { start: 0, end: 4 }), // 5 frames: 0 to 4
      frameRate: 30,
      repeat: 0,
    });
    this.anims.create({
      key: "smokeExplode",
      frames: this.anims.generateFrameNumbers("match-explode-anim", {
        start: 0,
        end: 13,
      }), // 5 frames: 0 to 4
      frameRate: 20,
      repeat: 0,
    });
    this.anims.create({
      key: "specialGemSpawn",
      frames: this.anims.generateFrameNumbers("match-special-gem-anim", {
        start: 0,
        end: 8,
      }), // 5 frames: 0 to 4
      frameRate: 12,
      repeat: 0,
    });
    this.anims.create({
      key: 'lightningAnim',
      frames: this.anims.generateFrameNumbers('lightningFX', { start: 0, end: 7 }),
      frameRate: 12,
      repeat: -1
    });
  }
  applyStageConfig() {
    const getQueryParamFromHash = (param) => {
      // Get the hash part of the URL (everything after #)
      const hash = window.location.hash.substring(1); // Remove the #
      
      // Split the hash into path and query parts
      const [path, queryString] = hash.split('?');
    
      if (queryString) {
        // Use URLSearchParams to extract query parameter values
        const urlParams = new URLSearchParams(queryString);
        return urlParams.get(param);
      }
    
      return null;
    }
    this.currentStage = stages[getQueryParamFromHash('stage')-1];
    if (this.currentStage){
      this.gameSettings.numOfTypes = this.currentStage.gemTypes;
    }
  }

  initSounds() {
    this.soundPop1 = this.sound.add("pop1");
    this.soundSpecialMatch = this.sound.add("special-match");
  }

  create() {
    this.applyStageConfig();
    this.addEventListeners();
    this.music = this.sound.add("game-bgm", { loop: true, volume: 0.3 });
    this.music.play();
    this.initSounds();
    this.abortController = new AbortController();
    this.preloadAnimations();
    const rows = this.tilesConfig.rows;
    const cols = this.tilesConfig.cols;
    const numTypes = this.gameSettings.numOfTypes;

    this.tiles = [];
    this.selectedTile = null;
    this.score = 0;
    this.isProcessing = true;
    this.finalMatching = false; // used for when the timer ends, all of the special gems on the board will activate

    this.backgroundContainer = this.add.container(0, 0);
    this.gameContainer = this.add.container(0, 0);

    const gameWidth = this.sys.game.config.width;
    const containerWidth = cols * this.tilesConfig.tileSize;
    this.gameContainer.x = (gameWidth - containerWidth) / 2;
    this.backgroundContainer.x = (gameWidth - containerWidth) / 2;

    const newRectSize =
      this.tilesConfig.tileSize - this.tilesConfig.rectPadding;

    for (let row = 0; row < rows; row++) {
      this.tiles[row] = [];
      for (let col = 0; col < cols; col++) {
        const rectX =
          col * this.tilesConfig.tileSize + this.tilesConfig.rectPadding / 2;
        const rectY =
          row * this.tilesConfig.tileSize + this.tilesConfig.rectPadding / 2;

        const backgroundTile = this.add
          .sprite(rectX, rectY, "tiles-bg")
          .setOrigin(0);
        backgroundTile.setDisplaySize(newRectSize, newRectSize);
        this.backgroundContainer.add(backgroundTile);
      }
    }

    this.generateNonMatchingBoard(rows, cols, numTypes);

    this.selectedTileIndicator = this.add
      .image(0, 0, "selectedTile")
      .setOrigin(0)
      .setScale((this.tilesConfig.tileSize - this.tilesConfig.tilePadding) / 64)
      .setVisible(false);
    this.gameContainer.add(this.selectedTileIndicator);

    this.countdownAnimation(() => {
      this.isProcessing = false;
      EventBus.emit("gameStart");
    });
    this.initUserActions();

    this.events.on("shutdown", () => {
      this.sound.stopAll();
    });
    EventBus.emit("gameReady");
    this.mergeVFX.updateEmitters(this.tiles);
  }

  addEventListeners() {
    var self = this;
    // GAME LOGIC 
    EventBus.on('powerup-selected', (powerup) => {
      
      self.selectedPowerUp = CONSTANTS.powerup[powerup.powerUpId];
      document.querySelector('.custom-cursor').style.cursor = `url(${self.selectedPowerUp.cursorImg}), auto`;
    })
    // To reset the cursor when the power-up is used
    EventBus.on('powerup-used', () => {
      self.selectedPowerUp = null;
      document.querySelector('.custom-cursor').style.cursor = "url('/assets/robot-dog/skull-cursor.png'), auto"; // Reset the cursor back to default
    });

    EventBus.on("timerEnd", () => {
      self.finalMatching = true;

      if (!self.isProcessing) {
        // if user is in the middle of matching tiles when stage ended, ignore
        self.checkMatches();
      } else self.isProcessing = true;
      // self.scene.pause();
    });
    EventBus.on("resetGame", (stage) => {
      self.scene.restart();

      EventBus.off("timerEnd");
      EventBus.off("resetGame");
      EventBus.off("pauseGame");
      EventBus.off("resumeGame");
      EventBus.off("requestSoundVolume");
      EventBus.off("changeVolume");
      EventBus.off("gameReady");
      EventBus.off("changeSFX");
      EventBus.off("changeBGM");
      EventBus.off("validUserSwapAction");
      EventBus.off('powerup-selected');
      EventBus.off('powerup-used');

    });
    EventBus.on("pauseGame", () => {
      self.scene.pause();
    });
    EventBus.on("resumeGame", () => {
      self.scene.resume();
    });
    EventBus.on("changeVolume", (vol) => {
      self.sound.volume = vol;
    });
    EventBus.on("changeSFX", (val) => {
      self.soundPop1.setVolume(val ? 1 : 0);
      self.soundSpecialMatch.setVolume(val ? 1 : 0);
    });
    EventBus.on("changeBGM", (val) => {
      self.sound.get("game-bgm").setVolume(val ? 1 : 0);
    });
    EventBus.on("requestSoundVolume", () => {
      EventBus.emit("responseSoundVolume", self.sound.volume);
    });
  }
  initUserActions() {
    this.input.on("dragstart", (pointer, tile) => {
      // Add isDoubleActivating check
      if (this.isProcessing || this.isDoubleActivating || tile.getData('isImmovable')) {
        this.shakeTile(tile);
        return false;
      }
      
      clearTimeout(this.animationTimer);
      this.interruptAnimation(this.tilesToAnimateHint);
      tile.startX = tile.x;
      tile.startY = tile.y;
      this.selectedTileIndicator.setPosition(tile.x, tile.y).setVisible(true);
    });

    this.input.on("dragend", (pointer, tile) => {
      if (this.isProcessing || this.isDoubleActivating || tile.getData('isImmovable')) {
        this.selectedTileIndicator.setVisible(false);
        return;
      }
      
      if (this.isProcessing || this.isDoubleActivating) return;
      this.selectedTileIndicator.setVisible(false);
      const dragThreshold = 32;
      const deltaX = pointer.upX - pointer.downX;
      const deltaY = pointer.upY - pointer.downY;

      if (Math.abs(deltaX) > dragThreshold || Math.abs(deltaY) > dragThreshold) {
        if (Math.abs(deltaX) > Math.abs(deltaY)) {
          if (deltaX > dragThreshold) {
            this.handleSwipe(tile, "right");
          } else if (deltaX < -dragThreshold) {
            this.handleSwipe(tile, "left");
          }
        } else {
          if (deltaY > dragThreshold) {
            this.handleSwipe(tile, "down");
          } else if (deltaY < -dragThreshold) {
            this.handleSwipe(tile, "up");
          }
        }
      } else {
        this.selectTile(tile);
      }
    });
  }

  generateNonMatchingBoard(rows, cols, numTypes) {
    // Add immovable tiles check
    const immovableTiles = (this.currentStage && this.currentStage.immovableTiles) || [];
    const immovableTilePositions = new Set(
      immovableTiles.map(({row, col}) => `${row},${col}`)
    );

    for (let row = 0; row < rows; row++) {
      this.tiles[row] = [];
      for (let col = 0; col < cols; col++) {
        const isImmovable = immovableTilePositions.has(`${row},${col}`);
        
        let type;
        if (isImmovable) {
          // Use a specific type for immovable tiles
          type = -1; // Special type for immovable
        } else {
          // Generate non-matching type for regular tiles
          let attempts = 0;
          const maxAttempts = 10;
          do {
            type = Phaser.Math.Between(0, numTypes - 1);
            attempts++;
          } while (
            this.wouldCauseMatch(row, col, type) && 
            attempts < maxAttempts
          );
        }

        const tile = this.add
          .sprite(
            col * this.tilesConfig.tileSize + this.tilesConfig.tilePadding / 2,
            row * this.tilesConfig.tileSize + this.tilesConfig.tilePadding / 2,
            isImmovable ? "immovable-tiles" : "tiles",
            isImmovable ? 0 : type
          )
          .setOrigin(0);

        const newTileSize = this.tilesConfig.tileSize - this.tilesConfig.tilePadding;
        tile.setScale(newTileSize / 64);

        tile.setData({
          type,
          row,
          col,
          isImmovable,
          fallAnimationComplete: false
        }).setInteractive();

        if (!isImmovable) {
          this.input.setDraggable(tile);
        }

        this.tiles[row][col] = tile;
        this.gameContainer.add(tile);
      }
    }
  }

  causesMatch(row, col, type) {
    // Check horizontally
    if (
      col >= 2 &&
      this.tiles[row][col - 1] &&
      this.tiles[row][col - 2] &&
      this.tiles[row][col - 1].getData("type") === type &&
      this.tiles[row][col - 2].getData("type") === type
    ) {
      return true;
    }
    // Check vertically
    if (
      row >= 2 &&
      this.tiles[row - 1][col] &&
      this.tiles[row - 2][col] &&
      this.tiles[row - 1][col].getData("type") === type &&
      this.tiles[row - 2][col].getData("type") === type
    ) {
      return true;
    }
    return false;
  }

  createTile(row, col, type) {
    const newTileSize =
      this.tilesConfig.tileSize - this.tilesConfig.tilePadding;
    const tileX =
      col * this.tilesConfig.tileSize + this.tilesConfig.tilePadding / 2;
    const tileY =
      row * this.tilesConfig.tileSize + this.tilesConfig.tilePadding / 2;
    const tile = this.add.sprite(tileX, tileY, "tiles", type).setOrigin(0);
    tile.setScale(newTileSize / 64);
    tile.setData("type", type);
    tile.setData("row", row);
    tile.setData("col", col);
    tile.setInteractive();
    this.input.setDraggable(tile);
    this.tiles[row][col] = tile;
    return tile;
  }

  countdownAnimation(callback) {
    // Countdown text
    const countdownText = this.add
      .text(
        this.sys.game.config.width / 2,
        this.sys.game.config.height / 2,
        "Ready!",
        {
          fontSize: "64px",
          fill: "#fff",
          align: "center",
        }
      )
      .setOrigin(0.5)
      .setDepth(1);

    // Countdown animation
    const countdownPhases = ["Ready!", "Game", "Start!"];
    let countdownPhaseIndex = 0;

    const animateCountdown = () => {
      countdownText.setText(countdownPhases[countdownPhaseIndex]);
      this.tweens.add({
        targets: countdownText,
        scaleX: 1.5,
        scaleY: 1.5,
        duration: 800,
        ease:
          countdownPhaseIndex === countdownPhases.length ? "linear" : "Power2",
        yoyo: true,
        repeat: 0,
        onComplete: () => {
          countdownPhaseIndex++;
          if (countdownPhaseIndex < countdownPhases.length) {
            animateCountdown();
          } else {
            countdownText.destroy();
            callback();
          }
        },
      });
    };
    animateCountdown();
  }


  selectTile(tile) {
    if (this.isProcessing || this.isDoubleActivating) return;
    
    const powerup = GlobalState.selectedPowerup ? CONSTANTS.powerup[GlobalState.selectedPowerup.powerUpId] : null;
    const hasSwapPowerup = powerup && powerup.specialMove === 'swap';

    //check if a powerup was clicked and if its not a SWAP/hand of god powerup
    if(powerup && !hasSwapPowerup){
      
      if(powerup.specialTile){ // if powerup effect is similar to special-tile, see combinations.js
        tile.setData('special', powerup.specialTile)
        this.removeMatches([tile], 0);
        EventBus.emit('powerup-used');
      }
      
    } // if we already have a first tile selected
      else if (this.selectedTile) {
      if (this.selectedTile === tile) {
        this.selectedTile = null; // Deselect the tile if the same tile is clicked again
        this.selectedTileIndicator.setVisible(false); // Hide the indicator
        return;
      }
      // if has swap powerup, do not check if adjacent
      if (hasSwapPowerup || this.areAdjacent(this.selectedTile, tile)) {
        this.swapTiles(this.selectedTile, tile); 
        if(hasSwapPowerup ){ 
          EventBus.emit('powerup-used');
        }
      } else {
        this.shakeTile(this.selectedTile);
        this.shakeTile(tile);
        //TODO: Play SFX here (erroneous tile swap)
      }
      this.selectedTile = null;
      this.selectedTileIndicator.setVisible(false); // Hide the indicator after swapping
    } else {
      this.selectedTile = tile;
      // Position and show the indicator
      this.selectedTileIndicator.setPosition(tile.x, tile.y).setVisible(true);
    }
  }

  // Checks if two tiles are adjacent to each other
  areAdjacent(tile1, tile2) {
    const row1 = tile1.getData("row");
    const col1 = tile1.getData("col");
    const row2 = tile2.getData("row");
    const col2 = tile2.getData("col");

    const isAdjacent =
      (row1 === row2 && Math.abs(col1 - col2) === 1) ||
      (col1 === col2 && Math.abs(row1 - row2) === 1);

    return isAdjacent;
  }

  async swapTiles(tile1, tile2, revert) {
    var self = this;
    const row1 = tile1.getData("row");
    const col1 = tile1.getData("col");
    const row2 = tile2.getData("row");
    const col2 = tile2.getData("col");

    // Swap the data
    tile1.setData("row", row2);
    tile1.setData("col", col2);
    tile2.setData("row", row1);
    tile2.setData("col", col1);

    // Swap the positions in the grid
    this.tiles[row1][col1] = tile2;
    this.tiles[row2][col2] = tile1;

    // Set isSwapping flag
    tile1.setData('isSwapping', true);
    tile2.setData('isSwapping', true);

    const swapPromise = new Promise((resolve) => {
      this.tweens.add({
        targets: [tile1, tile2],
        x: function (target) {
          return target === tile1
            ? col2 * self.tilesConfig.tileSize + self.tilesConfig.tilePadding / 2
            : col1 * self.tilesConfig.tileSize + self.tilesConfig.tilePadding / 2;
        },
        y: function (target) {
          return target === tile1
            ? row2 * self.tilesConfig.tileSize + self.tilesConfig.tilePadding / 2
            : row1 * self.tilesConfig.tileSize + self.tilesConfig.tilePadding / 2;
        },
        duration: 100,
        onComplete: () => {
          resolve();
        },
      });
    });

    // After the swap animation is complete, update emitters and check for matches
    await swapPromise;

    if (revert) {
      // Remove effects for both tiles when swapping back
      this.mergeVFX.removeEffectsForTile(tile1);
      this.mergeVFX.removeEffectsForTile(tile2);
    } else {
      // Check if the tiles can be merged
      const canMerge = this.mergeVFX.canMerge(tile1, tile2);
      if (canMerge)
      {
        this.isProcessing = true; 
        await this.mergeVFX.playMergeAnimation(tile1, tile2); 
        this.interruptAnimation(this.tilesToAnimateHint);
      } 
    }
    this.mergeVFX.updateEmitters(this.tiles);
    if (!revert) this.checkMatches(tile1, tile2);
  }

  // Refactored indicateTileAnim function
  indicateTileAnim(tile) {
    const originalY = tile.y;
    tile.tween = this.tweens.add({
      targets: tile,
      y: tile.y - 5, // Float up by 5 pixels
      ease: "Linear",
      duration: 300, // Animation duration (milliseconds)
      yoyo: true,
      repeat: 3, // Repeat twice (original once, yoyo once)
      onStop: () => {
        tile.y = originalY;
      },
    });
    this.tilesToAnimateHint.push(tile);
  }

  async startCheckForPossibleMatches(tiles) {
    if (this.isProcessing || this.isDoubleActivating) {
        return;
    }

    this.abortController.abort();
    clearTimeout(this.animationTimer);
    this.interruptAnimation(this.tilesToAnimateHint);
    
    this.abortController = new AbortController();
    this.animationTimer = null;
    const timerDuration = 10000;

    // Function to animate or highlight matched tiles
    const animateMatchingTiles = async (matchingTiles) => {
      this.tilesToAnimateHint = [];
      for (let tile of matchingTiles) {
        this.indicateTileAnim.call(this, tile);
      }
    };

    try {
      const movesAvailable = await GameLogic.checkPossibleMoves(
        tiles,
        this.abortController.signal
      );

      if (movesAvailable) {
        // console.log("Moves are available ", movesAvailable);
        // Start animation timer
        this.animationTimer = setTimeout(async () => {
          await animateMatchingTiles.call(this, movesAvailable);
        }, timerDuration);
      } else {
        utils.showToastInScene(this, "no more moves, board reset");
        this.resetBoard(this.tiles); // remove all tiles
      }
    } catch (error) {
      if (error.name === "AbortError") {
        console.log("Check was aborted");
      } else {
        console.error("An error occurred:", error);
      }
    }
  }

  // Function to interrupt animation immediately
  interruptAnimation(matchingTiles) {
    (matchingTiles || []).forEach((tile) => {
        if (tile && tile.tween) {
            tile.tween.stop();
            // Reset the tile to its original position
            const row = tile.getData('row');
            const col = tile.getData('col');
            if (typeof row === 'number' && typeof col === 'number') {
                tile.y = row * this.tilesConfig.tileSize + this.tilesConfig.tilePadding / 2;
            }
        }
    });
  }

  async checkBoardUpdateComplete() {
    return new Promise((resolve) => {
        const maxAttempts = 25;
        let attempts = 0;
        const CHECK_DELAY = 25;

        const isTileValid = (tile) => (
            tile !== null &&
            tile !== undefined &&
            typeof tile.getData === 'function' &&
            !tile.getData('destroyed') &&  // Add check for destroyed state
            tile.getData('fallAnimationComplete') === true
        );

        const isBoardFilled = () => {
            try {
                // First check if this.tiles is valid
                if (!this.tiles || !Array.isArray(this.tiles)) {
                    return false;
                }

                // Then check each row and tile
                return this.tiles.every((row, rowIndex) => {
                    if (!Array.isArray(row)) return false;
                    
                    return row.every((tile, colIndex) => {
                        // Skip check for immovable tiles
                        if (tile && tile.getData && tile.getData('isImmovable')) {
                            return true;
                        }
                        return isTileValid(tile);
                    });
                });
            } catch (error) {
                console.error('Error checking board state:', error);
                return false;
            }
        };

        const checkForMatches = () => {
            try {
                if (!this.isBoardValid()) return false;
                const { matches } = Combinations.checkCombinations(this.tiles);
                return matches.length === 0;
            } catch (error) {
                console.error('Error checking matches:', error);
                return false;
            }
        };

        const finalizeBoardUpdate = () => {
            // Additional check before emitting event
            if (this.scene && this.scene.isActive()) {
                EventBus.emit('boardUpdateComplete', this.tiles);
                this.mergeVFX.updateEmitters(this.tiles);
                this.isProcessing = false;
            }
            resolve();
        };

        const checkComplete = () => {
            attempts++;
            
            if (attempts >= maxAttempts) {
                console.warn('Max attempts reached, forcing board update completion');
                resolve();
                return;
            }

            // Ensure scene is still active before continuing
            if (!this.scene || !this.scene.isActive()) {
                resolve();
                return;
            }

            try {
                if (!isBoardFilled()) {
                    this.time.delayedCall(CHECK_DELAY, checkComplete);
                    return;
                }

                this.time.delayedCall(CHECK_DELAY, () => {
                    // Double-check scene is still active
                    if (!this.scene || !this.scene.isActive()) {
                        resolve();
                        return;
                    }

                    if (checkForMatches()) {
                        finalizeBoardUpdate();
                    } else {
                        this.time.delayedCall(CHECK_DELAY, checkComplete);
                    }
                });
            } catch (error) {
                console.error('Error in checkComplete:', error);
                this.time.delayedCall(CHECK_DELAY, checkComplete);
            }
        };

        // Initial check for scene validity
        if (!this.scene || !this.scene.isActive()) {
            resolve();
            return;
        }

        checkComplete();
    });
  }

  async doubleActivation(tileData1, tileData2) {
    this.isProcessing = true;
    this.isDoubleActivating = true;
    
    try {
        // Clear any existing hint animations and abort controller
        clearTimeout(this.animationTimer);
        this.interruptAnimation(this.tilesToAnimateHint);
        
        // Create new abort controller for this activation
        if (this.abortController) {
            this.abortController.abort();
        }
        this.abortController = new AbortController();
        
        // Add delay before starting double activation
        await new Promise(resolve => setTimeout(resolve, 100));
        
        // Wait for board to stabilize before proceeding
        await this.checkBoardUpdateComplete();
        
        // Verify tiles exist before proceeding
        const newTile1 = this.tiles[tileData1.row] && this.tiles[tileData1.row][tileData1.col];
        const newTile2 = this.tiles[tileData2.row] && this.tiles[tileData2.row][tileData2.col];

        if (!newTile1 || !newTile2) {
            console.warn('Tiles not found for double activation');
            return;
        }

        // Verify neither tile has been destroyed or changed
        if (newTile1.getData('destroyed') || newTile2.getData('destroyed')) {
            console.warn('Tiles have been destroyed, aborting double activation');
            return;
        }

        // Set the special data for the new tiles
        newTile1.setData('special', tileData1.special);
        newTile2.setData('special', tileData2.special);
        
        // Mark tiles as being part of double activation
        newTile1.setData('inDoubleActivation', true);
        newTile2.setData('inDoubleActivation', true);

        // Wait for board to stabilize again before activation
        await this.checkBoardUpdateComplete();

        // Proceed with activation
        try {
            const { matches, transformedTiles } = Combinations.checkCombinations(this.tiles);
            await Combinations.activateMergedGems(newTile1, newTile2, matches, this.tiles);
            
            // Add longer delay before removing matches
            await new Promise(resolve => setTimeout(resolve, 300));
            await this.removeMatches(matches, transformedTiles, [newTile1, newTile2]);
            
            // Additional wait for board stabilization
            await this.checkBoardUpdateComplete();
        } catch (error) {
            console.error('Error during combination activation:', error);
            await this.removeMatches([newTile1, newTile2], 0, [newTile1, newTile2]);
        }
    } catch (error) {
        console.error('Error in double activation:', error);
    } finally {
        try {
            // Add shorter final delay before cleanup
            await new Promise(resolve => setTimeout(resolve, 100));
            
            // Reset processing flags
            this.isProcessing = false;
            this.isDoubleActivating = false;

            // Check game state only if scene is still active
            if (!this.scene.isActive()) return;

            if (this.finalMatching) {
                const specialTile = this.tiles.flat().find(tile => 
                    tile && typeof tile.getData === 'function' && tile.getData("special")
                );
                
                if (specialTile) {
                    utils.showToastInScene(this, "cleaning up special tiles...");
                    await this.removeMatches([specialTile], 0);
                } else {
                    this.scene.pause();
                    EventBus.emit("finalMatchingDone");
                }
            } else {
                // Check for possible moves with proper error handling
                try {
                    if (this.scene.isActive()) {
                        const movesAvailable = await GameLogic.checkPossibleMoves(
                            this.tiles,
                            this.abortController.signal
                        );
                        
                        if (!movesAvailable) {
                            utils.showToastInScene(this, "no more moves, board reset");
                            this.resetBoard(this.tiles);
                        } else {
                            this.startCheckForPossibleMatches(this.tiles);
                        }
                    }
                } catch (error) {
                    if (error.name !== 'AbortError') {
                        console.error('Error checking possible moves:', error);
                    }
                }
            }
        } catch (error) {
            console.error('Error in double activation cleanup:', error);
            this.isProcessing = false;
            this.isDoubleActivating = false;
        }
    }
  }

  // Add helper method to verify board state
  isBoardValid() {
    return this.tiles.every(row => 
        row && row.every(tile => 
            tile && typeof tile.getData === 'function'
        )
    );
  }

  async checkMatches(movedTile1, movedTile2) {
    this.isProcessing = true;

    const mergeGems = async (tile1, tile2) => {
      // Skip if tiles are already part of a double activation
      if (tile1.getData("inDoubleActivation") || tile2.getData("inDoubleActivation")) {
          return false;
      }

      const specialType1 = tile1.getData("special");
      const specialType2 = tile2.getData("special");
      
      const combinationResult = SpecialCombinations.findCombinationResult(specialType1, specialType2);

      if (combinationResult !== null) {
        const tile1Data = this.getTileData(tile1);
        const tile2Data = this.getTileData(tile2);

        const { matches, transformedTiles } = Combinations.checkCombinations(this.tiles);
        await Combinations.activateMergedGems(tile1, tile2, matches, this.tiles);
        EventBus.emit('validUserSwapAction');
        await this.removeMatches(matches, transformedTiles, [tile1, tile2]);
        if (combinationResult === CONSTANTS.BOMB_RESULTS.HXVX) {
          await this.doubleActivation(tile1Data, tile2Data);
        }
        return true;
      }
      return false;
    };

    // First, check for gem merging if two tiles were moved
    if (movedTile1 && movedTile2) {
      const merged = await mergeGems(movedTile1, movedTile2);
      if (merged) {
        // If gems were merged, we're done
        this.isProcessing = false;
        return;
      }
    }

    // If no gem merging occurred, proceed with regular matching
    const { matches, transformedTiles } = Combinations.checkCombinations(this.tiles);

    if (matches.length > 0) {
      if (movedTile2 && movedTile1) {
        EventBus.emit('validUserSwapAction');
      }
      await this.removeMatches(matches, transformedTiles);
    } else {
      if (movedTile2 && movedTile1) {
        // Swap back if no matches and no special powerup
        if (GlobalState.selectedPowerup) {
          const powerup = CONSTANTS.powerup[GlobalState.selectedPowerup.powerUpId];
          if (powerup.specialMove === 'swap') {
            EventBus.emit('powerup-used');
          } else {
            this.swapTiles(movedTile2, movedTile1, true);
          }
        } else {
          this.swapTiles(movedTile2, movedTile1, true);
        }
      }

      if (this.finalMatching && !this.isDoubleActivating) { // Add check for isDoubleActivating
        const specialTile = this.tiles.flat().find(tile => tile.getData("special"));
        if (specialTile) {
          utils.showToastInScene(this, "cleaning up special tiles...");
          await this.removeMatches([specialTile], 0);
        } else {
          this.scene.pause();
          this.checkBoardUpdateComplete();
          EventBus.emit("finalMatchingDone");
        }
      } else {
        this.isProcessing = false;
        this.startCheckForPossibleMatches(this.tiles);
      }
    }
  }

  async removeMatches(matches, transformedTiles, mergedTiles = []) {
    // First, handle special gems and add affected tiles to matches
    for (const tile of matches) {
      if (tile.getData("special") && !mergedTiles.includes(tile)) {
        await Combinations.activateSpecialGems(
          tile,
          matches,
          this.tiles,
          this.tweens,
          this.gameContainer
        );
      }
    }

    // Now filter out immovable tiles before destruction
    const validMatches = matches.filter(tile => !tile.getData('isImmovable'));
   
    // Handle regular tile destruction without event emission here
    this.updateScore(validMatches.length + transformedTiles, mergedTiles.length === 2);
    this.playPopSound();
   
    // Promisify the destruction process
    const destroyTile = (tile, index) => {
      return new Promise((resolve) => {
        if (!tile || tile.getData('isImmovable')) {
          return resolve();
        }

        // Only emit if stage requirements exist and tile hasn't been specially activated
        if (!tile.getData('specialActivated')) {
          const stageConfig = window.gameStageConfig;
          if (stageConfig && (stageConfig.targetGems || stageConfig.specialGems)) {
            EventBus.emit('tileDestroyed', {
              type: tile.getData('type'),
              special: tile.getData('special')
            });
          }
        }

        const row = tile.getData("row");
        const col = tile.getData("col");

        const delay = index * 30;

        const animSprite = this.add
          .sprite(tile.x + tile.width / 2, tile.y + tile.height / 2, "pop-anim")
          .setScale(1);
        animSprite.play("bubblePop");
        animSprite.on("animationcomplete", () => {
          animSprite.destroy();
        });

        if (tile.getData("special") && !mergedTiles.includes(tile)) {
          this.soundSpecialMatch.play();
        }

        if (tile.getData("smokeExplode")) {
          const explodeSprite = this.add
            .sprite(tile.x + tile.width / 2, tile.y + tile.height / 2, "match-explode-anim")
            .setScale(1);
          explodeSprite.play("smokeExplode");
          explodeSprite.on("animationcomplete", () => {
            explodeSprite.destroy();
          });
          this.gameContainer.add(explodeSprite);
        }

        this.gameContainer.add(animSprite);

        this.time.delayedCall(delay, () => {
          this.tiles[row][col] = null;
          tile.destroy();
          resolve();
        });
      });
    };

    // Sort matches by row for top-to-bottom destruction when merging
    const tilesToDestroy = mergedTiles.length === 2 
        ? [...validMatches].sort((a, b) => a.getData("row") - b.getData("row"))
        : validMatches;

    await Promise.all(tilesToDestroy.map((tile, index) => {
        if (mergedTiles.includes(tile)) {
            tile.setData("special", null);
        }
        this.mergeVFX.removeEffectsForTile(tile);
        return destroyTile(tile, index);
    }));

    this.fillEmptySpaces();
    this.mergeVFX.updateEmitters(this.tiles);
  }

  async fillEmptySpaces() {
    var self = this;
    const rows = this.tiles.length;
    const cols = this.tiles[0].length;
    const tileSize = this.tilesConfig.tileSize;
    const numTypes = this.gameSettings.numOfTypes;
    let promises = [];

    for (let col = 0; col < cols; col++) {
        let emptySpaces = []; // Track empty spaces in this column
        
        // First pass: collect empty spaces and move existing tiles down
        for (let row = rows - 1; row >= 0; row--) {
            const currentTile = this.tiles[row][col];
            
            // Skip immovable tiles
            if (currentTile && currentTile.getData('isImmovable')) {
                continue;
            }
            
            if (!currentTile) {
                emptySpaces.push(row);
            } else if (emptySpaces.length > 0) {
                // Move tile to the lowest empty space
                const newRow = emptySpaces.shift();
                this.tiles[newRow][col] = currentTile;
                this.tiles[row][col] = null;
                currentTile.setData("row", newRow);
                
                promises.push(
                    new Promise((resolve) => {
                        this.animateTileFall(
                            currentTile,
                            newRow * tileSize + self.tilesConfig.tilePadding / 2,
                            resolve
                        );
                    })
                );
                
                emptySpaces.push(row); // Add the vacated space to empty spaces
                emptySpaces.sort((a, b) => b - a); // Keep sorted bottom to top
            }
        }

        // Second pass: fill remaining empty spaces with new tiles
        for (const emptyRow of emptySpaces) {
            // Skip if there's an immovable tile
            const currentTile = this.tiles[emptyRow][col];
            if (currentTile && currentTile.getData('isImmovable')) {
                continue;
            }

            let type;
            let attempts = 0;
            const maxAttempts = 10;

            do {
                type = Phaser.Math.Between(0, numTypes - 1);
                attempts++;
            } while (this.wouldCauseMatch(emptyRow, col, type) && attempts < maxAttempts);

            const tile = this.add
                .sprite(
                    col * tileSize + self.tilesConfig.tilePadding / 2,
                    -tileSize,
                    "tiles",
                    type
                )
                .setOrigin(0)
                .setDepth(-1); // Set to negative depth to ensure it's below

            const newTileSize = self.tilesConfig.tileSize - self.tilesConfig.tilePadding;
            tile.setScale(newTileSize / 64);

            tile.setData({ 
                type, 
                row: emptyRow, 
                col, 
                fallAnimationComplete: false 
            }).setInteractive();
            
            this.input.setDraggable(tile);
            this.tiles[emptyRow][col] = tile;
            this.gameContainer.add(tile);
            this.gameContainer.sendToBack(tile); // Force tile to back of container

            promises.push(
                new Promise((resolve) => {
                    self.animateTileFall(
                        tile,
                        emptyRow * tileSize + self.tilesConfig.tilePadding / 2,
                        resolve
                    );
                })
            );
        }
    }

    try {
        await Promise.all(promises);
        await this.checkMatches();
        this.mergeVFX.updateEmitters(this.tiles);
        await this.checkBoardUpdateComplete();
    } catch (error) {
        console.error("Error during board update:", error);
    }
  }

  animateTileFall(tile, targetY, onComplete) {
    tile.setData('fallAnimationComplete', false); // Reset the flag
    this.tweens.add({
      targets: tile,
      y: targetY,
      duration: 100,
      ease: "Linear",
      onComplete: () => {
        tile.setData('fallAnimationComplete', true);
        if (onComplete) onComplete();
      },
    });
  }

  // reset board (due to no more matches)
  async resetBoard(matches) {
    this.playPopSound();
    // Promisify the destruction process
    const destroyTile = (tile, index) => {
      return new Promise((resolve) => {
        // Skip immovable tiles
        if (tile.getData('isImmovable')) {
          resolve();
          return;
        }

        const row = tile.getData("row");
        const col = tile.getData("col");

        const delay = index * 40;

        // Trigger bubble pop animation
        const animSprite = this.add
          .sprite(tile.x + tile.width / 2, tile.y + tile.height / 2, "pop-anim")
          .setScale(1);
        animSprite.play("bubblePop");
        animSprite.on("animationcomplete", () => {
          animSprite.destroy();
        });

        this.gameContainer.add(animSprite);

        // Destroy tile after delay
        this.time.delayedCall(delay, () => {
          this.tiles[row][col] = null;
          tile.destroy();
          resolve();
        });
      });
    };

    // Map destroyTile to each match and wait for all promises to resolve
    await Promise.all(
      matches.flatMap((subArray, subArrayIndex) =>
        subArray.map((element, elementIndex) =>
          destroyTile(element, subArrayIndex, elementIndex)
        )
      )
    );

    // After all animations and destructions are complete, fill empty spaces
    this.fillEmptySpaces();
  }

  handleSwipe(tile, direction) {
    const row = tile.getData("row");
    const col = tile.getData("col");
    let targetTile;

    if (direction === "right" && col < this.tiles[0].length - 1) {
      targetTile = this.tiles[row][col + 1];
    } else if (direction === "left" && col > 0) {
      targetTile = this.tiles[row][col - 1];
    } else if (direction === "down" && row < this.tiles.length - 1) {
      targetTile = this.tiles[row + 1][col];
    } else if (direction === "up" && row > 0) {
      targetTile = this.tiles[row - 1][col];
    }

    // Check if target tile exists and is not immovable
    if (targetTile && !targetTile.getData('isImmovable')) {
      this.swapTiles(tile, targetTile);
    } else if (targetTile && targetTile.getData('isImmovable')) {
      // Shake both tiles to indicate invalid move
      this.shakeTile(tile);
      this.shakeTile(targetTile);
    }
  }

  //Sound
  playPopSound() {
    // const popSounds = ["pop1"]; //, 'pop2', 'pop3', 'pop4'] // Array of pop sound keys
    // const randomPopSound = Phaser.Math.RND.pick(popSounds); // Random pop sound
    this.soundPop1.play();
  }

  // Method to shake a tile
  shakeTile(tile) {
    var self = this;
    this.tweens.add({
      targets: tile,
      x: tile.x + 5, // Shake distance
      duration: 50, // Shake duration
      yoyo: true, // Reverse the animation
      repeat: 1, // Number of shakes
      onComplete: () => {
        tile.x =
          tile.getData("col") * self.tilesConfig.tileSize +
          self.tilesConfig.tilePadding / 2; // Reset tile position
      },
    });
  }

  //UI Updates
  updateScore(matchScore, isGemMerge = false) {
    const scoreToAdd = isGemMerge ? matchScore * 2 : matchScore;
    this.score += scoreToAdd;
    EventBus.emit("updateScore", this.score);
  }

  async cleanupAndRefill() {
    // Remove destroyed tiles
    for (let row = 0; row < this.tiles.length; row++) {
      for (let col = 0; col < this.tiles[row].length; col++) {
        if (this.tiles[row][col] && this.tiles[row][col].getData("destroyed")) {
          this.tiles[row][col].destroy();
          this.tiles[row][col] = null;
        }
      }
    }

    // Fill empty spaces
    this.fillEmptySpaces();
    // Check for new matches
    await this.checkMatches();
    this.isProcessing = false;
  }

  shutdown() {
    // ... existing shutdown code
    this.mergeVFX.shutdown();  // Uncomment this line
  }

  getTileData(tile) {
    return {
      row: tile.getData("row"),
      col: tile.getData("col"),
      special: tile.getData("special")
    };
  }

  wouldCauseMatch(row, col, type) {
    // Check horizontally
    if (
      (col >= 2 &&
        this.tiles[row][col - 1] &&
        this.tiles[row][col - 2] &&
        this.tiles[row][col - 1].getData("type") === type &&
        this.tiles[row][col - 2].getData("type") === type) ||
      (col <= this.tiles[row].length - 3 &&
        this.tiles[row][col + 1] &&
        this.tiles[row][col + 2] &&
        this.tiles[row][col + 1].getData("type") === type &&
        this.tiles[row][col + 2].getData("type") === type)
    ) {
      return true;
    }
    
    // Check vertically
    if (
      row >= 2 &&
      this.tiles[row - 1][col] &&
      this.tiles[row - 2][col] &&
      this.tiles[row - 1][col].getData("type") === type &&
      this.tiles[row - 2][col].getData("type") === type
    ) {
      return true;
    }
    
    return false;
  }


}

export default function StartGame(containerId, stage) {
  const phaserGame = new Phaser.Game({
    type: Phaser.AUTO,
    width: 520,
    height: 520, // Increase height to accommodate score text
    parent: containerId,
    scene: [LoadingScene, MainScene],
    transparent: true,
    scale: {
      mode: Phaser.Scale.FIT,
      autoCenter: Phaser.Scale.CENTER_BOTH,
    },
    stage: stage,
  });

  return phaserGame;
}
