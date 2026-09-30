import patterns from './combination-patterns';

// gameLogic.js
function cloneTiles(tiles) {
  return tiles.map(row =>
    row.map(tile => {
      if (!tile) return null;
      return {
        type: tile.getData('type'),
        row: tile.getData('row'),
        col: tile.getData('col'),
        isImmovable: tile.getData('isImmovable'),
        sprite: tile // Reference to the original Phaser sprite
      };
    })
  );
}
function checkForPossibleMatches(_tiles) {
  const tiles = cloneTiles(_tiles);
  const rows = tiles.length;
  const cols = tiles[0].length;
  let movesAvailable = false;

  const tempSwapTiles = (tile1, tile2) => {
    if (!tile1 || !tile2 || tile1.isImmovable || tile2.isImmovable) {
      return;
    }
    
    const row1 = tile1.row;
    const col1 = tile1.col;
    const row2 = tile2.row;
    const col2 = tile2.col;

    [tiles[row1][col1], tiles[row2][col2]] = [tiles[row2][col2], tiles[row1][col1]];

    tiles[row1][col1].row = row1;
    tiles[row1][col1].col = col1;
    tiles[row2][col2].row = row2;
    tiles[row2][col2].col = col2;
  };

  const revertTempChanges = (tile1, tile2) => {
    tempSwapTiles(tile1, tile2);
  };

  const checkMatchesWithoutVisualUpdate = (tile1, tile2) => {
    if (!tile1 || !tile2 || tile1.isImmovable || tile2.isImmovable) {
      return;
    }
    
    tempSwapTiles(tile1, tile2);
    const { ungrouped: matches } = getUniqueMatches(tiles, false);
    revertTempChanges(tile1, tile2);
    if (matches.length > 0) {
      movesAvailable = matches.map(match => match.sprite);
    }
  };

  for (let row = 0; row < rows && !movesAvailable; row++) {
    for (let col = 0; col < cols && !movesAvailable; col++) {
      if (tiles[row][col] && tiles[row][col].isImmovable) continue;
      
      if (col < cols - 1 && !movesAvailable) {
        checkMatchesWithoutVisualUpdate(tiles[row][col], tiles[row][col + 1]);
      }
      if (col > 0 && !movesAvailable) {
        checkMatchesWithoutVisualUpdate(tiles[row][col], tiles[row][col - 1]);
      }
      if (row < rows - 1 && !movesAvailable) {
        checkMatchesWithoutVisualUpdate(tiles[row][col], tiles[row + 1][col]);
      }
      if (row > 0 && !movesAvailable) {
        checkMatchesWithoutVisualUpdate(tiles[row][col], tiles[row - 1][col]);
      }
    }
  }
  return movesAvailable;
}
// gameLogic.js

