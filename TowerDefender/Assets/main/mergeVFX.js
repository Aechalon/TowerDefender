import SpecialCombinations from './specialCombinations';

class MergeVFX {
  constructor(scene) {
    this.scene = scene;
    this.isEffectsApplied = false;  // Add this flag
    this.emitters = new Map();
    this.lightningAnimations = new Map();
    this.mergeAnimations = new Map();
    // Removed: this.vibrationAnimations = new Map();
  }

  createEmitter(tile) {
    // Comment out or remove the glow effect creation
    /*
    const centerX = tile.x + tile.width / 2;
    const centerY = tile.y + tile.height / 2;

    const glow = this.scene.add.sprite(centerX, centerY, 'glow');
    glow.setScale(0.5);
    glow.setAlpha(0.5);

    this.scene.tweens.add({
      targets: glow,
      alpha: 0,
      scale: 0.7,
      duration: 1000,
      yoyo: true,
      repeat: -1
    });
    
    this.emitters.set(tile, glow);
    return glow;
    */
  }

  createLightningAnimation(tile1, tile2) {
    const startX = tile1.x + tile1.width / 2;
    const startY = tile1.y + tile1.height / 2;
    const endX = tile2.x + tile2.width / 2;
    const endY = tile2.y + tile2.height / 2;

    const midX = (startX + endX) / 2;
    const midY = (startY + endY) / 2;

    const lightning = this.scene.add.sprite(midX, midY, 'lightningFX');
    
    // Calculate the angle and distance between the tiles
    const angle = Phaser.Math.Angle.Between(startX, startY, endX, endY);
    const distance = Phaser.Math.Distance.Between(startX, startY, endX, endY);

    // Set the lightning rotation and scale
    lightning.setRotation(angle);
    lightning.setScale(distance / lightning.width, 0.5); // Adjust the height as needed

    const animKey = `lightning-${tile1.getData('row')}-${tile1.getData('col')}-${tile2.getData('row')}-${tile2.getData('col')}`;

    // Check if the animation already exists
    if (!this.scene.anims.exists(animKey)) {
      this.scene.anims.create({
        key: animKey,
        frames: this.scene.anims.generateFrameNumbers('lightningFX', { start: 0, end: 7 }),
        frameRate: 12,
        repeat: -1
      });
    }

    lightning.play(animKey);

    this.lightningAnimations.set(`${tile1.getData('row')}-${tile1.getData('col')}`, lightning);
  }

  removeEmitter(tile) {
    const emitter = this.emitters.get(tile);
    if (emitter) {
      emitter.destroy();
      this.emitters.delete(tile);
    }
  }

  updateEmitters(tiles, scene) {
    // Remove all existing animations
    this.shutdown();
    
    // Apply effects immediately
    this.applyEffects(tiles);
  }


  applyEffects(tiles) {
    for (let row = 0; row < tiles.length; row++) {
      for (let col = 0; col < tiles[row].length; col++) {
        const tile = tiles[row][col];
        if (tile && tile.getData('special') && this.canTileBeMerged(tile, tiles)) {
          const mergableTile = this.findMergableTile(tile, tiles);
          if (mergableTile) {
            this.createEmitter(tile);
            this.createMergeAnimation(tile);
            this.createLightningAnimation(tile, mergableTile);
          }
        }
      }
    }
  }

  createMergeAnimation(tile) {
    const mergeAnim = this.scene.add.sprite(tile.x + tile.width / 2, tile.y + tile.height / 2, 'mergeGemFX');
    
    const animKey = `mergeGem-${tile.getData('row')}-${tile.getData('col')}`;

    if (!this.scene.anims.exists(animKey)) {
      this.scene.anims.create({
        key: animKey,
        frames: this.scene.anims.generateFrameNumbers('mergeGemFX', { start: 0, end: 7 }),
        frameRate: 12,
        repeat: -1
      });
    }

    mergeAnim.play(animKey);
    mergeAnim.setScale(tile.scale);

    this.mergeAnimations.set(`${tile.getData('row')}-${tile.getData('col')}`, mergeAnim);
  }

  findMergableTile(tile, tiles) {
    const row = tile.getData('row');
    const col = tile.getData('col');
    const directions = [[-1, 0], [1, 0], [0, -1], [0, 1]]; // up, down, left, right

    for (const [dx, dy] of directions) {
      const newRow = row + dx;
      const newCol = col + dy;
      if (this.isValidPosition(newRow, newCol, tiles)) {
        const adjacentTile = tiles[newRow][newCol];
        if (adjacentTile && this.canMerge(tile, adjacentTile)) {
          return adjacentTile;
        }
      }
    }
    return null;
  }

