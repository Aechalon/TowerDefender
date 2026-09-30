import GameLogic from "./gameLogic";
import SpecialCombinations from "./specialCombinations";
import patterns from "./combination-patterns";
import CONSTANTS from "../../../statics/constants";
import { EventBus } from './EventBus';
const { spriteSheetMap } = CONSTANTS;

function markTile(tile, specialType) {
  if (tile.getData('isImmovable')) {
    return;
  }
  tile.setData("special", specialType);
  tile.setData('specialChecked', false);
  tile.setTexture(`combo-${tile.getData("type")}-${specialType}`);
  
  checkCreatedSpecialGem(tile);
}

function checkCombinations(tiles) {
  const { grouped, ungrouped: matchedTiles } = GameLogic.getUniqueMatches(tiles);
  let transformedTiles = 0;

  grouped.forEach((match) => {
    if (match.length > 3) {
      const validTiles = match.filter(tile => !tile.getData('isImmovable'));
      
      if (validTiles.length <= 3) {
        return;
      }

      let specialType;
      var tShapeLargeTile = null;
      
      if (validTiles.length >= 5) {
        const lShapeTile = validTiles.find((tile) => patterns.isLShape(tile, tiles).valid);
        if (lShapeTile) {
          specialType = spriteSheetMap.L_SHAPE_GEM.specialType;
        }
        const tShapeTile = validTiles.find((tile) => patterns.isTShape(tile, tiles).valid);
        if (tShapeTile) {
          specialType = spriteSheetMap.T_SHAPE_GEM.specialType;
        }
        tShapeLargeTile = validTiles.find((tile) => patterns.isTShapeLarge(tile, tiles).valid);
        if (tShapeLargeTile) {
          specialType = spriteSheetMap.T_SHAPE_GEM_LARGE.specialType;
        }
      }

      const isHorizontal = validTiles.every(
        (tile, index, array) => tile.getData("row") === array[0].getData("row")
      );
      const isVertical = validTiles.every(
        (tile, index, array) => tile.getData("col") === array[0].getData("col")
      );

      if (validTiles.length > 4 && (isHorizontal || isVertical) && !tShapeLargeTile) {
        specialType = spriteSheetMap.CROSS_GEM.specialType;
      } else if (isHorizontal) {
        specialType = spriteSheetMap.HORIZONTAL_GEM.specialType;
      } else if (isVertical) {
        specialType = spriteSheetMap.VERTICAL_GEM.specialType;
      }
    

      const nonSpecialTiles = validTiles.filter((tile) => !tile.getData("special") && !tile.getData('isImmovable'));
      if (nonSpecialTiles.length > 0) {
        markTile(nonSpecialTiles[0], specialType);
      }

      const index = matchedTiles.findIndex((tile) => tile === match[0]);
      if (index !== -1) {
        matchedTiles.splice(index, 1);
      }
      transformedTiles++;
    }
  });

  return { matches: matchedTiles, transformedTiles };
}

const activateMergedGems = async (tile1, tile2, matches, tiles, scene) => {
  const { special1, special2 } = SpecialCombinations.getSpecialTypes(tile1, tile2);
  const colorType = SpecialCombinations.getColorType(tile1, tile2);
  const lineType = SpecialCombinations.getLineType(tile1, tile2);
  const { row, col } = SpecialCombinations.getPosition(tile1);
  
  const combinationResult = SpecialCombinations.findCombinationResult(special1, special2);

  const combinationFunctions = {
    0: () => SpecialCombinations.activateVVBomb(row, col, tiles, matches),
    1: () => SpecialCombinations.activateLLBomb(row, col, tiles, matches),
    2: () => SpecialCombinations.activateCCXXBomb(tiles, matches),
    3: () => SpecialCombinations.activateLXBomb(row, col, tiles, matches),
    4: () => SpecialCombinations.activateCXBomb(colorType, tiles, matches),
    5: () => SpecialCombinations.activateHCVCBomb(colorType, lineType, tiles, matches),
    6: () => SpecialCombinations.activateHLVLBomb(row, col, lineType, tiles, matches),
    7: () => SpecialCombinations.activateHXVXBomb(row, col, tiles, matches),
    8: () => SpecialCombinations.activateCLBomb(row, col, tiles, matches),
  };

  const activateFunction = combinationFunctions[combinationResult] || (() => {});
  await activateFunction();
};

