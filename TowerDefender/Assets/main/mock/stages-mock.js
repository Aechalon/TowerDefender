export const generateStages = (stages) => {
  for (let i = 1; i <= 10; i++) {
    stages.push({
      stage: i,
      gemTypes: 4,
      type: stageTypes.SCORE_TIME_BASED,
      boardSize: defaultBoardSize,
      duration: 1 + (i - 1) * 0.1, // gradually increasing duration
      starTargetRequirement: {
        1: 150 + i * 10,
        2: 250 + i * 15,
        3: 300 + i * 20,
      },
    });
  }

  // Stages 11-20: SCORE_MOVE_BASED
  for (let i = 11; i <= 20; i++) {
    stages.push({
      stage: i,
      gemTypes: 5,
      type: stageTypes.SCORE_MOVE_BASED,
      boardSize: defaultBoardSize,
      moves: 30 + (i - 11) * 2, // gradually increasing moves
      starTargetRequirement: {
        1: 200 + i * 10,
        2: 300 + i * 15,
        3: 350 + i * 20,
      },
    });
  }

  // Stages 21-30: TARGET_TIME_BASED
  for (let i = 21; i <= 30; i++) {
    stages.push({
      stage: i,
      gemTypes: 6,
      type: stageTypes.TARGET_TIME_BASED,
      boardSize: defaultBoardSize,
      duration: 1.5 + (i - 21) * 0.1, // gradually increasing duration
      target: 20 + i * 2, // arbitrary target
      starTargetRequirement: {
        1: 250 + i * 10,
        2: 350 + i * 15,
        3: 400 + i * 20,
      },
    });
  }

  // Stages 31-40: TARGET_MOVE_BASED
  for (let i = 31; i <= 40; i++) {
    stages.push({
      stage: i,
      gemTypes: 6,
      type: stageTypes.TARGET_MOVE_BASED,
      boardSize: defaultBoardSize,
      moves: 25 + (i - 31) * 2, // gradually increasing moves
      target: 30 + i * 2, // arbitrary target
      starTargetRequirement: {
        1: 300 + i * 10,
        2: 400 + i * 15,
        3: 450 + i * 20,
      },
    });
  }

  console.log(stages);
};
