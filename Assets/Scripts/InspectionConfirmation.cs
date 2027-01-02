using UnityEngine;

namespace JOML
{
    public class InspectionConfirmation : MonoBehaviour, IPlayerInteractable
    {
        [SerializeField] private GameObject checkmark;
        [SerializeField] private bool anomalyDetected;
        [SerializeField, Min(0f)] private float confirmationDelay = 1f;

        private PlayerController lockedPlayer;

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
            if (!CanInteract || !RunManager.Instance.TryCompleteInspection(anomalyDetected, confirmationDelay, ReleaseMovement))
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
            ReleaseMovement();
        }

        private void ReleaseMovement()
        {
            if (lockedPlayer != null)
                lockedPlayer.SetMovementLocked(false);

            lockedPlayer = null;
        }
    }
}
