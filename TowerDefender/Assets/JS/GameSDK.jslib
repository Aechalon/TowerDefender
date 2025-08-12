mergeInto(LibraryManager.library, {
    RequestNewGameFromJS: function(level) {
        // console.log('Requesting new game from Unity with level:', level);
         window.parent.postMessage({
              type: 'newGame',
              data: level
            }, '*');
    },
   
    GetDisplayWidth: function() {
        var canvas = document.getElementById('unity-canvas');
        if (!canvas) return 0;
        var rect = canvas.getBoundingClientRect();
        return rect.width;
    },

    GetDisplayHeight: function() {
        var canvas = document.getElementById('unity-canvas');
        if (!canvas) return 0;
        var rect = canvas.getBoundingClientRect();
        return rect.height;
    },
 
    RequestLoadGameData: function() {
       window.parent.postMessage({
            type: 'requestGameData'
        }, '*');
    },

    SaveGameData: function(data) {
        var dataStr = UTF8ToString(data);
        window.parent.postMessage({
            type: 'unityData',
            data: dataStr
        }, '*');
    },

    LoadGameData: function(data) {
        console.log('LoadGameData called in jslib');
        var dataStr = UTF8ToString(data);
        window.unityInstance.SendMessage('GameClientSDK', 'LoadGameData', dataStr);
    },

    RequestLoadGameRecords: function() {
        // console.log('Requesting game records from JS...');
        window.parent.postMessage({
            type: 'loadGameRecord'
        }, '*');
    },

    LoadGameRecords: function(records) {
        var recordsStr = UTF8ToString(records);
        window.unityInstance.SendMessage('GameClientSDK', 'LoadGameRecords',  recordsStr);
    },

    EndGameFromJS: function(data) {
        var dataStr = UTF8ToString(data);
        var unityData = JSON.parse(dataStr);
        var level = unityData.CurrentLevel;
        var gameData = {
            score: parseInt(unityData.Score),
            level: parseInt(level),
            star: parseInt(unityData.Star),
            gameData: btoa(dataStr),
            requestId: unityData.PlayerID
        };

        window.gameClient.endGame(gameData);
    }
});