using UnityEngine;
using UnityEngine.UI;

public class GameSettingsPanel : MonoBehaviour
{
    public int PanSpeed {  get; private set; }
    public int ZoomSpeed {  get; private set; }
    public int BGMVolume {  get; private set; }
    public int SFXVolume {  get; private set; }

    public Slider PanSlider;
    public Slider ZoomSlider;
    public Slider BGMSlider;
    public Slider SFXSlider;

    private void OnEnable() 
    {
        RetrieveSettings();
    }
    public void RetrieveSettings()
    {
        PanSlider.value = !Player.Instance.SettingsChanged ? 
            DefaultGameSettings.DefaultPanSpeed : Player.Instance.PanSpeed;
        ZoomSlider.value = !Player.Instance.SettingsChanged? 
            DefaultGameSettings.DefaultZoomSpeed : Player.Instance.ZoomSpeed;
        BGMSlider.value = !Player.Instance.SettingsChanged ? 
            DefaultGameSettings.DefaultBGMVolume : Player.Instance.BGM;
        SFXSlider.value = !Player.Instance.SettingsChanged ?
            DefaultGameSettings.DefaultSFXVolume : Player.Instance.SFX;
    }

    public void SaveSettings()
    {
        Player.Instance.SettingsChanged = true;
        Player.Instance.PanSpeed =  Mathf.RoundToInt(PanSlider.value);    
        Player.Instance.ZoomSpeed =  Mathf.RoundToInt(ZoomSlider.value);    
        Player.Instance.BGM =  BGMSlider.value;    
        Player.Instance.SFX =  SFXSlider.value;
        Player.Instance.SaveData();
        GameManager.Instance.SettingsChanged();
        transform.gameObject.SetActive(false);
    }
    public void Exit()
    {
        Player.Instance.SaveData();
        GameManager.Instance.TogglePlay(true);
        GameSceneManager.Instance.LoadScene(0);
    }
    public void Cancel()
    {
        transform.gameObject.SetActive(false);
    }







}
