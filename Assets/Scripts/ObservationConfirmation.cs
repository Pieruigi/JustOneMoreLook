using UnityEngine;

namespace JOML
{
    public class ObservationConfirmation : MonoBehaviour, IPlayerInteractable
    {
        [SerializeField] private GameObject checkmark;
        [SerializeField] private TransitionEffect transitionEffect;

        public string Hint => "[E] Confirm";

        public bool CanInteract
        {
            get
            {
                var run = RunManager.Instance;
                return isActiveAndEnabled && run != null && run.DayPhase == DayPhase.Observation && !run.changingPhase;
            }
        }

        public bool TryInteract(PlayerController player)
        {
            if (!CanInteract || !RunManager.Instance.TryCompleteObservation(transitionEffect, ResetCheckmark))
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
