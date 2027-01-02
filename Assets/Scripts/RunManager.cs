using System;
using UnityEngine;
using UnityEngine.Events;

namespace JOML
{
    public enum DayPhase { Observation, Inspection }

    public class RunManager : Singleton<RunManager>
    {
        public static UnityAction OnObservationCompleted;

        public static UnityAction OnInspectionCompleted;

        public static UnityAction OnRunSucceeded;
        public static UnityAction OnRunFailed;
        public static UnityAction OnRunStarted;

        [SerializeField] private RoomRandomizer roomGroup;
        [SerializeField] private AnomalyManager anomalyManager;
        [SerializeField] private PlayerController player;
        [SerializeField] private TransitionEffect observationEffect;
        [SerializeField] private TransitionEffect inspectionEffect;
        [SerializeField] private FailureSequence failureSequence;

        public int CurrentDay { get; set; } = 1;

        DayPhase dayPhase;

        public DayPhase DayPhase => dayPhase;

        public bool changingPhase = false;

        int tagetDay = 10;

        bool anomalyExists;
        private bool runEnded;
        private TransitionEffect activeTransition;

        public bool RunEnded => runEnded;

        void Start()
        {
            StartNewRun();
        }

        void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.I))
            {
                ReportObservationCompleted();
            }
            if (Input.GetKeyDown(KeyCode.Y))
            {
                ReportInspectionCompleted(true);
            }
            if (Input.GetKeyDown(KeyCode.N))
            {
                ReportInspectionCompleted(false);
            }
#endif
        }

        public void StartNewRun()
        {
            CancelTransition();
            if (failureSequence != null)
                failureSequence.ResetSequence();
            if (anomalyManager != null)
            {
                if (anomalyManager.LastGeneratedRandomizer != null && anomalyManager.LastGeneratedRandomizer is IAnomalyRandomizer randomizer)
                    randomizer.TryRestoreOriginalState();
                anomalyManager.ClearLastAnomaly();
            }
            CurrentDay = 1;
            anomalyExists = false;
            runEnded = false;
            changingPhase = false;
            dayPhase = DayPhase.Observation;
            if (player != null)
                player.SetControlsLocked(false);
            OnRunStarted?.Invoke();
        }

        public void ReportObservationCompleted()
        {
            TryCompleteObservation(observationEffect);
        }

        public bool TryCompleteObservation(TransitionEffect effect, Action onInterrupted = null)
        {
            return TryTransition(DayPhase.Observation, effect, CompleteObservation, onInterrupted);
        }

        private void CompleteObservation()
        {
            anomalyExists = anomalyManager != null && anomalyManager.TryGenerateAnomaly(roomGroup != null ? roomGroup.CurrentRoom : null);
            dayPhase = DayPhase.Inspection;

            OnObservationCompleted?.Invoke();
        }

        public void ReportInspectionCompleted(bool anomalyFound)
        {
            TryCompleteInspection(anomalyFound, inspectionEffect);
        }

        public bool TryCompleteInspection(bool anomalyFound, TransitionEffect effect, Action onInterrupted = null)
        {
            return TryTransition(DayPhase.Inspection, effect, () => CompleteInspection(anomalyFound), onInterrupted);
        }

        private void CompleteInspection(bool anomalyFound)
        {
            if (anomalyFound != anomalyExists)
            {
                runEnded = true;
                Debug.Log("TEST - You are dead");
                if (failureSequence != null)
                {
                    var source = anomalyManager != null ? anomalyManager.LastGeneratedRandomizer as IAnomalyRandomizer : null;
                    failureSequence.PresentFailure(roomGroup != null ? roomGroup.CurrentRoom : null, anomalyExists, source);
                }
                else
                {
                    Debug.LogWarning("Cannot present failure: no FailureSequence is assigned.", this);
                }
                OnRunFailed?.Invoke();
            }
            else if (CurrentDay < tagetDay)
            {
                CurrentDay++;
                anomalyExists = false;
                dayPhase = DayPhase.Observation;

                OnInspectionCompleted?.Invoke();
                if (anomalyManager != null)
                    anomalyManager.ClearLastAnomaly();
            }
            else
            {
                runEnded = true;
                Debug.Log("TEST - Run succeeded");
                OnRunSucceeded?.Invoke();
            }
        }

        private bool TryTransition(DayPhase from, TransitionEffect effect, Action midpoint, Action onInterrupted)
        {
            if (!isActiveAndEnabled || changingPhase || runEnded || dayPhase != from || effect == null || player == null)
                return false;

            if (!effect.TryPlay(midpoint, reachedMidpoint =>
            {
                activeTransition = null;
                changingPhase = runEnded;
                if (player != null)
                    player.SetControlsLocked(runEnded);
                if (!reachedMidpoint)
                    onInterrupted?.Invoke();
                else if (runEnded && isActiveAndEnabled && failureSequence != null)
                    failureSequence.ContinueAfterInitialTransition();
            }))
                return false;

            activeTransition = effect;
            changingPhase = true;
            player.SetControlsLocked(true);
            return true;
        }

        private void OnDisable()
        {
            CancelTransition();
            if (failureSequence != null)
                failureSequence.ResetSequence();
        }

        private void CancelTransition()
        {
            if (activeTransition != null)
                activeTransition.Cancel();
        }
    }
}
