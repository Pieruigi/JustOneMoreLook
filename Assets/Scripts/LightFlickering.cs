
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class LightFlickering : MonoBehaviour
{
    [Header("Lights")]
    [SerializeField] private List<Light> lights = new List<Light>();

    [Header("General")]
    [SerializeField] private bool playOnEnable = true;

    [Header("Flickering Intensity")]
    [SerializeField, Range(0f, 1f)]
    private float minIntensity = 0.1f;

    [SerializeField, Range(1f, 2f)]
    private float maxIntensity = 1.1f;

    [SerializeField, Range(0f, 1f)]
    private float blackoutChance = 0.2f;

    [Header("Time Between Flickers")]
    [SerializeField] private float minInterval = 2f;
    [SerializeField] private float maxInterval = 8f;

    [Header("Flickering Duration")]
    [SerializeField] private float minDuration = 0.2f;
    [SerializeField] private float maxDuration = 1.5f;

    [Header("Flickering Speed")]
    [SerializeField] private float minSpeed = 0.03f;
    [SerializeField] private float maxSpeed = 0.12f;

    private float[] originalIntensities;
    private Coroutine flickerCoroutine;

    private void Awake()
    {
        lights = GetComponentsInChildren<Light>().ToList();

        originalIntensities = new float[lights.Count];

        for (int i = 0; i < lights.Count; i++)
        {
            if (lights[i] != null)
                originalIntensities[i] = lights[i].intensity;
        }
    }

    private void OnEnable()
    {
        if (playOnEnable)
            StartFlickering();
    }

    private void OnDisable()
    {
        StopFlickering();
    }

    public void StartFlickering()
    {
        StopFlickering();
        
        flickerCoroutine = StartCoroutine(FlickerLoop());
    }

    public void StopFlickering()
    {
        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
            flickerCoroutine = null;
        }

        SetIntensityMultiplier(1f);
    }

    public void TriggerFlicker(float duration = 1f)
    {
        StopFlickering();
        flickerCoroutine = StartCoroutine(SingleFlicker(duration));
    }

    private IEnumerator FlickerLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(
                Random.Range(minInterval, maxInterval));

            yield return Flicker(
                Random.Range(minDuration, maxDuration));
        }
    }

    private IEnumerator SingleFlicker(float duration)
    {
        yield return Flicker(duration);
        flickerCoroutine = null;
    }

    private IEnumerator Flicker(float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float multiplier = Random.value < blackoutChance
                ? 0f
                : Random.Range(minIntensity, maxIntensity);

            SetIntensityMultiplier(multiplier);

            float delay = Mathf.Min(
                Random.Range(minSpeed, maxSpeed),
                duration - elapsed);

            delay = Mathf.Max(0.001f, delay);

            yield return new WaitForSeconds(delay);

            elapsed += delay;
        }

        SetIntensityMultiplier(1f);
    }

    private void SetIntensityMultiplier(float multiplier)
    {
        if (originalIntensities == null)
            return;

        for (int i = 0; i < originalIntensities.Length; i++)
        {
            if (lights[i] != null)
                lights[i].intensity = originalIntensities[i] * multiplier;
        }
    }
}