function getUniqueMatches(tiles, isSprite = true) {
  const rows = tiles.length;
  const cols = tiles[0].length;
  const matchedTiles = new Set();
  let longestMatch = [];
  const matches = [];

  const getTileType = (tile, isSprite) => {
    if (!tile) return -999;
    if (isSprite ? tile.getData('isImmovable') : tile.isImmovable) return -999;
    return isSprite ? tile.getData('type') : tile.type;
  };

  const findMatchesInDirection = (startRow, startCol, rowIncrement, colIncrement, tiles, isSprite) => {
    let matchGroup = [];
    let currentRow = startRow;
    let currentCol = startCol;
    let matchLength = 1;

    const startTile = tiles[startRow][startCol];
    if (!startTile || (isSprite ? startTile.getData('isImmovable') : startTile.isImmovable)) {
      return;
    }

    while (currentRow >= 0 && currentRow < rows && currentCol >= 0 && currentCol < cols) {
      const currentTile = tiles[currentRow][currentCol];
      const nextRow = currentRow + rowIncrement;
      const nextCol = currentCol + colIncrement;

      if (
        nextRow < 0 ||
        nextRow >= rows ||
        nextCol < 0 ||
        nextCol >= cols ||
        !currentTile ||
        !tiles[nextRow][nextCol] ||
        getTileType(currentTile, isSprite) !== getTileType(tiles[nextRow][nextCol], isSprite)
      ) {
        if (matchLength >= 3) {
          const validTiles = [];
          for (let i = 0; i < matchLength; i++) {
            const tile = tiles[currentRow - i * rowIncrement][currentCol - i * colIncrement];
            if (tile && !(isSprite ? tile.getData('isImmovable') : tile.isImmovable)) {
              validTiles.push(tile);
            }
          }

          if (validTiles.length >= 3) {
            validTiles.forEach(tile => matchedTiles.add(tile));
            matchGroup = validTiles;
            
            if (matchGroup.length > longestMatch.length) {
              longestMatch = matchGroup;
            }
            matches.push(matchGroup);
          }
        }
        matchLength = 1;
        matchGroup = [];
      } else {
        matchLength++;
      }

      currentRow = nextRow;
      currentCol = nextCol;
    }
  };

  // Iterate over each tile to find matches in both horizontal and vertical directions
  for (let row = 0; row < rows; row++) {
    for (let col = 0; col < cols; col++) {
      if (col < cols - 2) findMatchesInDirection(row, col, 0, 1, tiles, isSprite); // Horizontal
      if (row < rows - 2) findMatchesInDirection(row, col, 1, 0, tiles, isSprite); // Vertical
    }
  }

  var LShapeMatch = [];
  var TShapeMatch = [];
  var TShapeLargeMatch = [];

  const combineTiles = (tiles, matches, isSprite = true) => {
    const combinedTiles = []; // Store combined tiles to avoid duplication
    const tilesByType = {}; // Object to store tiles grouped by type
  
    // Collect unique tile types
    for (const matchGroup of matches) {
      for (const tile of matchGroup) {
        const tileType = isSprite ? tile.getData('type') : tile.type ;
        if (!tilesByType[tileType]) {
          tilesByType[tileType] = [];
        }
        tilesByType[tileType].push(tile);
      }
    }

    // Check patterns for each type
    for (const type in tilesByType) {
      const typeTiles = tilesByType[type];

      for (const tile of typeTiles) {
        // TODO: refactor
        const isLShape = patterns.isLShape(tile, tiles, isSprite);
        if (isLShape.valid) {
          LShapeMatch = isLShape.tiles;
        }
        const isTShape = patterns.isTShape(tile, tiles, isSprite);
        if (isTShape.valid) {
          TShapeMatch = isTShape.tiles;
        }
        const isTShapeLarge = patterns.isTShapeLarge(tile, tiles, isSprite);
        if (isTShapeLarge.valid) {
          TShapeLargeMatch = isTShapeLarge.tiles;
        }
      }
    }

    return combinedTiles;
  };
  combineTiles(tiles, matches, isSprite);

  // TODO: refactor
  // if(matches.length>0)
  //   console.log('matches: ', matches);
 
  //  if(LShapeMatch.length>0)
  //   console.log('LShapeMatch: ', LShapeMatch);
 
  //  if(TShapeMatch.length>0)
  //    console.log('TShapeMatch', TShapeMatch);
 
  //  if(TShapeLargeMatch.length>0)
  //   console.log('TShapeLargeMatch', TShapeLargeMatch);
 

  if(longestMatch.length <= 4 && LShapeMatch.length > 0){ // priorities L and T shape
    longestMatch = LShapeMatch;
  }
  if(longestMatch.length <= 4 && TShapeMatch.length > 0){ // priorities L and T shape
    longestMatch = TShapeMatch;
  }
  if(longestMatch.length <= 5 && TShapeLargeMatch.length > 0){ // priorities Large T shape
    longestMatch = TShapeLargeMatch;
  }
  // if(longestMatch.length > 0)
  // console.log('longestMatch', longestMatch)
  // Return grouped and ungrouped matches
  if (longestMatch.length > 0) {
    return { grouped: [longestMatch], ungrouped: [...matchedTiles] };
  } else {
    return { grouped: [], ungrouped: [...matchedTiles] };
  }
}


async function checkPossibleMoves(_tiles, signal) {
  if (signal.aborted) return;

  const hasMoves = checkForPossibleMatches(_tiles);

  if (signal.aborted) return;
  
  return hasMoves;
}

// Export the functions to be used in other files
export default {
  checkPossibleMoves,
  getUniqueMatches
};
