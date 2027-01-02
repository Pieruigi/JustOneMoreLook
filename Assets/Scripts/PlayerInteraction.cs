using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JOML
{
    public interface IPlayerInteractable
    {
        string Hint { get; }
        bool CanInteract { get; }
        bool TryInteract(PlayerController player);
    }

    [RequireComponent(typeof(PlayerController))]
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Transform view;
        [SerializeField] private TMP_Text hint;
        [SerializeField, Min(0.1f)] private float range = 3f;
        [SerializeField] private LayerMask raycastMask = Physics.DefaultRaycastLayers;

        private PlayerController player;

        private void Awake()
        {
            player = GetComponent<PlayerController>();
        }

        private void LateUpdate()
        {
            var target = FindTarget();
            if (target != null && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame
                && target.TryInteract(player))
            {
                target = null;
            }

            ShowHint(target?.Hint);
        }

        private IPlayerInteractable FindTarget()
        {
            if (Cursor.lockState != CursorLockMode.Locked || !player.isActiveAndEnabled || player.ControlsLocked)
                return null;

            if (Physics.Raycast(view.position, view.forward, out var hit, range, raycastMask, QueryTriggerInteraction.Collide)
                && hit.collider.TryGetComponent<IPlayerInteractable>(out var target) && target.CanInteract)
            {
                return target;
            }

            return null;
        }

        private void ShowHint(string text)
        {
            bool visible = text != null;
            if (visible && hint.text != text)
                hint.text = text;

            if (hint.gameObject.activeSelf != visible)
                hint.gameObject.SetActive(visible);
        }

        private void OnDisable()
        {
            if (hint != null)
                ShowHint(null);
        }
    }
}
