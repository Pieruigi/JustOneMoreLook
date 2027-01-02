using System.Collections;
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

        [SerializeField] private RoomRandomizer roomGroup;
        [SerializeField] private AnomalyManager anomalyManager;

        public int CurrentDay { get; set; } = 1;

        DayPhase dayPhase;

        public DayPhase DayPhase => dayPhase;

        public bool changingPhase = false;

        int tagetDay = 10;

        bool anomalyExists;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartNewRun();
        }

        // Update is called once per frame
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
            CurrentDay = 1;

            anomalyExists = false;
            dayPhase = DayPhase.Observation;
        }

        public void ReportObservationCompleted()
        {
            TryCompleteObservation(1f);
        }

        public bool TryCompleteObservation(float delay)
        {
            if (changingPhase || dayPhase != DayPhase.Observation)
                return false;

            changingPhase = true;
            StartCoroutine(CompleteObservation(delay));
            return true;
        }

        private IEnumerator CompleteObservation(float delay)
        {
            yield return new WaitForSeconds(delay);

            anomalyExists = anomalyManager != null && anomalyManager.TryGenerateAnomaly(roomGroup != null ? roomGroup.CurrentRoom : null);
            dayPhase = DayPhase.Inspection;
            changingPhase = false;

            OnObservationCompleted?.Invoke();
        }

        public void ReportInspectionCompleted(bool anomalyFound)
        {
            TryCompleteInspection(anomalyFound, 1f);
        }

        public bool TryCompleteInspection(bool anomalyFound, float delay, UnityAction onCompleted = null)
        {
            if (changingPhase || dayPhase != DayPhase.Inspection)
                return false;

            changingPhase = true;
            StartCoroutine(CompleteInspection(anomalyFound, delay, onCompleted));
            return true;
        }

        private IEnumerator CompleteInspection(bool anomalyFound, float delay, UnityAction onCompleted)
        {
            yield return new WaitForSeconds(delay);

            if (anomalyFound != anomalyExists)
            {
                Debug.Log("TEST - You are dead");
                OnRunFailed?.Invoke();
            }
            else if (CurrentDay < tagetDay)
            {
                CurrentDay++;
                anomalyExists = false;
                dayPhase = DayPhase.Observation;
                changingPhase = false;
                OnInspectionCompleted?.Invoke();
            }
            else
            {
                Debug.Log("TEST - Run succeeded");
                OnRunSucceeded?.Invoke();
            }

            onCompleted?.Invoke();
        }
    }
}
