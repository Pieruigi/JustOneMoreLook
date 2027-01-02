using System;
using UnityEngine;

namespace JOML
{
    public class BlackboardRules : MonoBehaviour
    {
        [SerializeField]
        GameObject observationCanvas, inspectionCanvas;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            observationCanvas.SetActive(true);
            inspectionCanvas.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnEnable()
        {
            RunManager.OnObservationCompleted += HandleOnObservationCompleted;
            RunManager.OnInspectionCompleted += HandleOnInspectionCompleted;
            RunManager.OnRunStarted += HandleOnInspectionCompleted;
        }

        private void OnDisable()
        {
            RunManager.OnObservationCompleted -= HandleOnObservationCompleted;
            RunManager.OnInspectionCompleted -= HandleOnInspectionCompleted;
            RunManager.OnRunStarted -= HandleOnInspectionCompleted;
        }

        private void HandleOnInspectionCompleted()
        {
            observationCanvas.SetActive (true);
            inspectionCanvas.SetActive (false);
        }

        private void HandleOnObservationCompleted()
        {
            ; observationCanvas.SetActive(false);
            inspectionCanvas.SetActive(true);
        }
    }
}