  canTileBeMerged(tile, tiles) {
    const row = tile.getData('row');
    const col = tile.getData('col');
    const directions = [[-1, 0], [1, 0], [0, -1], [0, 1]]; // up, down, left, right

    for (const [dx, dy] of directions) {
      const newRow = row + dx;
      const newCol = col + dy;
      if (this.isValidPosition(newRow, newCol, tiles)) {
        const adjacentTile = tiles[newRow][newCol];
        if (adjacentTile && this.canMerge(tile, adjacentTile)) {
          return true;
        }
      }
    }
    return false;
  }

  isValidPosition(row, col, tiles) {
    return row >= 0 && row < tiles.length && col >= 0 && col < tiles[0].length;
  }

  canMerge(tile1, tile2) {
    const special1 = tile1.getData('special');
    const special2 = tile2.getData('special');
    return SpecialCombinations.findCombinationResult(special1, special2) !== null;
  }

  shutdown() {
    this.emitters.forEach((emitter) => emitter.destroy());
    this.emitters.clear();
    this.lightningAnimations.forEach((lightning) => {
      const animKey = lightning.anims.currentAnim.key;
      lightning.destroy();
      if (this.scene.anims.exists(animKey)) {
        this.scene.anims.remove(animKey);
      }
    });
    this.lightningAnimations.clear();
    this.mergeAnimations.forEach((mergeAnim) => {
      const animKey = mergeAnim.anims.currentAnim.key;
      mergeAnim.destroy();
      if (this.scene.anims.exists(animKey)) {
        this.scene.anims.remove(animKey);
      }
    });
    this.mergeAnimations.clear();
  }

  removeEffectsForTile(tile) {
    const key = `${tile.getData('row')}-${tile.getData('col')}`;
    
    // Remove emitter
    const emitter = this.emitters.get(key);
    if (emitter) {
      emitter.destroy();
      this.emitters.delete(key);
    }

    // Remove lightning animation
    const lightning = this.lightningAnimations.get(key);
    if (lightning) {
      lightning.destroy();
      this.lightningAnimations.delete(key);
    }

    // Remove merge animation
    const mergeAnim = this.mergeAnimations.get(key);
    if (mergeAnim) {
      mergeAnim.destroy();
      this.mergeAnimations.delete(key);
    }
  }

  async playMergeAnimation(tile1, tile2) {
    const centerX = (tile1.x + tile2.x) / 2 + tile1.width / 2;
    const centerY = (tile1.y + tile2.y) / 2 + tile1.height / 2;

    // Create custom images for each tile
    const animTile1 = this.createCustomTileSprite(tile1);
    const animTile2 = this.createCustomTileSprite(tile2);

    // Hide the original tiles
    tile1.setAlpha(0);
    tile2.setAlpha(0);

    // Move tiles upwards
    await Promise.all([
      this.moveTileUp(animTile1),
      this.moveTileUp(animTile2)
    ]);

    // Move tiles to center and blend
    await this.moveAndBlendTiles(animTile1, animTile2, centerX, centerY);

    // Explode effect
    this.createExplosionEffect(centerX, centerY);

    // Remove animation images
    animTile1.destroy();
    animTile2.destroy();

    // Show the original tiles again
    tile1.setAlpha(1);
    tile2.setAlpha(1);
  }

  moveTileUp(tile) {
    return new Promise(resolve => {
      this.scene.tweens.add({
        targets: tile,
        y: tile.y - 20, // Move 20 pixels up
        duration: 300,
        ease: 'Power2',
        onComplete: resolve
      });
    });
  }

  moveAndBlendTiles(tile1, tile2, centerX, centerY) {
    return new Promise(resolve => {
      this.scene.tweens.add({
        targets: [tile1, tile2],
        x: centerX,
        y: centerY,
        alpha: { start: 1, to: 0.5 },
        duration: 500,
        ease: 'Power2',
        onComplete: () => {
          this.scene.tweens.add({
            targets: [tile1, tile2],
            alpha: 0,
            duration: 300,
            onComplete: resolve
          });
        }
      });
    });
  }

  createExplosionEffect(x, y) {
    const particles = this.scene.add.particles(x, y, 'particle', {
      speed: { min: 100, max: 200 },
      angle: { min: 0, max: 360 },
      scale: { start: 0.5, end: 0 },
      blendMode: 'ADD',
      lifespan: 800,
      gravityY: 0,
      quantity: 50
    });

    this.scene.time.delayedCall(800, () => {
      particles.destroy();
    });
  }

  createCustomTileSprite(tile) {
    const frame = tile.frame;
    const customTile = this.scene.add.image(
      tile.x + tile.width / 2,
      tile.y + tile.height / 2,
      frame.texture.key,
      frame.name
    ).setScale(tile.scaleX, tile.scaleY);
    return customTile;
  }
}

export default MergeVFX;
