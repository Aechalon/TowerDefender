using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager : MonoBehaviour
{
    public GameObject TransitionFadeIn;
    public GameObject TransitionFadeOut;
    public GameObject GameOverPanel;
    public GameObject SuccessPanel;
    public Button ButtonReady;
    public TextMeshProUGUI TextCountdown;
    public bool PlayerReady {  get; private set; }  
    public static GameSceneManager Instance { get; private set; }

    public void OnClick() => SceneManager.LoadScene(1);
    public void LoadScene(int sceneNumber) => SceneManager.LoadScene(sceneNumber);
    public void FadeOut(bool state) => TransitionFadeOut.SetActive(state);
    public void FadeIn(bool state) => TransitionFadeIn.SetActive(state);

    private AudioSource _bgm;
    public void Awake()
    {
        Instance = this;
        _bgm = GetComponent<AudioSource>();
        StartCoroutine(SceneAwake());
    
    }
    public void Start()
    {
        GameManager.Instance.SettingsChanged += OnSettingsChanged;
        PlayBGM(true);
    }
    public void SetPlayerReady(bool state)
    {
        PlayerReady = state;
        ButtonReady.interactable = !state;
    }
    public void PlayBGM(bool state)
    {
        _bgm.volume = Player.Instance.BGM; 
        if(state)
            _bgm.Play();
        else
            _bgm.Stop();
        
    }
    public void OnSettingsChanged()
    {
        _bgm.volume = Player.Instance.BGM * .05f;
    }
    public void TransitionToScene(int sceneNumber)
    {
        StartCoroutine(IETransition(sceneNumber));
    }
    private IEnumerator SceneAwake()
    {
        PlayerReady = false;
        yield return new WaitForSeconds(1);
        GameStatePanel.Instance.DisplayMessage("Preperation");
    }
    private IEnumerator IETransition(int sceneNumber)
    {
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(sceneNumber);

    }
    


}
