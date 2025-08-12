using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public Sound[] Sounds;
    public List<AudioSource> SFXList { get; private set; }
    public AudioSource[] TransitionSource = new AudioSource[2];

    public float BGMVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public bool ActiveMusicSource { get; private set; }

    public IEnumerator MusicTransition;

    public float GetVolume(string sound) => Array.Find(Sounds, item => item.Name == sound).Volume;
    public AudioClip GetClip(string sound) => Array.Find(Sounds, item => item.Name == sound).Clip;
    public void SetBGMVolume(float volume) => BGMVolume = volume;
    public void SetSFXVolume(float volume) => SFXVolume = volume;

    public float GetSFXVolume() => !PlayerPrefs.HasKey(SaveSystem.SFXVolumeKey) ?
      DefaultGameSettings.DefaultSFXVolume : PlayerPrefs.GetFloat(SaveSystem.SFXVolumeKey);
    public float GetBGMVolume() => !PlayerPrefs.HasKey(SaveSystem.BGMVolumeKey) ?
      DefaultGameSettings.DefaultBGMVolume : PlayerPrefs.GetFloat(SaveSystem.BGMVolumeKey);

    private void Awake()
    {
        #region Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);

        #endregion
        SFXList = new List<AudioSource>();

        foreach (Sound s in Sounds)
        {
            s.Source = gameObject.AddComponent<AudioSource>();
            s.Source.clip = s.Clip;
            s.Source.loop = s.Loop;
            SFXList.Add(s.Source);
        }
        for (int i = 0; i < TransitionSource.Length; i++)
            TransitionSource[i] = gameObject.AddComponent<AudioSource>();

    }
    private void Start()
    {
        GameManager.Instance.SettingsChanged += OnSettingsChanged;
        SFXVolume = GetSFXVolume();
        BGMVolume = GetBGMVolume();
    }
    public void RefreshSFXList()
    {
        SFXList.RemoveAll(source=> source == null);
    }
    public void AddSFX(AudioSource source)
    {
        if (SFXList.Contains(source) && source.clip == null) return;
        SFXList.Add(source);
    }
    public void OnSettingsChanged()
    {
        BGMVolume = GetBGMVolume();
        SFXVolume = GetSFXVolume();
        VolumeUpdate(SFXVolume);

        foreach (AudioSource source in TransitionSource)
            source.volume = BGMVolume;
        foreach (AudioSource source in SFXList)
            if (source != null)
                source.volume = SFXVolume;
    }
    public void OnIdle(bool state)
    {
        NextSoundTrack(state ? GetClip("AmbienceBGM") : GetClip("BattleBGM"));
    }
    public void FadeOut(AudioSource source)
    {
        StartCoroutine(IEFadeOut(source));
    }
    private IEnumerator IEFadeOut(AudioSource source)
    {
        float rawVolume = source.volume;
        while (source.volume > 0)
        {
            source.volume -= 1 * Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        source.Stop();
        source.volume = rawVolume;
    }

    public void PauseBGM(bool pause)
    {
        foreach (AudioSource source in TransitionSource)
            if (source != null)
                if (pause)
                    source.Pause();
                else
                    source.UnPause();
    }

    public void NextSoundTrack(AudioClip clip)
    {
        int nextSource = !ActiveMusicSource ? 0 : 1;
        int currentSource = ActiveMusicSource ? 0 : 1;

        if (clip == TransitionSource[currentSource].clip)
            return;

        if (MusicTransition != null)
            StopCoroutine(MusicTransition);

        TransitionSource[nextSource].clip = clip;
        TransitionSource[nextSource].Play();

        MusicTransition = Crossfade(20);
    }

    //  'transitionDuration' is how many tenths of a second it will take, eg, 10 would be equal to 1 second
    IEnumerator Crossfade(int transitionDuration)
    {

        for (int i = 0; i < transitionDuration + 1; i++)
        {
            TransitionSource[0].volume = ActiveMusicSource ? (transitionDuration - i) * (1f / transitionDuration) : (0 + i) * (1f / transitionDuration);
            TransitionSource[1].volume = !ActiveMusicSource ? (transitionDuration - i) * (1f / transitionDuration) : (0 + i) * (1f / transitionDuration);

            TransitionSource[0].volume *= BGMVolume;
            TransitionSource[1].volume *= BGMVolume;

            yield return new WaitForSecondsRealtime(0.1f);
        }
        TransitionSource[ActiveMusicSource ? 0 : 1].Stop();

        ActiveMusicSource = !ActiveMusicSource;
        MusicTransition = null;
    }

    public void VolumeUpdate(float volume)
    {
        foreach (Sound sound in Sounds)
            sound.Volume = volume;
    }
    public void Play(string sound)
    {
        Sound s = Array.Find(Sounds, item => item.Name == sound);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        s.Source.volume = s.Volume;
        s.Source.pitch = s.Pitch < 0.2 ? 1 : s.Pitch;

        s.Source.Play();
    }

    public void Stop(string sound)
    {
        Sound s = Array.Find(Sounds, item => item.Name == sound);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        s.Source.Stop();
    }
    public bool IsPlaying(string sound)
    {
        Sound s = Array.Find(Sounds, item => item.Name == sound);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return false;
        }

        return s.Source.isPlaying;
    }

}

