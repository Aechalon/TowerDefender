// L-Shape Configurations
const L_SHAPE_CONFIGURATIONS = [
  // Configuration 1: 
  // #
  // #
  // @ # #
  [
    { r: -2, c: 0 }, // Top of vertical segment
    { r: -1, c: 0 },
    { r: 0, c: 0 },  // Corner
    { r: 0, c: 1 },  // Horizontal segment right
    { r: 0, c: 2 }
  ],
  // Configuration 2: 
  // @ # #
  // #
  // #
  [
    { r: 0, c: 0 },  // Corner
    { r: 1, c: 0 },
    { r: 2, c: 0 },  // Bottom of vertical segment
    { r: 0, c: 1 },  // Horizontal segment right
    { r: 0, c: 2 }
  ],
  // Configuration 3: 
  // # # @
  //     #
  //     #
  [
    { r: 0, c: 0 },  // Corner
    { r: 1, c: 0 },
    { r: 2, c: 0 },  // Bottom of vertical segment
    { r: 0, c: -1 }, // Horizontal segment left
    { r: 0, c: -2 }
  ],
  // Configuration 4: 
  //     #
  //     #
  // # # @
  [
    { r: 0, c: 0 },  // Corner
    { r: -1, c: 0 },
    { r: -2, c: 0 },  // Bottom of vertical segment
    { r: 0, c: -1 },  // Horizontal segment right
    { r: 0, c: -2 }
  ]
];

// T-Shape Configurations
const T_SHAPE_CONFIGURATIONS = [
  // Configuration 1: 
  // 1 @ 2
  //   3
  //   4
  [
    { r: 0, c: -1 }, // 1
    { r: 0, c: 0 },  // @
    { r: 0, c: 1 },  // 2
    { r: 1, c: 0 },  // 3
    { r: 2, c: 0 }   // 4
  ],
  // Configuration 2: 
  //   @
  //   1
  // 2 3 4
  [
    { r: 0, c: 0 },  // @
    { r: 1, c: 0 },  // 1
    { r: 2, c: 0 },  // 3
    { r: 2, c: -1 }, // 2
    { r: 2, c: 1 }   // 4
  ],
  // Configuration 3: 
  //     #
  // # @ #
  //     #
  [
    { r: -1, c: 1 }, // Top right
    { r: 0, c: -1 }, // Left of the horizontal segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 0, c: 1 },  // Right of the horizontal segment
    { r: 1, c: 1 }   // Bottom right
  ],
  // Configuration 4: 
  // #
  // @ # #
  // #
  [
    { r: -1, c: 0 }, // Top of the vertical segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 0, c: 1 }, // Left of the horizontal segment
    { r: 0, c: 2 },  // Right of the horizontal segment
    { r: 1, c: 0 }   // Bottom of the vertical segment
  ]
];

// T-Shape Large Configurations
const T_SHAPE_LARGE_CONFIGURATIONS = [
  // Configuration 1: Horizontal T
  // # # @ # #
  //     #
  //     #
  [
    { r: 0, c: -2 }, // Leftmost of the horizontal segment
    { r: 0, c: -1 }, // Left middle of the horizontal segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 0, c: 1 },  // Right middle of the horizontal segment
    { r: 0, c: 2 },  // Rightmost of the horizontal segment
    { r: 1, c: 0 },  // Middle of the vertical segment below center
    { r: 2, c: 0 }   // Bottom of the vertical segment
  ],
  // Configuration 2: Vertical T
  //     #
  //     #
  // # # @ # #
  [
    { r: -2, c: 0 }, // Top of the vertical segment
    { r: -1, c: 0 }, // Middle of the vertical segment
    { r: 0, c: -2 }, // Leftmost of the horizontal segment
    { r: 0, c: -1 }, // Left middle of the horizontal segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 0, c: 1 },  // Right middle of the horizontal segment
    { r: 0, c: 2 }   // Rightmost of the horizontal segment
  ],
  // Configuration 3: Vertical T, Right-facing
  //     #
  //     #
  // # # @
  //     #
  //     #
  [
    { r: -2, c: 0 }, // Top of the vertical segment
    { r: -1, c: 0 }, // Upper middle of the vertical segment
    { r: 0, c: -1 }, // Left of the horizontal segment
    { r: 0, c: -2 }, // Left of the horizontal segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 1, c: 0 },  // Lower middle of the vertical segment
    { r: 2, c: 0 }   // Bottom of the vertical segment
  ],
  // Configuration 4: Vertical T, Left-facing
  // #
  // #
  // @ # #
  // #
  // #
  [
    { r: -2, c: 0 }, // Top of the vertical segment
    { r: -1, c: 0 }, // Upper middle of the vertical segment
    { r: 1, c: 0 }, // Left of the horizontal segment
    { r: 2, c: 0 }, // Left of the horizontal segment
    { r: 0, c: 0 },  // Center of the horizontal segment
    { r: 0, c: 1 },  // Lower middle of the vertical segment
    { r: 0, c: 2 }   // Bottom of the vertical segment
  ]
];


function isShape(tile, allTiles, shapeConfigurations, isSprite = true) {
  const type = isSprite ? tile.getData("type") : tile.type;
  const row = isSprite ? tile.getData("row") : tile.row;
  const col = isSprite ? tile.getData("col") : tile.col;
  // console.log('checking tile row', row, ', col:', col, ', type:', type);
  // Initialize the result
  let tilesAffected = [];

  // Check each configuration to see if it matches the desired shape
  const isValid = shapeConfigurations.some((config, idx) => {
    // console.log('config idx', idx);
    const affected = config.map(({ r, c }) => {
      const currentTile = (allTiles[row + r] && allTiles[row + r][col + c]) || null;
      // if(currentTile && (isSprite ? currentTile.getData("type") === type : currentTile.type === type) )
      //   console.log('--> row: ', (row+r), ', col:', (col+c), 'type: ', (isSprite ? currentTile.getData("type") === type : currentTile.type === type));
      return currentTile && (isSprite ? currentTile.getData("type") === type : currentTile.type === type) 
        ? currentTile
        : null;
    }).filter(tile => tile !== null);
   
   
    if (affected.length === config.length) { 
      // console.log('affected', affected);
      tilesAffected = affected;
      return true;
    }
    return false;
  });

  return {
    valid: isValid && tilesAffected.length > 0,
    tiles: tilesAffected
  };
}

// Specific functions for each shape
function isLShape(tile, allTiles, isSprite = true) {
  // console.log('L_SHAPE_CONFIGURATIONS');
  return isShape(tile, allTiles, L_SHAPE_CONFIGURATIONS, isSprite);
}

function isTShape(tile, allTiles, isSprite = true) {
  // console.log('T_SHAPE_CONFIGURATIONS');
  return isShape(tile, allTiles, T_SHAPE_CONFIGURATIONS, isSprite);
}

function isTShapeLarge(tile, allTiles, isSprite = true) {
  // console.log('T_SHAPE_LARGE_CONFIGURATIONS');
  return isShape(tile, allTiles, T_SHAPE_LARGE_CONFIGURATIONS, isSprite);
}

export default {
  L_SHAPE_CONFIGURATIONS,
  T_SHAPE_CONFIGURATIONS,
  isLShape,
  isTShape,
  isTShapeLarge,
};