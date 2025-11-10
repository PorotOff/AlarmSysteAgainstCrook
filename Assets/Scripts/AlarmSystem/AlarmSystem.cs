using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AlarmSystem : MonoBehaviour
{
    [SerializeField] private CrookDetector _crookDetector;
    [SerializeField] private AudioSource _alarmSource;
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private float _minVolume = -80f;
    [SerializeField] private float _maxVolume = 0f;
    [SerializeField] private float _fadeinStep = 0.1f;

    private float _currentVolume;
    private Coroutine _volumeChangingCoroutine;
    private Coroutine _alarmActivationCoroutine;

    private void Awake()
    {
        _currentVolume = _minVolume;
        _audioMixer.SetFloat(AudioMixerExposedParameters.Sounds, _currentVolume);
    }

    private void OnEnable()
    {
        _crookDetector.CrookDetected += OnCrookDetected;
        _crookDetector.CrookMissed += OnCrookMissed;
    }

    private void OnDisable()
    {
        _crookDetector.CrookDetected -= OnCrookDetected;
        _crookDetector.CrookMissed -= OnCrookMissed;
    }

    private void OnCrookDetected()
    {
        _alarmSource.Play();

        if (_volumeChangingCoroutine != null)
            StopCoroutine(_volumeChangingCoroutine);

        if (_alarmActivationCoroutine != null)
            StopCoroutine(_alarmActivationCoroutine);

        _volumeChangingCoroutine = StartCoroutine(ChangeVolumeTo(_maxVolume));
    }

    private void OnCrookMissed()
    {
        if (_alarmActivationCoroutine != null)
            StopCoroutine(_alarmActivationCoroutine);

        _alarmActivationCoroutine = StartCoroutine(DeactivateAlarm());
    }

    private IEnumerator DeactivateAlarm()
    {
        if (_volumeChangingCoroutine != null)
            StopCoroutine(_volumeChangingCoroutine);

        _volumeChangingCoroutine = StartCoroutine(ChangeVolumeTo(_minVolume));

        yield return new WaitWhile(() => _volumeChangingCoroutine != null);

        _alarmSource.Stop();
    }

    private IEnumerator ChangeVolumeTo(float target)
    {
        while (_currentVolume != target)
        {
            _currentVolume = Mathf.MoveTowards(_currentVolume, target, _fadeinStep);
            _audioMixer.SetFloat(AudioMixerExposedParameters.Sounds, _currentVolume);
            yield return null;
        }

        _volumeChangingCoroutine = null;
    }
}