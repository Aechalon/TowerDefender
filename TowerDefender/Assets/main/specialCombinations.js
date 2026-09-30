import CONSTANTS from "../../../statics/constants";
const { spriteSheetMap } = CONSTANTS;
import Combinations from "./combinations";
const mergeComboSheet = {
    VV_BOMB: {
      components: [spriteSheetMap.VERTICAL_GEM, spriteSheetMap.VERTICAL_GEM],
      result: 0
    },  
    LL_BOMB: {
      components: [spriteSheetMap.L_SHAPE_GEM, spriteSheetMap.L_SHAPE_GEM],
      result: 1
    },
    CC_BOMB: {  
      components: [spriteSheetMap.CROSS_GEM, spriteSheetMap.CROSS_GEM],
      result: 2
    },
    XX_BOMB: {
      components: [spriteSheetMap.T_SHAPE_GEM_LARGE, spriteSheetMap.T_SHAPE_GEM_LARGE],
      result: 2
    },
    LX_BOMB: {
      components: [spriteSheetMap.L_SHAPE_GEM, spriteSheetMap.CROSS_GEM],
      result: 3
    },
    CX_BOMB: {
      components: [spriteSheetMap.T_SHAPE_GEM_LARGE, spriteSheetMap.CROSS_GEM],
      result: 4
    },
    HCVC_BOMB: {
      components: [
      [spriteSheetMap.HORIZONTAL_GEM, spriteSheetMap.T_SHAPE_GEM_LARGE],
      [spriteSheetMap.VERTICAL_GEM, spriteSheetMap.T_SHAPE_GEM_LARGE]],
      result: 5
    },
    HLVL_BOMB: {
      components: [
      [spriteSheetMap.HORIZONTAL_GEM, spriteSheetMap.L_SHAPE_GEM],
      [spriteSheetMap.VERTICAL_GEM, spriteSheetMap.L_SHAPE_GEM]],
      result: 6
    },
    HXVX_BOMB: {
      components: [
      [spriteSheetMap.VERTICAL_GEM, spriteSheetMap.CROSS_GEM],
      [spriteSheetMap.HORIZONTAL_GEM, spriteSheetMap.CROSS_GEM]],
      result: 7
    },
    CL_BOMB: {
      components: [spriteSheetMap.T_SHAPE_GEM_LARGE, spriteSheetMap.L_SHAPE_GEM],
      result: 8
    },
    DEFAULT: {
      components: [],
      result: 0
    }
  
  };
  

  const activateVVBomb = (row, col, tiles, matches) => {
    const type1 = tiles[row][col].getData("special");
    const type2 = tiles[row][col === 0 ? 1 : col - 1].getData("special");

    if (type1 === spriteSheetMap.VERTICAL_GEM.specialType && type2 === spriteSheetMap.VERTICAL_GEM.specialType) {
      // Activate 3 columns
      activateArea(0, tiles.length - 1, Math.max(0, col - 1), Math.min(tiles[0].length - 1, col + 1), tiles, matches);
    } else if (type1 === spriteSheetMap.HORIZONTAL_GEM.specialType && type2 === spriteSheetMap.HORIZONTAL_GEM.specialType) {
      // Activate 3 rows
      activateArea(Math.max(0, row - 1), Math.min(tiles.length - 1, row + 1), 0, tiles[0].length - 1, tiles, matches);
    } else {
      // Default behavior (cross shape)
      activateArea(row - 1, row + 1, 0, tiles[0].length - 1, tiles, matches);
      activateArea(0, tiles.length - 1, col - 1, col + 1, tiles, matches);
    }
  };
  
  const activateLLBomb = (row, col, tiles, matches) => {
    activateArea(row - 3, row + 2, col - 3, col + 2, tiles, matches);
  };
  
  const activateCCXXBomb = (tiles, matches) => {
    activateArea(0, tiles.length - 1, 0, tiles[0].length - 1, tiles, matches);
  };
  
  const activateLXBomb = async (row, col, tiles, matches) => {
    const affectedTiles = [];
    markAreaWithSpecialGem(row - 1, row + 1, 0, tiles[0].length - 1, tiles, affectedTiles, spriteSheetMap.L_SHAPE_GEM.specialType);
    markAreaWithSpecialGem(0, tiles.length - 1, col - 1, col + 1, tiles, affectedTiles, spriteSheetMap.L_SHAPE_GEM.specialType);
    
    // Add delay before detonation
    await new Promise(resolve => setTimeout(resolve, 300));
    
    detonateSpecialGems(affectedTiles, tiles, matches);
  };
  
  const activateCXBomb = async (colorType, tiles, matches) => {
    const affectedTiles = markTilesOfColor(colorType, tiles, spriteSheetMap.CROSS_GEM.specialType);
    
    // Add delay before detonation
    await new Promise(resolve => setTimeout(resolve, 300));
    
    for (const tile of affectedTiles) {
      await detonateCrossBomb(tile, matches, tiles);
    }
  };
  
  const activateHCVCBomb = async (colorType, lineType, tiles, matches) => {
    const affectedTiles = markTilesOfColor(colorType, tiles, lineType);
    
    // Add delay before detonation
    await new Promise(resolve => setTimeout(resolve, 300));
    
    detonateLineBombs(affectedTiles, lineType, tiles, matches);
  };
  
  const activateHLVLBomb = (row, col, lineType, tiles, matches) => {
    if (lineType === spriteSheetMap.HORIZONTAL_GEM.specialType) {
      activateArea(row - 1, row + 1, 0, tiles[0].length - 1, tiles, matches);
    } else {
      activateArea(0, tiles.length - 1, col - 1, col + 1, tiles, matches);
    }
  };
  
  const activateHXVXBomb = async (row, col, tiles, matches) => {

    // Clear 3 rows and 3 columns centered on the gem
    for (let r = Math.max(0, row - 1); r <= Math.min(tiles.length - 1, row + 1); r++) {
      for (let c = 0; c < tiles[r].length; c++) {
        activateTile(r, c, tiles, matches);
      }
    }
    
    for (let r = 0; r < tiles.length; r++) {
      for (let c = Math.max(0, col - 1); c <= Math.min(tiles[r].length - 1, col + 1); c++) {
        activateTile(r, c, tiles, matches);
      }
    }
  };
  
  const activateCLBomb = async (row, col, tiles, matches) => {
    const lBombColor = tiles[row][col].getData("type");

    // Convert matching color tiles to L-bombs and collect them
    const lBombs = tiles.flat().filter(tile => {
      if (tile && tile.getData("type") === lBombColor) {
        Combinations.markTile(tile, spriteSheetMap.L_SHAPE_GEM.specialType);
        matches.push(tile);
        return true;
      }
      return false;
    });

    // Add delay before detonation
    await new Promise(resolve => setTimeout(resolve, 300));

    // Detonate all L-bombs
    for (const tile of lBombs) {
      const r = tile.getData("row");
      const c = tile.getData("col");
      activateArea(r - 1, r + 1, c - 1, c + 1, tiles, matches);
      // Add a small delay between each L-bomb detonation
      await new Promise(resolve => setTimeout(resolve, 50));
    }
  };
  
  // Helper functions
  const activateArea = (startRow, endRow, startCol, endCol, tiles, matches) => {
    for (let r = Math.max(0, startRow); r <= Math.min(tiles.length - 1, endRow); r++) {
      for (let c = Math.max(0, startCol); c <= Math.min(tiles[r].length - 1, endCol); c++) {
        activateTile(r, c, tiles, matches);
      }
    }
  };
  
  const activateTile = (r, c, tiles, matches) => {
    if (tiles[r][c]) {
      tiles[r][c].setData("smokeExplode", true);
      if (!matches.includes(tiles[r][c])) matches.push(tiles[r][c]);
    }
  };
  
  const markAreaWithSpecialGem = (startRow, endRow, startCol, endCol, tiles, affectedTiles, specialType) => {
    for (let r = Math.max(0, startRow); r <= Math.min(tiles.length - 1, endRow); r++) {
      for (let c = Math.max(0, startCol); c <= Math.min(tiles[r].length - 1, endCol); c++) {
        if (tiles[r][c] && !affectedTiles.includes(tiles[r][c])) {
          Combinations.markTile(tiles[r][c], specialType);
          affectedTiles.push(tiles[r][c]);
        }
      }
    }
  };
  
  const markTilesOfColor = (colorType, tiles, specialType) => {
    const affectedTiles = [];
    for (let r = 0; r < tiles.length; r++) {
      for (let c = 0; c < tiles[r].length; c++) {
        if (tiles[r][c] && tiles[r][c].getData("type") === colorType) {
          Combinations.markTile(tiles[r][c], specialType);
          affectedTiles.push(tiles[r][c]);
        }
      }
    }
    return affectedTiles;
  };
  
  const detonateSpecialGems = (affectedTiles, tiles, matches) => {
    affectedTiles.forEach(tile => {
      const tileRow = tile.getData("row");
      const tileCol = tile.getData("col");
      activateArea(tileRow - 1, tileRow + 1, tileCol - 1, tileCol + 1, tiles, matches);
    });
  };
  
  const detonateLineBombs = (affectedTiles, lineType, tiles, matches) => {
    affectedTiles.forEach(tile => {
      const row = tile.getData("row");
      const col = tile.getData("col");
      if (lineType === spriteSheetMap.HORIZONTAL_GEM.specialType) {
        activateArea(row, row, 0, tiles[row].length - 1, tiles, matches);
      } else {
        activateArea(0, tiles.length - 1, col, col, tiles, matches);
      }
    });
  };
  
  const findCombinationResult = (type1, type2) => {
    // If either type is undefined, return null to indicate no valid combination
    if (!type1 || !type2) {
      return null;
    }

    // Check if the combination exists in mergeComboSheet
    for (const [_, combo] of Object.entries(mergeComboSheet)) {
      const comps = combo.components;
      if (Array.isArray(comps[0])) {
        // Handle OR conditions
        for (const compSet of comps) {
          if (compSet[0] && compSet[1] && 
              ((compSet[0].specialType === type1 && compSet[1].specialType === type2) ||
               (compSet[0].specialType === type2 && compSet[1].specialType === type1))) {
            return combo.result;
          }
        }
      } else if (comps[0] && comps[1]) {
        // Handle single condition
        if ((comps[0].specialType === type1 && comps[1].specialType === type2) ||
            (comps[0].specialType === type2 && comps[1].specialType === type1)) {
          return combo.result;
        }
      }
    }

    // If no valid combination is found, return null
    return null;
  };
  
  const detonateCrossBomb = async (tile, matches, tiles) => {
    const row = tile.getData("row");
    const col = tile.getData("col");
  
    // Detonate horizontally
    for (let c = 0; c < tiles[row].length; c++) {
      if (tiles[row][c]) {
        tiles[row][c].setData("smokeExplode", true);
        if (!matches.includes(tiles[row][c])) matches.push(tiles[row][c]);
      }
    }
  
    // Detonate vertically
    for (let r = 0; r < tiles.length; r++) {
      if (tiles[r][col]) {
        tiles[r][col].setData("smokeExplode", true);
        if (!matches.includes(tiles[r][col])) matches.push(tiles[r][col]);
      }
    }
  
    // Add a small delay for visual effect
    await new Promise(resolve => setTimeout(resolve, 100));
  };

  const getSpecialTypes = (tile1, tile2) => {
    return {
      special1: tile1.getData("special"),
      special2: tile2.getData("special")
    };
  };
  
  const getColorType = (tile1, tile2) => {
    return tile1.getData("special") === spriteSheetMap.T_SHAPE_GEM_LARGE.specialType
      ? tile2.getData("type")
      : tile1.getData("type");
  };
  
  const getLineType = (tile1, tile2) => {
    const isHorizontal = tile1.getData("special") === spriteSheetMap.HORIZONTAL_GEM.specialType || 
                         tile2.getData("special") === spriteSheetMap.HORIZONTAL_GEM.specialType;
    return isHorizontal ? spriteSheetMap.HORIZONTAL_GEM.specialType : spriteSheetMap.VERTICAL_GEM.specialType;
  };
  
  const getPosition = (tile) => {
    return {
      row: tile.getData("row"),
      col: tile.getData("col")
    };
  };
  
  export default {
    findCombinationResult,
    detonateCrossBomb,
    getSpecialTypes,
    getColorType,
    getLineType,
    getPosition,
    mergeComboSheet,
    activateVVBomb,
    activateLLBomb,
    activateCCXXBomb,
    activateLXBomb,
    activateCXBomb,
    activateHCVCBomb,
    activateHLVLBomb,
    activateHXVXBomb,
    activateCLBomb,
  };


  




