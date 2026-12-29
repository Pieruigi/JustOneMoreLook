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

        [SerializeField]
        GameObject roomGroup;

        public int CurrentDay { get; set; } = 1;

        DayPhase dayPhase;

        public DayPhase DayPhase => dayPhase;

        public bool changingPhase = false;

        int tagetDay = 10;

        bool anomalyExists = false;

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

            dayPhase = DayPhase.Observation;
        }

        public void ReportObservationCompleted()
        {
            if (changingPhase) return;

            changingPhase = true;

            StartCoroutine(DoChangePhase());

            IEnumerator DoChangePhase()
            {
                // Add some camera effect here
                // DoCameraEffect(); // Let's say it lasts 2 seconds

                yield return new WaitForSeconds(1f);


                if (dayPhase == DayPhase.Observation)
                {
                    // Does something change in the room?
                    // RandomizeAnomaly();

                    dayPhase = DayPhase.Inspection;

                    changingPhase = false;

                    OnObservationCompleted?.Invoke();
                }
            }
        }

        public void ReportInspectionCompleted(bool anomalyFound)
        {
            if (changingPhase) return;

            changingPhase = true;

            StartCoroutine(DoChangePhase());
            
            IEnumerator DoChangePhase()
            {
                // Add some camera effect here
                // DoCameraEffect(); // Let's say it lasts 2 seconds

                yield return new WaitForSeconds(1f);

                
                if(anomalyFound != anomalyExists)
                {
                    Debug.Log("TEST - You are dead");
                    // You die
                    OnRunFailed?.Invoke();
                }
                else
                {
                    if (CurrentDay < tagetDay)
                    {
                        CurrentDay++;
                        dayPhase = DayPhase.Observation;
                        changingPhase = false;

                        OnInspectionCompleted?.Invoke();
                    }
                    else
                    {
                        Debug.Log("TEST - Run succeeded");
                        OnRunSucceeded?.Invoke();

                    }
                }

            

            }
        }
    }
}