using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace JOML.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class AnomalyDebugUI : MonoBehaviour
    {
        [SerializeField] private AnomalyManager anomalyManager;
        [SerializeField] private bool showAnomalyDebugUI = true;

        private TextMeshProUGUI label;

        public bool ShowAnomalyDebugUI => showAnomalyDebugUI;

        private void Awake()
        {
            label = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            RunManager.OnObservationCompleted += Refresh;
            RunManager.OnInspectionCompleted += Hide;
            RunManager.OnRunStarted += Hide;
            RunManager.OnRunFailed += Hide;
            Refresh();
        }

        private void OnDisable()
        {
            RunManager.OnObservationCompleted -= Refresh;
            RunManager.OnInspectionCompleted -= Hide;
            RunManager.OnRunStarted -= Hide;
            RunManager.OnRunFailed -= Hide;
            Hide();
        }

        private void Refresh()
        {
            var run = RunManager.Instance;
            if (!ShowAnomalyDebugUI || run == null || run.RunEnded || run.DayPhase != DayPhase.Inspection)
            {
                Hide();
                return;
            }

            var randomizer = anomalyManager != null ? anomalyManager.LastGeneratedRandomizer : null;
            label.text = randomizer != null ? "Anomaly: YES\nPath: " + GetPath(randomizer.transform) : "Anomaly: NO";
            label.enabled = true;
        }

        private void Hide()
        {
            label.enabled = false;
            label.text = string.Empty;
        }

        private static string GetPath(Transform target)
        {
            var segments = new Stack<string>();
            for (var current = target; current != null; current = current.parent)
                segments.Push(current.name);

            return string.Join("/", segments);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += RefreshAfterInspectorChange;
        }

        private void RefreshAfterInspectorChange()
        {
            if (this != null && Application.isPlaying && isActiveAndEnabled && label != null)
                Refresh();
        }
#endif
    }
}
