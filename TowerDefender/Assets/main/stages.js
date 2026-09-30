const stageTypes = {
    // Score Based Stars - Timed
    SCORE_TIME_BASED: 'TIME_BASED_SCORE',
    // Score Based Stars - Limited Moves
    SCORE_MOVE_BASED: 'MOVE_BASED_SCORE',
    // Score Based Stars - Timed + Limited Moves
    TIME_MOVE_BASED: 'TIME_AND_MOVE_BASED',
    /// Score_Move_Based - Required Tiles to Match to complete + Timer
};

export const gemsIndex = {
    GREY: 0,
    RED: 1, 
    PINK: 2,
    YELLOW: 3,
    GREEN: 4,
    ORANGE: 5,
    BLUE: 6,
    NEON_YELLOW: 7
}

const defaultBoardSize = {
    col: 8, rows: 8
};

export default [
    // Stages 1-10: SCORE_TIME_BASED
    {
        stage: 1,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1, // in minutes
        starTargetRequirement: { 1: 80, 2: 120, 3: 160 },
        targetGems: {
            [gemsIndex.GREY]: 30,
         },

    },
    {
        stage: 2,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 110, 2: 130, 3: 170 },

        targetGems: {
            [gemsIndex.GREY]: 20,
            [gemsIndex.RED]: 15,
        },
    },
    {
        stage: 3,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1, 
        starTargetRequirement: { 1: 120, 2: 140, 3: 180 },
        targetGems: {
            [gemsIndex.GREY]: 25,
            [gemsIndex.YELLOW]: 20,
        },
    },
    {
        stage: 4,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 130, 2: 150, 3: 200 },
        targetGems: {
            [gemsIndex.YELLOW]: 20,
            [gemsIndex.PINK]: 15,
        },
    },
    {
        stage: 5,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 140, 2: 160, 3: 220 },
        targetGems: {
            [gemsIndex.GREY]: 30,
            [gemsIndex.PINK]: 20,
        },
    },
    {
        stage: 6,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 150, 2: 170, 3: 240 },
        targetGems: {
            [gemsIndex.GREY]: 35,
            [gemsIndex.RED]: 30,
        },
    },
    {
        stage: 7,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 160, 2: 180, 3: 260 },
        targetGems: {
            [gemsIndex.GREY]: 35,
            [gemsIndex.YELLOW]: 30,
        },

    },
    {
        stage: 8,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 170, 2: 190, 3: 280 },
        targetGems: {
            [gemsIndex.YELLOW]: 35,
            [gemsIndex.PINK]: 30,
        },

    },
    {
        stage: 9,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 180, 2: 200, 3: 300 },
        targetGems: {
            [gemsIndex.RED]: 40,
            [gemsIndex.YELLOW]: 35,
        },

    },
    {
        stage: 10,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 190, 2: 210, 3: 320 },
        targetGems: {
            [gemsIndex.GREY]: 50,
            [gemsIndex.PINK]: 40,
        },
        specialGems: {
            'horizontal': { count: 1, color: gemsIndex.RED },
        },
    },

    // Stages 11-20: SCORE_MOVE_BASED
    {
        stage: 11,
        gemTypes: 4,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 30,
        starTargetRequirement: { 1: 200, 2: 220, 3: 340 },
        targetGems: {
            [gemsIndex.GREY]: 16,
            [gemsIndex.RED]: 24,
            [gemsIndex.PINK]: 16,
        },
        specialGems: {
            'horizontal': { count: 1, color: gemsIndex.YELLOW },
        },
    },
    {
        stage: 12,
        gemTypes: 4,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 210, 2: 230, 3: 360 },
        targetGems: {
            [gemsIndex.GREY]: 20,
            [gemsIndex.RED]: 32,
            [gemsIndex.PINK]: 20,
        },
        specialGems: {
            'vertical': { count: 1, color: gemsIndex.YELLOW },
        },
    },
    {
        stage: 13,
        gemTypes: 4,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 220, 2: 240, 3: 380 },
        targetGems: {
            [gemsIndex.GREY]: 24,
            [gemsIndex.RED]: 32,
            [gemsIndex.YELLOW]: 24,
        },
        specialGems: {
            'horizontal': { count: 1, color: gemsIndex.RED },
            'vertical': { count: 1, color: gemsIndex.GREY },
        },
    },
    {
        stage: 14,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 230, 2: 250, 3: 350 },
        targetGems: {
            [gemsIndex.GREY]: 24,
            [gemsIndex.GREEN]: 30,
            [gemsIndex.PINK]: 24,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.GREEN },
        },
    },
    {
        stage: 15,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 240, 2: 260, 3: 360 },
        targetGems: {
            [gemsIndex.RED]: 42,
            [gemsIndex.YELLOW]: 32,
            [gemsIndex.GREEN]: 34,
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.GREY },
        },
    },
    {
        stage: 16,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 250, 2: 270, 3: 380 },
        targetGems: {
            [gemsIndex.GREY]: 24,
            [gemsIndex.RED]: 32,
            [gemsIndex.GREEN]: 34,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.RED },
            'horizontal': { count: 2, color: gemsIndex.PINK },
        },
    },
    
    {
        stage: 17,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 260, 2: 280, 3: 390 },
        targetGems: {
            [gemsIndex.GREY]: 28,
            [gemsIndex.GREEN]: 34,
            [gemsIndex.PINK]: 28,
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.GREEN },
        },
    },
    {
        stage: 18,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 270, 2: 290, 3: 400 },
        targetGems: {
            [gemsIndex.YELLOW]: 32,
            [gemsIndex.GREEN]: 32,
            [gemsIndex.PINK]: 28,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.GREEN },
            'horizontal': { count: 1, color: gemsIndex.RED },
        },
    },
    {
        stage: 19,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 280, 2: 300, 3: 410 },
        targetGems: {
            [gemsIndex.GREY]: 28,
            [gemsIndex.RED]: 32,
            [gemsIndex.YELLOW]: 32,
        },
        specialGems: {
            'vertical': { count: 3, color: gemsIndex.GREEN },
        },
    },
    {
        stage: 20,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 28,
        starTargetRequirement: { 1: 290, 2: 310, 3: 420 },
        targetGems: {
            [gemsIndex.RED]: 32,
            [gemsIndex.YELLOW]: 32,
            [gemsIndex.PINK]: 28,
        },
        specialGems: {
            'l-shape': { count: 2, color: gemsIndex.PINK },
        },
    },

    // Stages 21-30: TIME_MOVE_BASED
    {
        stage: 21,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2.5, // in minutes
        moves: 20,
        starTargetRequirement: { 1: 100, 2: 120, 3: 160 },
        targetGems: {
            [gemsIndex.GREY]: 30,
            [gemsIndex.RED]: 34,
        },
    },
    {
        stage: 22,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 22,
        starTargetRequirement: { 1: 110, 2: 130, 3: 170 },
        targetGems: {
            [gemsIndex.GREY]: 30,
            [gemsIndex.GREEN]: 34,
            [gemsIndex.PINK]: 24,
        },
    },
    {
        stage: 23,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 24,
        starTargetRequirement: { 1: 120, 2: 140, 3: 180 },
        targetGems: {
            [gemsIndex.GREY]: 30,
            [gemsIndex.GREEN]: 34,
            [gemsIndex.PINK]: 34,
            [gemsIndex.YELLOW]: 20,
        },
    },
    {
        stage: 24,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 26,
        starTargetRequirement: { 1: 130, 2: 150, 3: 200 },
        targetGems: {
            [gemsIndex.GREY]: 34,
            [gemsIndex.GREEN]: 38,
            [gemsIndex.PINK]: 38,
            [gemsIndex.YELLOW]: 24,
        },
    },
    {
        stage: 25,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 28,
        starTargetRequirement: { 1: 140, 2: 160, 3: 220 },
        targetGems: {
            [gemsIndex.GREY]: 38,
            [gemsIndex.GREEN]: 42,
            [gemsIndex.PINK]: 42,
            [gemsIndex.YELLOW]: 28,
            [gemsIndex.RED]: 28,
        },
    },
    {
        stage: 26,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 30,
        starTargetRequirement: { 1: 150, 2: 170, 3: 240 },
        targetGems: {
            [gemsIndex.GREY]: 42,
            [gemsIndex.GREEN]: 46,
            [gemsIndex.PINK]: 46,
            [gemsIndex.YELLOW]: 32,
            [gemsIndex.RED]: 32,
        },
    },
    {
        stage: 27,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 32,
        starTargetRequirement: { 1: 160, 2: 180, 3: 260 },
        targetGems: {
            [gemsIndex.GREY]: 46,
            [gemsIndex.GREEN]: 50,
            [gemsIndex.PINK]: 50,
            [gemsIndex.YELLOW]: 36,
            [gemsIndex.RED]: 36,
        },
    },

    {
        stage: 28,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 34,
        starTargetRequirement: { 1: 170, 2: 190, 3: 280 },
        targetGems: {
            [gemsIndex.GREY]: 50,
            [gemsIndex.GREEN]: 54,
            [gemsIndex.PINK]: 54,
            [gemsIndex.YELLOW]: 40,
            [gemsIndex.RED]: 40,
        },
    },
    {
        stage: 29,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 36,
        starTargetRequirement: { 1: 180, 2: 200, 3: 300 },
        targetGems: {
            [gemsIndex.GREY]: 54,
            [gemsIndex.GREEN]: 58,
            [gemsIndex.PINK]: 58,
            [gemsIndex.YELLOW]: 44,
            [gemsIndex.RED]: 44,
        },
    },
    {
        stage: 30,
        gemTypes: 5,
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 38,
        starTargetRequirement: { 1: 190, 2: 210, 3: 320 },
        targetGems: {
            [gemsIndex.GREY]: 58,
            [gemsIndex.GREEN]: 62,
            [gemsIndex.PINK]: 62,
            [gemsIndex.YELLOW]: 48,
            [gemsIndex.RED]: 48,
        },
    },

    // Stages 31-40: Properly categorized by type
    {
        stage: 31,
        // Has both time (2 min) and moves (30) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 30,
        starTargetRequirement: { 1: 200, 2: 220, 3: 300 },
        targetGems: {
            [gemsIndex.GREY]: 10,
            [gemsIndex.GREEN]: 14,
            [gemsIndex.PINK]: 10,
            [gemsIndex.RED]: 14,
        },
        specialGems: {
            'horizontal': { count: 2, color: gemsIndex.RED},
            'vertical': { count: 1, color: gemsIndex.GREY},
        },
        
    },
    {
        stage: 32,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 210, 2: 230, 3: 310 },
        targetGems: {
            [gemsIndex.GREY]: 14,
            [gemsIndex.GREEN]: 18,
            [gemsIndex.PINK]: 14,
            [gemsIndex.YELLOW]: 16,
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.YELLOW},
            'vertical': { count: 1, color: gemsIndex.RED},
        },
    },
    {
        stage: 33,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 220, 2: 250, 3: 320 },
        targetGems: {
            [gemsIndex.GREEN]: 22,
            [gemsIndex.PINK]: 18,
            [gemsIndex.YELLOW]: 20,
            [gemsIndex.RED]: 18,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.PINK},
        },
    },
    {
        stage: 34,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 230, 2: 250, 3: 330 },
        targetGems: {
            [gemsIndex.GREY]: 26,
            [gemsIndex.PINK]: 26,
            [gemsIndex.YELLOW]: 24,
            [gemsIndex.RED]: 22,
        },
         specialGems: {
            't-shape': { count: 1, color: gemsIndex.GREY},
        },
    },
    {
        stage: 35,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 235, 2: 255, 3: 340 },
        targetGems: {
            [gemsIndex.GREY]: 30,
            [gemsIndex.GREEN]: 34,
            [gemsIndex.PINK]: 30,
            [gemsIndex.YELLOW]: 28,
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.RED},
            'horizontal': { count: 1, color: gemsIndex.GREEN},
        },
    },
    {
        stage: 36,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 240, 2: 260, 3: 350 },
        targetGems: {
            [gemsIndex.GREY]: 34,
            [gemsIndex.GREEN]: 38,
            [gemsIndex.PINK]: 34,
            [gemsIndex.RED]: 24,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.PINK},
            'vertical': { count: 1, color: gemsIndex.GREEN},
        },
    },
    
    {
        stage: 37,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 240, 2: 265, 3: 360 },
        targetGems: {
            [gemsIndex.GREEN]: 42,
            [gemsIndex.PINK]: 38,
            [gemsIndex.YELLOW]: 32,
            [gemsIndex.RED]: 28,
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.GREY},
            'vertical': { count: 1, color: gemsIndex.GREY},
        },
    },
    {
        stage: 38,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 245, 2: 270, 3: 370 },
        targetGems: {
            [gemsIndex.GREY]: 38,
            [gemsIndex.GREEN]: 42,
            [gemsIndex.PINK]: 38,
            [gemsIndex.RED]: 32,
        },
        specialGems: {
            'vertical': { count: 2, color: gemsIndex.YELLOW},
        },
    },

    {
        stage: 39,
        // Has both time (2 min) and moves (25) limits + target gems
        type: stageTypes.TIME_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2, // in minutes
        moves: 25,
        starTargetRequirement: { 1: 250, 2: 280, 3: 390 },
        targetGems: {
            [gemsIndex.GREY]: 46,
            [gemsIndex.GREEN]: 46,
            [gemsIndex.PINK]: 30,
            [gemsIndex.RED]: 36,
        },
        specialGems: {
            'l-shape': { count: 1, color: gemsIndex.PINK},
        },
    },
     
    {
        stage: 40,
        gemTypes: 4,
        // Has only moves limit + target gems, so it should be SCORE_MOVE_BASED
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        moves: 25, // has moves limit
        starTargetRequirement: { 1: 350, 2: 370, 3: 460 },
        targetGems: {
            [gemsIndex.RED]: 72,
            [gemsIndex.GREY]: 72,
            [gemsIndex.PINK]: 36,
            [gemsIndex.YELLOW]: 18
        },
    },
    {
        stage: 41,
        gemTypes: 5,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.35, // has time limit
        starTargetRequirement: { 1: 360, 2: 380, 3: 460 },
        targetGems: {
            [gemsIndex.RED]: 72,
            [gemsIndex.GREY]: 72,
            [gemsIndex.PINK]: 36,
            [gemsIndex.YELLOW]: 18
        },
    },
    {
        stage: 42,
        gemTypes: 5,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.75, // has time limit
        starTargetRequirement: { 1: 355, 2: 375, 3: 445 },
        targetGems: {
            [gemsIndex.RED]: 50,
            [gemsIndex.GREY]: 50,
            [gemsIndex.PINK]: 40,
            [gemsIndex.YELLOW]: 40,
            [gemsIndex.GREEN]: 40
        },
    },
    {
        stage: 43,
        gemTypes: 6,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5, // has time limit
        starTargetRequirement: { 1: 200, 2: 275, 3: 320 },
        targetGems: {
            [gemsIndex.RED]: 40,
            [gemsIndex.GREY]: 40,
            [gemsIndex.PINK]: 20,
            [gemsIndex.YELLOW]: 30,
            [gemsIndex.GREEN]: 30,
            [gemsIndex.ORANGE]: 20
        },
    },
    {
        stage: 44,
        gemTypes: 6,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5, // has time limit
        starTargetRequirement: { 1: 210, 2: 275, 3: 330 },
        targetGems: {
            [gemsIndex.RED]: 40,
            [gemsIndex.GREY]: 40,
            [gemsIndex.PINK]: 35,
            [gemsIndex.YELLOW]: 35,
            [gemsIndex.GREEN]: 35,
            [gemsIndex.ORANGE]: 35
        },
    },
    {
        stage: 45,
        gemTypes: 6,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5, // has time limit
        starTargetRequirement: { 1: 220, 2: 280, 3: 350 },
        targetGems: {
            [gemsIndex.RED]: 40,
            [gemsIndex.GREY]: 40,
            [gemsIndex.PINK]: 45,
            [gemsIndex.YELLOW]: 40,
            [gemsIndex.GREEN]: 40,
            [gemsIndex.ORANGE]: 40
        },
    },
    {
        stage: 46,
        gemTypes: 7,
        // Has duration + target gems, so it should be SCORE_TIME_BASED
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5, // has time limit
        starTargetRequirement: { 1: 140, 2: 160, 3: 180 },
        targetGems: {
            [gemsIndex.RED]: 15,
            [gemsIndex.GREY]: 15,
            [gemsIndex.PINK]: 15,
            [gemsIndex.YELLOW]: 15,
            [gemsIndex.GREEN]: 15,
            [gemsIndex.ORANGE]: 15,
            [gemsIndex.BLUE]: 15
        },
    },
    {
        stage: 47,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1, // in minutes
        starTargetRequirement: { 1: 260, 2: 280, 3: 400 },
        targetGems: {
            [gemsIndex.RED]: 45,
            [gemsIndex.GREY]: 45
        },
        specialGems: {
            'horizontal': { count: 1, color: gemsIndex.RED },
            'vertical': { count: 1, color: gemsIndex.GREY }
        }
    },
    {
        stage: 48,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1, // in minutes
        starTargetRequirement: { 1: 270, 2: 290, 3: 400 },
        targetGems: {
            [gemsIndex.RED]: 48,
            [gemsIndex.GREY]: 48,
            [gemsIndex.PINK]: 24
        },
        specialGems: {
            'cross': { count: 1, color: gemsIndex.RED },
            'l-shape': { count: 1, color: gemsIndex.GREY }
        }
    },
    {
        stage: 49,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1, // in minutes
        starTargetRequirement: { 1: 280, 2: 300, 3: 400 },
        targetGems: {
            [gemsIndex.RED]: 51,
            [gemsIndex.GREY]: 51,
            [gemsIndex.PINK]: 24
        },
        specialGems: {
            'horizontal': { count: 2, color: gemsIndex.PINK }
        }
    },
    {
        stage: 50,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1,
        starTargetRequirement: { 1: 290, 2: 310, 3: 400 },
        targetGems: {
            [gemsIndex.RED]: 35,
            [gemsIndex.GREY]: 35,
            [gemsIndex.PINK]: 25
        },
        specialGems: {
            'vertical': { count: 2, color: gemsIndex.RED }
        }
    },
    {
        stage: 51,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.35,
        starTargetRequirement: { 1: 360, 2: 380, 3: 460 },
        targetGems: {
            [gemsIndex.RED]: 45,
            [gemsIndex.GREY]: 45,
            [gemsIndex.PINK]: 25,
            [gemsIndex.YELLOW]: 15
        },
    },
    {
        stage: 52,
        gemTypes: 5,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.75,
        starTargetRequirement: { 1: 355, 2: 375, 3: 445 },
        targetGems: {
            [gemsIndex.RED]: 35,
            [gemsIndex.GREY]: 35,
            [gemsIndex.PINK]: 25,
            [gemsIndex.YELLOW]: 25,
            [gemsIndex.GREEN]: 25
        },
    },
    {
        stage: 53,
        gemTypes: 6,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5,
        starTargetRequirement: { 1: 200, 2: 275, 3: 320 },
        targetGems: {
            [gemsIndex.RED]: 25,
            [gemsIndex.GREY]: 25,
            [gemsIndex.PINK]: 15,
            [gemsIndex.YELLOW]: 20,
            [gemsIndex.GREEN]: 20,
            [gemsIndex.ORANGE]: 15
        },
    },
    {
        stage: 54,
        gemTypes: 6,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5,
        starTargetRequirement: { 1: 210, 2: 275, 3: 330 },
        targetGems: {
            [gemsIndex.RED]: 25,
            [gemsIndex.GREY]: 25,
            [gemsIndex.PINK]: 20,
            [gemsIndex.YELLOW]: 20,
            [gemsIndex.GREEN]: 20,
            [gemsIndex.ORANGE]: 20
        },
    },
    {
        stage: 55,
        gemTypes: 6,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5,
        starTargetRequirement: { 1: 220, 2: 280, 3: 350 },
        targetGems: {
            [gemsIndex.RED]: 25,
            [gemsIndex.GREY]: 25,
            [gemsIndex.PINK]: 30,
            [gemsIndex.YELLOW]: 25,
            [gemsIndex.GREEN]: 25,
            [gemsIndex.ORANGE]: 25
        },
    },
    {
        stage: 56,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5,
        starTargetRequirement: { 1: 140, 2: 160, 3: 180 },
        targetGems: {
            [gemsIndex.RED]: 10,
            [gemsIndex.GREY]: 10,
            [gemsIndex.PINK]: 10,
            [gemsIndex.YELLOW]: 10,
            [gemsIndex.GREEN]: 10,
            [gemsIndex.ORANGE]: 10,
            [gemsIndex.BLUE]: 10
        },
    },
    {
        stage: 57,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 1.5,
        starTargetRequirement: { 1: 160, 2: 180, 3: 200 },
        targetGems: {
            [gemsIndex.RED]: 12,
            [gemsIndex.GREY]: 12,
            [gemsIndex.PINK]: 12,
            [gemsIndex.YELLOW]: 12,
            [gemsIndex.GREEN]: 12,
            [gemsIndex.ORANGE]: 12,
            [gemsIndex.BLUE]: 12
        },
    },
    {
        stage: 58,
        gemTypes: 7,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 160, 2: 180, 3: 200 },
        targetGems: {
            [gemsIndex.RED]: 15,
            [gemsIndex.GREY]: 15,
            [gemsIndex.PINK]: 15,
            [gemsIndex.YELLOW]: 15,
            [gemsIndex.GREEN]: 15,
            [gemsIndex.ORANGE]: 15,
            [gemsIndex.BLUE]: 18
        },
    },
    {
        stage: 59,
        gemTypes: 8,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 170, 2: 190, 3: 230 },
        targetGems: {
            [gemsIndex.RED]: 15,
            [gemsIndex.GREY]: 15,
            [gemsIndex.PINK]: 15,
            [gemsIndex.YELLOW]: 15,
            [gemsIndex.GREEN]: 15,
            [gemsIndex.ORANGE]: 15,
            [gemsIndex.BLUE]: 15,
            [gemsIndex.NEON_YELLOW]: 15
        },
    },
    {
        stage: 60,
        gemTypes: 8,
        type: stageTypes.SCORE_MOVE_BASED,
        boardSize: defaultBoardSize, 
        duration: 3,
        starTargetRequirement: { 1: 170, 2: 190, 3: 230 },
        targetGems: {
            [gemsIndex.RED]: 16,
            [gemsIndex.GREY]: 16,
            [gemsIndex.PINK]: 16,
            [gemsIndex.YELLOW]: 16,
            [gemsIndex.GREEN]: 16,
            [gemsIndex.ORANGE]: 16,
            [gemsIndex.BLUE]: 16,
            [gemsIndex.NEON_YELLOW]: 16
        },
    },
    // Add new stages 61-70
    
    {
        stage: 61,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 80, 2: 160, 3: 240 },
        immovableTiles: [
            // X pattern
            {row: 0, col: 0}, {row: 7, col: 7}, {row: 0, col: 7}, {row: 7, col: 0},
            {row: 1, col: 1}, {row: 6, col: 6}, {row: 1, col: 6}, {row: 6, col: 1}
        ]
    },
    
    {
        stage: 62,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 100, 2: 180, 3: 260 },
        immovableTiles: [
            // Border pattern
            {row: 0, col: 0}, {row: 0, col: 1}, {row: 0, col: 2}, {row: 0, col: 3}, 
            {row: 0, col: 4}, {row: 0, col: 5}, {row: 0, col: 6}, {row: 0, col: 7},
            {row: 7, col: 0}, {row: 7, col: 1}, {row: 7, col: 2}, {row: 7, col: 3}, 
            {row: 7, col: 4}, {row: 7, col: 5}, {row: 7, col: 6}, {row: 7, col: 7}
        ]
    },
    
    {
        stage: 63,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,  // Increased from 2 to give more time
        starTargetRequirement: { 1: 140, 2: 240, 3: 340 },
        immovableTiles: [
            // Plus pattern
            {row: 3, col: 0}, {row: 3, col: 1}, {row: 3, col: 2}, {row: 3, col: 3}, 
            {row: 3, col: 4}, {row: 3, col: 5}, {row: 3, col: 6}, {row: 3, col: 7},
            {row: 0, col: 3}, {row: 1, col: 3}, {row: 2, col: 3}, {row: 4, col: 3}, 
            {row: 5, col: 3}, {row: 6, col: 3}, {row: 7, col: 3}
        ]
    },
    
    {
        stage: 64,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 160, 2: 260, 3: 360 },
        immovableTiles: [
            // Diamond pattern
            {row: 3, col: 3}, {row: 3, col: 4}, {row: 4, col: 3}, {row: 4, col: 4},
            {row: 2, col: 2}, {row: 2, col: 5}, {row: 5, col: 2}, {row: 5, col: 5}
        ]
    },
    
    {
        stage: 65,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 180, 2: 280, 3: 380 },
        immovableTiles: [
            // Checkerboard pattern
            {row: 0, col: 0}, {row: 0, col: 2}, {row: 0, col: 4}, {row: 0, col: 6},
            {row: 2, col: 0}, {row: 2, col: 2}, {row: 2, col: 4}, {row: 2, col: 6},
            {row: 4, col: 0}, {row: 4, col: 2}, {row: 4, col: 4}, {row: 4, col: 6},
            {row: 6, col: 0}, {row: 6, col: 2}, {row: 6, col: 4}, {row: 6, col: 6}
        ]
    },
     
    {
        stage: 66,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 200, 2: 300, 3: 400 },
        immovableTiles: [
            {row: 3, col: 3},
            {row: 3, col: 4},
            {row: 4, col: 3},
            {row: 4, col: 4}
        ]
    },
   
    {
        stage: 67,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 220, 2: 320, 3: 420 },
        immovableTiles: [

            {row: 2, col: 2}, {row: 2, col: 5},
            {row: 3, col: 3}, {row: 3, col: 4},
            {row: 4, col: 3}, {row: 4, col: 4},
            {row: 5, col: 2}, {row: 5, col: 5},
          
        ]
    },
    
    {
        stage: 68,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2,
        starTargetRequirement: { 1: 240, 2: 340, 3: 440 },
        immovableTiles: [
            // Four corners pattern
            {row: 0, col: 0}, {row: 0, col: 1}, {row: 1, col: 0}, {row: 1, col: 1},
            {row: 0, col: 6}, {row: 0, col: 7}, {row: 1, col: 6}, {row: 1, col: 7},
            {row: 6, col: 0}, {row: 6, col: 1}, {row: 7, col: 0}, {row: 7, col: 1},
            {row: 6, col: 6}, {row: 6, col: 7}, {row: 7, col: 6}, {row: 7, col: 7}
        ]
    },
    
    {
        stage: 69,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 2.5,
        starTargetRequirement: { 1: 260, 2: 360, 3: 460 },
        immovableTiles: [
            // Zigzag pattern
            {row: 0, col: 0}, {row: 1, col: 1}, {row: 2, col: 2}, {row: 3, col: 3}, {row: 4, col: 4}, {row: 5, col: 5}, {row: 6, col: 6}, {row: 7, col: 7},
            {row: 7, col: 0}, {row: 6, col: 1}, {row: 5, col: 2}, {row: 4, col: 3}, {row: 3, col: 4}, {row: 2, col: 5}, {row: 1, col: 6}, {row: 0, col: 7}
        ]
    },
        
    {
        stage: 70,
        gemTypes: 4,
        type: stageTypes.SCORE_TIME_BASED,
        boardSize: defaultBoardSize,
        duration: 3,
        starTargetRequirement: { 1: 300, 2: 400, 3: 500 },
        immovableTiles: [
            // Simple cross pattern with just 4 blocks in center plus 4 corner blocks
            {row: 3, col: 3},
            {row: 3, col: 4},
            {row: 4, col: 3},
            {row: 4, col: 4},
            {row: 1, col: 1},
            {row: 1, col: 6},
            {row: 6, col: 1},
            {row: 6, col: 6}
        ]
  },

 
];


