using UnityEngine;

namespace JOML
{
    public class ObservationConfirmation : MonoBehaviour, IPlayerInteractable
    {
        [SerializeField] private GameObject checkmark;
        [SerializeField, Min(0f)] private float confirmationDelay = 1f;

        private PlayerController lockedPlayer;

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
            if (!CanInteract || !RunManager.Instance.TryCompleteObservation(confirmationDelay))
                return false;

            checkmark.SetActive(true);
            lockedPlayer = player;
            player.SetMovementLocked(true);
            return true;
        }

        private void OnEnable()
        {
            checkmark.SetActive(false);
        }

        private void OnDisable()
        {
            // BlackboardRules hides this canvas when the phase changes.
            if (lockedPlayer != null)
                lockedPlayer.SetMovementLocked(false);

            lockedPlayer = null;
        }
    }
}
