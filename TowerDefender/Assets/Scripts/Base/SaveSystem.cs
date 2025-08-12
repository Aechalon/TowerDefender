using System.IO;


public static class SaveSystem {
    public static readonly string PanSpeedKey = "PanSpeed_KEY";
    public static readonly string ZoomSpeedKey = "ZoomSpeed_KEY";
    public static readonly string BGMVolumeKey = "BGMVolume_KEY";
    public static readonly string SFXVolumeKey = "SFXVolume_KEY";
    private static readonly string SAVE_FOLDER = "idbfs/towerdefender" + "/Build/";

    private const string SAVE_EXTENSION = "txt";

    public static void Init() {
        // Test if Save Folder exists
        if (!Directory.Exists(SAVE_FOLDER)) {
            // Create Save Folder
            Directory.CreateDirectory(SAVE_FOLDER);
        }
    }

    public static void Save(string saveString, bool manualSave) {


        #if UNITY_WEBGL && !UNITY_EDITOR
        GameClientSDK.Instance.SaveGame(saveString, manualSave);
        #endif
        #region Save Local Data
        /*
        Init();
        // Make sure the Save Number is unique so it doesnt overwrite a previous save file
        int saveNumber = 1;
        /
        while (File.Exists(SAVE_FOLDER + "save_" + saveNumber + "." + SAVE_EXTENSION)) {
            saveNumber++;
        }
        // saveNumber is unique
        File.WriteAllText(SAVE_FOLDER + "playerData_" + saveNumber + "." + SAVE_EXTENSION, saveString);
        Debug.Log(SAVE_FOLDER + "playerData_" + saveNumber + "." + SAVE_EXTENSION + saveString);
        */
        #endregion
    }
    public static void Load(string loadString)
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        SaveManager.Load(loadString);
        #endif
    }
    /*
        if (!Directory.Exists(SAVE_FOLDER)) return string.Empty;
        DirectoryInfo directoryInfo = new DirectoryInfo(SAVE_FOLDER);
        // Get all save files
        FileInfo[] saveFiles = directoryInfo.GetFiles("*." + SAVE_EXTENSION);
        // Cycle through all save files and identify the most recent one
        FileInfo mostRecentFile = null;
        foreach (FileInfo fileInfo in saveFiles) {
            if (mostRecentFile == null) {
                mostRecentFile = fileInfo;
            } else {
                if (fileInfo.LastWriteTime > mostRecentFile.LastWriteTime) {
                    mostRecentFile = fileInfo;
                }
            }
        }

        // If theres a save file, load it, if not return null
        if (mostRecentFile != null) {
            string saveString = File.ReadAllText(mostRecentFile.FullName);
            return saveString;
        } else {
            return null;
        }
        */

}