const activateSpecialGems = async (tile, matches, tiles, tweens) => {
  const specialType = tile.getData("special");
  const row = tile.getData("row");
  const col = tile.getData("col");
  
  if (specialType) {
    const stageConfig = window.gameStageConfig;
    if (stageConfig && stageConfig.specialGems) {
      tile.setData('specialActivated', true);
    }
    flashSpecialGem(specialType, row, col, tiles, tweens);
  }

  const addTileToMatches = (targetTile) => {
    if (targetTile && !targetTile.getData('isImmovable')) {
      targetTile.setData("smokeExplode", true);
      if (!matches.includes(targetTile)) {
        matches.push(targetTile);
      }
    }
  };

  if (specialType === spriteSheetMap.HORIZONTAL_GEM.specialType) {
    for (let c = 0; c < tiles[row].length; c++) {
      addTileToMatches(tiles[row][c]);
    }
  } else if (specialType === spriteSheetMap.VERTICAL_GEM.specialType) {
    for (let r = 0; r < tiles.length; r++) {
      addTileToMatches(tiles[r][col]);
    }
  } else if (specialType === spriteSheetMap.CROSS_GEM.specialType) {
    // Horizontal line
    for (let c = 0; c < tiles[row].length; c++) {
      addTileToMatches(tiles[row][c]);
    }
    // Vertical line
    for (let r = 0; r < tiles.length; r++) {
      addTileToMatches(tiles[r][col]);
    }
  } else if (specialType === spriteSheetMap.L_SHAPE_GEM.specialType || 
             specialType === spriteSheetMap.T_SHAPE_GEM.specialType) {
    for (let r = Math.max(0, row - 1); r <= Math.min(tiles.length - 1, row + 1); r++) {
      for (let c = Math.max(0, col - 1); c <= Math.min(tiles[r].length - 1, col + 1); c++) {
        addTileToMatches(tiles[r][c]);
      }
    }
  } else if (specialType === spriteSheetMap.T_SHAPE_GEM_LARGE.specialType) {
    const bombType = tile.getData("type");
    for (let r = 0; r < tiles.length; r++) {
      for (let c = 0; c < tiles[r].length; c++) {
        const targetTile = tiles[r][c];
        if (targetTile && targetTile.getData("type") === bombType) {
          addTileToMatches(targetTile);
        }
      }
    }
  } else if (specialType === spriteSheetMap.DESTROY_SINGLE_TILE) {
    addTileToMatches(tile);
  }
};

const flashSpecialGem = (type, row, col, tiles, tweens) => {
  const tilesToFlash = [];

  tilesToFlash.forEach((tile) => {
    tweens.add({
      targets: tile,
      alpha: 0,
      duration: 100,
      yoyo: true,
      repeat: 3,
    });
  });
};

function checkCreatedSpecialGem(tile) {
  if (!tile || tile.getData('isImmovable')) return;
  
  const specialType = tile.getData("special");
  if (!specialType || tile.getData('specialChecked')) return;

  const specialTypeMap = {
    [spriteSheetMap.HORIZONTAL_GEM.specialType]: 'horizontal',
    [spriteSheetMap.VERTICAL_GEM.specialType]: 'vertical',
    [spriteSheetMap.L_SHAPE_GEM.specialType]: 'l-shape',
    [spriteSheetMap.T_SHAPE_GEM_LARGE.specialType]: 't-shape',
  //  [spriteSheetMap.T_SHAPE_GEM_LARGE.specialType]: 't-shape-large',
    [spriteSheetMap.CROSS_GEM.specialType]: 'cross'
  };
  
  const uiType = specialTypeMap[specialType];
  if (uiType && window.gameStageConfig && window.gameStageConfig.specialGems) {
    const gemId = `${tile.getData("row")}-${tile.getData("col")}-${Date.now()}`;
    const colorType = parseInt(tile.getData('type'));
    
    // Check if this special gem type is required in the stage config
    const stageSpecialGems = window.gameStageConfig.specialGems;
    const specialRequirement = stageSpecialGems[uiType];
    
    // Only emit if this special gem type is required in the stage
    if (specialRequirement) {
      // Check if the colors match for all special gem types
      const requiredColor = specialRequirement.color;
      const colorsMatch = requiredColor === undefined || colorType === requiredColor;

      if (colorsMatch) {
        // Get current count for this special gem type
        const currentCount = specialRequirement.currentCount || 0;
        
        // Only emit if we haven't met the requirement yet
        if (currentCount < specialRequirement.count) {
          EventBus.emit('specialGemCreated', {
            type: uiType,
            color: colorType,
            gemId
          });
          
          tile.setData('specialChecked', true);
          tile.setData('gemId', gemId);
        }
      }
    }
  }
}

export default {
  markTile,
  checkCombinations,
  activateSpecialGems,
  activateMergedGems,
  spriteSheetMap,
  checkCreatedSpecialGem
};
