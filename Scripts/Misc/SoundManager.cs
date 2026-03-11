using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioLowPassFilter))]
[RequireComponent(typeof(AudioSource))]

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance {get; private set;}

    [SerializeField] private SoundSO _soundLibrary;
    [SerializeField] private SoundSO _musicLibrary;

    [SerializeField] private float _musicVolumeDefault = 1f;
    [SerializeField] private float _musicVolumePaused = 0.6f;

    [SerializeField] private float _normalLowPass = 22000f;
    [SerializeField] private float _pausedLowPass = 1000f;

    [SerializeField] private float _durationTime = 0.5f;

    private AudioLowPassFilter _lowPassFilter;
    private AudioSource _audioSource;

    private bool _isPaused = false;

    private void Awake()
    {
        Instance = this;
        _audioSource = GetComponent<AudioSource>();
        _lowPassFilter = GetComponent<AudioLowPassFilter>();
    }

    public void PlaySFX(string NameClip, Vector3 position, float volume = 1f)
    {
        GameObject sound = new GameObject("OneShotSFX");
        AudioClip clip = _soundLibrary.GetClipByName(NameClip);

        if (clip == null) return;

        sound.transform.position = position;
        AudioSource audioSource = sound.AddComponent<AudioSource>();
        audioSource.volume = volume;
        audioSource.pitch = UnityEngine.Random.Range(0.85f, 1.15f);
        audioSource.clip = clip;
        audioSource.Play();

        Destroy(sound, clip.length + 0.1f);
    }

    public void PlayMusic(string state, Vector3 position, float volume = 1f)
    {
        AudioClip clip = _musicLibrary.GetClipByName(state);

        if (clip == null) return;

        _audioSource.clip = clip;
        _audioSource.volume = volume;
        _audioSource.Play();
    }

    public void SetPauseState(bool isPaused)
    {
        if (_isPaused == isPaused)
        {
            return;
        }

        _isPaused = isPaused;
        StopAllCoroutines();

        if (_isPaused)
        {
            StartCoroutine(TransitionPausedMusic());
        }
        else
        {
            StartCoroutine(TransitionDefaultMusic());
        }
    }

    private IEnumerator TransitionPausedMusic()
    {
        float duration = _durationTime;
        float time = 0f;

        float startVolume = _audioSource.volume;
        float startLowPass = _lowPassFilter.cutoffFrequency;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / duration;

            _audioSource.volume = Mathf.Lerp(startVolume, _musicVolumePaused, t);
            _lowPassFilter.cutoffFrequency = Mathf.Lerp(startLowPass, _pausedLowPass, t);

            yield return null;
        }

        _audioSource.volume = _musicVolumePaused;
        _lowPassFilter.cutoffFrequency = _pausedLowPass;
    }

    private IEnumerator TransitionDefaultMusic()
    {
        float duration = _durationTime;
        float time = 0f;

        float startVolume = _audioSource.volume;
        float startLowPass = _lowPassFilter.cutoffFrequency;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            float t = time / duration;

            _audioSource.volume = Mathf.Lerp(startVolume, _musicVolumeDefault, t);
            _lowPassFilter.cutoffFrequency = Mathf.Lerp(startLowPass, _pausedLowPass, t);

            yield return null;
        }

        _audioSource.volume = _musicVolumeDefault;
        _lowPassFilter.cutoffFrequency = _normalLowPass;
    }
}
