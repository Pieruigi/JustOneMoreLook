using UnityEngine;

namespace JOML
{
    
    public class FlipRandomizer : MonoBehaviour, IAnomalyRandomizer
    {
        [SerializeField]
        bool x = false, y = false, z = false;

        [SerializeField] private bool allowAnomaly = true;
        [SerializeField] private Transform revealCameraPivot;

        private Vector3? scaleBeforeAnomaly;

        public bool AllowAnomaly => allowAnomaly;
        public Transform RevealCameraPivot => revealCameraPivot;

        public bool CanGenerateAnomaly()
        {
            var scale = transform.localScale;
            return AllowAnomaly && isActiveAndEnabled && !scaleBeforeAnomaly.HasValue
                && (x && scale.x != 0f || y && scale.y != 0f || z && scale.z != 0f);
        }

        public bool TryGenerateAnomaly()
        {
            if (!CanGenerateAnomaly())
                return false;

            var scale = transform.localScale;
            scaleBeforeAnomaly = scale;
            transform.localScale = new Vector3(x ? -scale.x : scale.x, y ? -scale.y : scale.y, z ? -scale.z : scale.z);
            return true;
        }

        public bool TryRestoreOriginalState()
        {
            if (!scaleBeforeAnomaly.HasValue)
                return false;

            transform.localScale = scaleBeforeAnomaly.Value;
            return true;
        }

        public void ClearOriginalState()
        {
            scaleBeforeAnomaly = null;
        }

        private void OnDisable()
        {
            // Restore the pre-anomaly scale before the next normal OnEnable roll.
            TryRestoreOriginalState();
            ClearOriginalState();
        }

        

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnEnable()
        {
            
            if (!x && !y && !z) return;

            var scale = transform.localScale;
            if(x)
                scale.x *= Random.Range(0,2) == 0 ? 1 : -1;
            if (y)
                scale.y *= Random.Range(0, 2) == 0 ? 1 : -1;
            if (z)
                scale.z *= Random.Range(0, 2) == 0 ? 1 : -1;

            transform.localScale = scale;
        }
    }
}
