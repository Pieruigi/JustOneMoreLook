using UnityEngine;

namespace JOML
{
    public class InspectionConfirmation : MonoBehaviour, IPlayerInteractable
    {
        [SerializeField] private GameObject checkmark;
        [SerializeField] private bool anomalyDetected;
        [SerializeField] private TransitionEffect transitionEffect;

        public string Hint => "[E] Confirm";

        public bool CanInteract
        {
            get
            {
                var run = RunManager.Instance;
                return isActiveAndEnabled && run != null && run.DayPhase == DayPhase.Inspection && !run.changingPhase;
            }
        }

        public bool TryInteract(PlayerController player)
        {
            if (!CanInteract || !RunManager.Instance.TryCompleteInspection(anomalyDetected, transitionEffect, ResetCheckmark))
                return false;

            checkmark.SetActive(true);
            return true;
        }

        private void OnEnable()
        {
            ResetCheckmark();
        }

        private void ResetCheckmark()
        {
            if (checkmark != null)
                checkmark.SetActive(false);
        }
    }
}
