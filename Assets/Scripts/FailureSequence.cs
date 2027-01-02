using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace JOML
{
    public class FailureSequence : MonoBehaviour
    {
        [SerializeField] private Transform playerCamera;
        [SerializeField] private GameObject inspectionCanvas;
        [SerializeField] private GameObject missedAnomalyCanvas;
        [SerializeField] private GameObject falseAnomalyCanvas;
        [SerializeField] private TransitionEffect failureToAnomaly;
        [SerializeField] private TransitionEffect anomalyToOriginal;
        [SerializeField, Min(0f)] private float jumpscareHold = 1f;
        [SerializeField, Min(0f)] private float modifiedStateHold = 1f;
        [SerializeField, Min(0f)] private float originalStateHold = 2f;
        [SerializeField] private UnityEvent onCompleted = new UnityEvent();

        private IAnomalyRandomizer randomizer;
        private TransitionEffect runningEffect;
        private Coroutine sequence;
        private Pose cameraBeforeFailure;
        private bool cameraOverridden;
        private bool waitingForInitialTransition;
        private bool revealAnomaly;

        internal void PresentFailure(GameObject room, bool missedAnomaly, IAnomalyRandomizer source)
        {
            waitingForInitialTransition = true;
            randomizer = source;

            var content = missedAnomaly ? missedAnomalyCanvas : falseAnomalyCanvas;
            var pivots = room != null ? room.GetComponentInChildren<FailureCameraPivots>(true) : null;
            bool shown = content != null && inspectionCanvas != null;
            if (shown)
            {
                inspectionCanvas.SetActive(false);
                content.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Failure sequence is missing an inspection or failure canvas.", this);
            }

            if (playerCamera != null)
                cameraBeforeFailure = new Pose(playerCamera.localPosition, playerCamera.localRotation);

            cameraOverridden = TryFrame(pivots != null ? pivots.Chalkboard : null, "chalkboard");
            revealAnomaly = missedAnomaly && shown && cameraOverridden;
        }

        internal void ContinueAfterInitialTransition()
        {
            if (!waitingForInitialTransition)
                return;

            waitingForInitialTransition = false;
            if (isActiveAndEnabled)
                sequence = StartCoroutine(Play());
            else
            {
                Debug.LogWarning("Failure sequence is disabled.", this);
                Complete();
            }
        }

        private IEnumerator Play()
        {
            yield return new WaitForSecondsRealtime(jumpscareHold);

            if (revealAnomaly)
                yield return Reveal();

            Complete();
        }

        private IEnumerator Reveal()
        {
            var source = randomizer as Component;
            var pivot = source != null ? randomizer.RevealCameraPivot : null;
            if (!IsValidPivot(pivot))
            {
                Debug.LogWarning("Cannot reveal the anomaly because its randomizer or reveal camera pivot is missing or inactive.", this);
                yield break;
            }

            bool framed = false;
            yield return PlayEffect(failureToAnomaly, () => framed = TryFrame(pivot, "anomaly"));
            if (!framed)
                yield break;

            yield return new WaitForSecondsRealtime(modifiedStateHold);
            bool restored = false;
            yield return PlayEffect(anomalyToOriginal, () =>
            {
                restored = source != null && randomizer.TryRestoreOriginalState();
                if (!restored)
                    Debug.LogWarning("Cannot restore the anomaly's original state for the failure reveal.", this);
            });

            if (restored)
                yield return new WaitForSecondsRealtime(originalStateHold);
        }

        private IEnumerator PlayEffect(TransitionEffect effect, Action midpoint)
        {
            bool finished = false;
            if (effect == null || !effect.TryPlay(midpoint, reachedMidpoint =>
            {
                if (!reachedMidpoint)
                    Debug.LogWarning("A failure reveal transition was interrupted before its midpoint.", this);

                finished = true;
            }))
            {
                Debug.LogWarning("Cannot start a failure reveal transition. Check its reference and whether another effect is playing.", this);
                yield break;
            }

            runningEffect = effect;
            yield return new WaitUntil(() => finished);
            runningEffect = null;
        }

        private static bool IsValidPivot(Transform pivot)
        {
            return pivot != null && pivot.gameObject.activeInHierarchy;
        }

        private bool TryFrame(Transform pivot, string subject)
        {
            if (playerCamera == null || !IsValidPivot(pivot))
            {
                Debug.LogWarning($"Cannot frame the {subject}: the player camera or pivot is missing or inactive.", this);
                return false;
            }

            playerCamera.SetPositionAndRotation(pivot.position, pivot.rotation);
            return true;
        }

        private void Complete()
        {
            sequence = null;
            randomizer = null;
            onCompleted.Invoke();
        }

        internal void ResetSequence()
        {
            if (sequence != null)
                StopCoroutine(sequence);
            if (runningEffect != null)
                runningEffect.Cancel();

            sequence = null;
            runningEffect = null;
            waitingForInitialTransition = false;
            revealAnomaly = false;
            randomizer = null;

            if (cameraOverridden && playerCamera != null)
                playerCamera.SetLocalPositionAndRotation(cameraBeforeFailure.position, cameraBeforeFailure.rotation);
            cameraOverridden = false;

            if (missedAnomalyCanvas != null)
                missedAnomalyCanvas.SetActive(false);
            if (falseAnomalyCanvas != null)
                falseAnomalyCanvas.SetActive(false);
        }

        private void OnDisable()
        {
            ResetSequence();
        }
    }
}
