function isLShape(tile, allTiles) {
    console.log('combinationpatterncheck:: ', tile);
    const type = tile.getData("type");
    const row = tile.getData("row");
    const col = tile.getData("col");
  
    // Potential L-shape configurations relative to the selected tile
    const configurations = [
      // Configuration 1: 
      // #
      // #
      // # # #
      [
        { r: row - 2, c: col }, // Top of vertical segment
        { r: row - 1, c: col },
        { r: row, c: col }, // Corner
        { r: row, c: col + 1 }, // Horizontal segment right
        { r: row, c: col + 2 }
      ],
      // Configuration 2: 
      // # # #
      // #
      // #
      [
        { r: row, c: col }, // Corner
        { r: row + 1, c: col },
        { r: row + 2, c: col }, // Bottom of vertical segment
        { r: row, c: col + 1 }, // Horizontal segment right
        { r: row, c: col + 2 }
      ],
      // Configuration 3: 
      // # # #
      //     #
      //     #
      [
        { r: row, c: col }, // Corner
        { r: row + 1, c: col },
        { r: row + 2, c: col }, // Bottom of vertical segment
        { r: row, c: col - 1 }, // Horizontal segment left
        { r: row, c: col - 2 }
      ],
      // Configuration 4: 
      //     #
      //     #
      // # # #
      [
        { r: row, c: col }, // Corner
        { r: row + 1, c: col },
        { r: row + 2, c: col }, // Bottom of vertical segment
        { r: row, c: col + 1 }, // Horizontal segment right
        { r: row, c: col + 2 }
      ]
    ];
    console.log('check configuration')
    // Check each configuration to see if it forms an L-shape
    return configurations.some((config) => {
      return config.every(({ r, c }) => {
        const currentTile = allTiles[r] && allTiles[r][c];
        return currentTile && currentTile.getData("type") === type;
      });
    });
  }

  function isTShape(tile, allTiles) {
    const type = tile.getData("type");
    const row = tile.getData("row");
    const col = tile.getData("col");
  
    // Potential T-shape configurations relative to the selected tile
    const configurations = [
      // Configuration 1: 
      // ###
      //  #
      //  #
      [
        { r: row, c: col - 1 }, // Left of the horizontal segment
        { r: row, c: col },     // Center of the horizontal segment
        { r: row, c: col + 1 }, // Right of the horizontal segment
        { r: row + 1, c: col }, // Bottom of the vertical segment
        { r: row + 2, c: col }  // Bottom end of the vertical segment
      ],
      // Configuration 2: 
      //  #
      //  #
      // ###
      [
        { r: row, c: col },     // Top of the vertical segment
        { r: row + 1, c: col }, // Center of the vertical segment
        { r: row + 2, c: col }, // Bottom of the vertical segment
        { r: row + 1, c: col - 1 }, // Left of the horizontal segment
        { r: row + 1, c: col + 1 }  // Right of the horizontal segment
      ],
      // Configuration 3: 
      //   #
      // ###
      //   #
      [
        { r: row - 1, c: col + 1 }, // Top right
        { r: row, c: col - 1 },     // Left of the horizontal segment
        { r: row, c: col },         // Center of the horizontal segment
        { r: row, c: col + 1 },     // Right of the horizontal segment
        { r: row + 1, c: col + 1 }  // Bottom right
      ],
      // Configuration 4: 
      // #
      // ###
      // #
      [
        { r: row - 1, c: col }, // Top of the vertical segment
        { r: row, c: col - 1 }, // Left of the horizontal segment
        { r: row, c: col },     // Center of the horizontal segment
        { r: row, c: col + 1 }, // Right of the horizontal segment
        { r: row + 1, c: col }  // Bottom of the vertical segment
      ]
    ];
  
    // Check each configuration to see if it forms a T-shape
    return configurations.some((config) => {
      return config.every(({ r, c }) => {
        const currentTile = allTiles[r] && allTiles[r][c];
        return currentTile && currentTile.getData("type") === type;
      });
    });
  }

  
  
  
  
  export default {
    isLShape,
    isTShape
  };
  