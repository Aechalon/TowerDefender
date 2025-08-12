using UnityEngine;
using UnityEngine.UI;

public class GameSettingsUI : MonoBehaviour
{
    public int PanValue;
    public int ZoomValue;
    public float SFXValue;
    public float BGMValue;

    public Text MapName;
    public Slider PanSlider;
    public Slider ZoomSlider;
    public Slider BGMSlider;
    public Slider SFXSlider;

    private void Start()
    {
        string mapName = LevelSpawner.Instance.CurrentLevel.LevelName;
        MapName.text = mapName;
    }

    public void OpenSettings()
    {
        RetrieveSettings();
    }
    public void RetrieveSettings()
    {
        PanValue = !PlayerPrefs.HasKey(SaveSystem.PanSpeedKey) ?
           DefaultGameSettings.DefaultPanSpeed : PlayerPrefs.GetInt(SaveSystem.PanSpeedKey);
        ZoomValue = !PlayerPrefs.HasKey(SaveSystem.ZoomSpeedKey) ?
              DefaultGameSettings.DefaultZoomSpeed : PlayerPrefs.GetInt(SaveSystem.ZoomSpeedKey);
        SFXValue = !PlayerPrefs.HasKey(SaveSystem.SFXVolumeKey) ?
          DefaultGameSettings.DefaultSFXVolume: PlayerPrefs.GetFloat(SaveSystem.SFXVolumeKey);
        BGMValue = !PlayerPrefs.HasKey(SaveSystem.BGMVolumeKey) ?
          DefaultGameSettings.DefaultBGMVolume : PlayerPrefs.GetFloat(SaveSystem.BGMVolumeKey);

        if (PanSlider != null) PanSlider.value = PanValue;
        if (ZoomSlider != null) ZoomSlider.value = ZoomValue;
        if (SFXSlider != null) SFXSlider.value = SFXValue;
        if (BGMSlider != null) BGMSlider.value = BGMValue;
        
        if (AudioManager.Instance != null) {
            AudioManager.Instance.SetSFXVolume(SFXValue);
            AudioManager.Instance.SetBGMVolume(BGMValue);
        }

        if (GameManager.Instance == null) return;
            GameManager.Instance.SettingsChanged();
        
    }
    public void TogglePause(bool pause ) => GameManager.Instance.SetGamePause(pause);
    public void SaveSettings()
    {
        PanValue = Mathf.RoundToInt(PanSlider.value);
        ZoomValue = Mathf.RoundToInt(ZoomSlider.value);
        BGMValue = BGMSlider.value;
        SFXValue = SFXSlider.value;
        PlayerPrefs.SetFloat(SaveSystem.BGMVolumeKey, BGMValue);
        PlayerPrefs.SetFloat(SaveSystem.SFXVolumeKey, SFXValue);
        PlayerPrefs.SetInt(SaveSystem.PanSpeedKey, PanValue);
        PlayerPrefs.SetInt(SaveSystem.ZoomSpeedKey, ZoomValue);
        PlayerPrefs.Save();
        GameManager.Instance.SettingsChanged();
    }
    public void Exit()
    {
        TogglePause(false);
        Time.timeScale = 1;
        AudioManager.Instance.PauseBGM(true);
        GameSceneManager.Instance.TransitionToScene(1);
    }
    public void Cancel()
    {
        GameManager.Instance.SettingsChanged();
    }

}
