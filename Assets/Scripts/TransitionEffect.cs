using System;
using System.Collections;
using UnityEngine;

namespace JOML
{
    public class TransitionEffect : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float duration = 1f;
        [SerializeField, Range(0f, 0.06f)] private float horizontalDistortion = 0.025f;
        [SerializeField, Range(0f, 0.02f)] private float chromaticAberration = 0.006f;
        [SerializeField, Range(0f, 0.2f)] private float visualNoise = 0.06f;
        [SerializeField, Range(0f, 1f)] private float noiseIrregularity = 0.8f;
        [SerializeField, Range(0f, 0.15f)] private float brightnessVariation = 0.04f;
        [SerializeField, Range(0f, 0.5f)] private float darkening = 0.04f;
        [SerializeField, Min(0f)] private float frequency = 7f;
        [SerializeField] private AnimationCurve intensityCurve = new AnimationCurve(
            new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));

        private Coroutine playback;
        private Action<bool> onFinished;
        private bool reachedMidpoint;

        internal static TransitionEffect Active { get; private set; }
        internal float Intensity { get; private set; }
        internal float Elapsed { get; private set; }
        internal Vector4 Interference => new Vector4(horizontalDistortion, chromaticAberration, visualNoise, brightnessVariation);
        internal Vector4 Envelope => new Vector4(Intensity, darkening, frequency, Elapsed);
        internal float NoiseIrregularity => noiseIrregularity;

        internal bool TryPlay(Action midpoint, Action<bool> finished)
        {
            if (!isActiveAndEnabled || Active != null)
                return false;

            Active = this;
            reachedMidpoint = false;
            onFinished = finished;
            playback = StartCoroutine(Animate(Mathf.Max(0.01f, duration), midpoint));
            return true;
        }

        private IEnumerator Animate(float totalDuration, Action midpoint)
        {
            float start = Time.unscaledTime;
            try
            {
                while (Active == this)
                {
                    yield return null;
                    Elapsed = Time.unscaledTime - start;
                    float progress = Elapsed / totalDuration;

                    if (!reachedMidpoint && progress >= 0.5f)
                    {
                        reachedMidpoint = true;
                        Intensity = 1f;
                        midpoint();
                        continue;
                    }

                    if (progress >= 1f)
                        break;

                    Intensity = Mathf.Clamp01(intensityCurve.Evaluate(progress));
                }
            }
            finally
            {
                Finish();
            }
        }

        internal void Cancel()
        {
            if (playback != null)
                StopCoroutine(playback);

            Finish();
        }

        private void Finish()
        {
            if (Active != this)
                return;

            var finished = onFinished;
            playback = null;
            onFinished = null;
            Intensity = 0f;
            Elapsed = 0f;
            Active = null;
            finished?.Invoke(reachedMidpoint);
        }

        private void OnDisable()
        {
            Cancel();
        }
    }
}
