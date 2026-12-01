using UnityEngine;
using UnityEngine.UI;

public class CameraShake : MonoBehaviour
{
    [Header("Volume Source")]
    [SerializeField] private MusicPlayer musicPlayer;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private AudioSource audioSource;
    private AudioSource cachedAudio;

    [Header("Shake Settings")]
    [SerializeField] private bool shakeAlways = true;

    [Header("Quiet Preset (0.25)")]
    [SerializeField] private float quietPositionAmplitude = 0.15f;
    [SerializeField] private float quietRotationAmplitude = 0.15f;
    [SerializeField] private float quietNoiseSpeed = 6f;
    [Range(0f, 1f)][SerializeField] private float quietAmplitudeVariation = 0.5f;
    [SerializeField] private float quietVariationSpeed = 5f;

    [Header("Loud Preset (1.0)")]
    [SerializeField] private float loudPositionAmplitude = 0.5f;
    [SerializeField] private float loudRotationAmplitude = 0.5f;
    [SerializeField] private float loudNoiseSpeed = 5f;
    [Range(0f, 1f)][SerializeField] private float loudAmplitudeVariation = 0.5f;
    [SerializeField] private float loudVariationSpeed = 1f;

    [Header("Burst")]
    [SerializeField] private float burstMinDelay = 2f;
    [SerializeField] private float burstMaxDelay = 6f;
    [SerializeField] private float burstDuration = 0.3f;
    [SerializeField] private float burstMultiplier = 3f;

    [Header("Smoothing")]
    [SerializeField] private float lerpSpeed = 3f;

    [SerializeField] private Vector3 baseLocalPosition = Vector3.zero;
    [SerializeField] private Vector3 baseLocalEuler = Vector3.zero;

    private float positionAmplitude;
    private float rotationAmplitude;
    private float noiseSpeed;
    private float amplitudeVariation;
    private float variationSpeed;

    private float targetPositionAmplitude;
    private float targetRotationAmplitude;
    private float targetNoiseSpeed;
    private float targetAmplitudeVariation;
    private float targetVariationSpeed;

    private float burstTimer = 0f;
    private float burstTimeLeft = 0f;

    private void Start()
    {
        baseLocalPosition = transform.localPosition;
        baseLocalEuler = transform.localEulerAngles;

        float v = ReadVolume();
        ApplyVolumeTargets(v);
        positionAmplitude = 0f;
        rotationAmplitude = 0f;

        ScheduleNextBurst();
    }

    private float ReadVolume()
    {
        if (audioSource) return audioSource.volume;
        if (musicPlayer)
        {
            if (!cachedAudio) cachedAudio = musicPlayer.GetComponent<AudioSource>();
            if (cachedAudio) return cachedAudio.volume;
        }
        if (volumeSlider) return volumeSlider.value;
        return 0f;
    }

    private void ApplyVolumeTargets(float volume)
    {
        volume = Mathf.Clamp01(volume);

        float targetPos, targetRot;
        if (volume <= 0f)
        {
            targetPos = 0f;
            targetRot = 0f;
        }
        else if (volume <= 0.25f)
        {
            float k = volume / 0.25f;
            targetPos = Mathf.Lerp(0f, quietPositionAmplitude, k);
            targetRot = Mathf.Lerp(0f, quietRotationAmplitude, k);
        }
        else
        {
            float k = (volume - 0.25f) / 0.75f;
            targetPos = Mathf.Lerp(quietPositionAmplitude, loudPositionAmplitude, k);
            targetRot = Mathf.Lerp(quietRotationAmplitude, loudRotationAmplitude, k);
        }

        float tt = Mathf.Clamp01(volume);
        targetPositionAmplitude = targetPos;
        targetRotationAmplitude = targetRot;
        targetNoiseSpeed = Mathf.Lerp(quietNoiseSpeed, loudNoiseSpeed, tt);
        targetAmplitudeVariation = Mathf.Lerp(quietAmplitudeVariation, loudAmplitudeVariation, tt);
        targetVariationSpeed = Mathf.Lerp(quietVariationSpeed, loudVariationSpeed, tt);
    }

    private void LateUpdate()
    {
        if (!shakeAlways) return;

        float dt = Time.deltaTime;
        float volume = ReadVolume();
        ApplyVolumeTargets(volume);

        float k = 1f - Mathf.Exp(-lerpSpeed * dt);
        positionAmplitude = Mathf.Lerp(positionAmplitude, targetPositionAmplitude, k);
        rotationAmplitude = Mathf.Lerp(rotationAmplitude, targetRotationAmplitude, k);
        noiseSpeed = Mathf.Lerp(noiseSpeed, targetNoiseSpeed, k);
        amplitudeVariation = Mathf.Lerp(amplitudeVariation, targetAmplitudeVariation, k);
        variationSpeed = Mathf.Lerp(variationSpeed, targetVariationSpeed, k);

        if (positionAmplitude < 0.0005f && rotationAmplitude < 0.0005f)
        {
            transform.localPosition = baseLocalPosition;
            transform.localEulerAngles = baseLocalEuler;
            return;
        }

        float time = Time.time;

        float breathe = Mathf.Lerp(
            1f - amplitudeVariation,
            1f,
            (Mathf.Sin(time * variationSpeed) + 1f) * 0.5f
        );

        float burst = 0f;
        if (burstTimeLeft > 0f)
        {
            burstTimeLeft -= dt;
            burst = Mathf.Clamp01(burstTimeLeft / burstDuration) * (burstMultiplier - 1f);
        }
        else
        {
            burstTimer -= dt;
            if (burstTimer <= 0f)
            {
                burstTimeLeft = burstDuration;
                ScheduleNextBurst();
            }
        }

        float strength = breathe + burst;

        float nx = (Mathf.PerlinNoise(time * noiseSpeed, 0f) - 0.5f) * 2f;
        float ny = (Mathf.PerlinNoise(0f, time * noiseSpeed) - 0.5f) * 2f;
        float nz = (Mathf.PerlinNoise(time * noiseSpeed * 0.5f, 100f) - 0.5f) * 2f;

        Vector3 offset = new Vector3(nx, ny, nz) * positionAmplitude * strength;
        Vector3 rotOffset = new Vector3(ny, nx, nz) * rotationAmplitude * strength;

        transform.localPosition = baseLocalPosition + offset;
        transform.localEulerAngles = baseLocalEuler + rotOffset;
    }

    private void ScheduleNextBurst()
    {
        burstTimer = Random.Range(burstMinDelay, burstMaxDelay);
    }
}