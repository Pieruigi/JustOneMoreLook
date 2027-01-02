using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace JOML
{
    public class PropsRandomizer : MonoBehaviour, IAnomalyRandomizer
    {
        [SerializeField]
        List<GameObject> props;

        [SerializeField]
        int min = 1, max = 1;

        [SerializeField] private bool allowAnomaly = true;
        [SerializeField] private Transform revealCameraPivot;

        private (GameObject hidden, GameObject shown)? originalSwap;

        public bool AllowAnomaly => allowAnomaly;
        public Transform RevealCameraPivot => revealCameraPivot;

        public bool CanGenerateAnomaly()
        {
            return TryGetAnomalyCounts(out _, out _);
        }

        public bool TryGenerateAnomaly()
        {
            if (!TryGetAnomalyCounts(out int activeCount, out int inactiveCount))
                return false;

            var hide = activeCount > 0 ? PickProp(true, activeCount) : null;
            var show = inactiveCount > 0 ? PickProp(false, inactiveCount) : null;
            originalSwap = (hide, show);

            if (hide != null)
                hide.SetActive(false);
            if (show != null)
                show.SetActive(true);

            return true;
        }

        public bool TryRestoreOriginalState()
        {
            if (!originalSwap.HasValue || !isActiveAndEnabled)
                return false;

            var (hidden, shown) = originalSwap.Value;
            if ((!ReferenceEquals(hidden, null) && hidden == null) || (!ReferenceEquals(shown, null) && shown == null))
                return false;

            if (shown != null)
                shown.SetActive(false);
            if (hidden != null)
                hidden.SetActive(true);

            return true;
        }

        public void ClearOriginalState()
        {
            originalSwap = null;
        }

        private bool TryGetAnomalyCounts(out int activeCount, out int inactiveCount)
        {
            activeCount = inactiveCount = 0;
            if (!AllowAnomaly || !isActiveAndEnabled || originalSwap.HasValue || props == null || min < 0 || max < min
                || max > props.Count || !AnomalyVariants.AreIndependent(props, transform))
            {
                return false;
            }

            foreach (var prop in props)
            {
                if (prop.activeSelf)
                    activeCount++;
                else
                    inactiveCount++;
            }

            return activeCount >= min && activeCount <= max
                && (activeCount > min || activeCount < max || activeCount > 0 && inactiveCount > 0);
        }

        private GameObject PickProp(bool active, int count)
        {
            int index = Random.Range(0, count);
            return props.Where(prop => prop.activeSelf == active).ElementAt(index);
        }

        private void Awake()
        {
            if(props.Count < max)
            {
                Debug.LogError("ERROR - No enough props");
                return;
            }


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
            foreach (GameObject prop in props)
                prop.SetActive(false);

            int count = Random.Range(min, max+1);

            GameObject[] array = new GameObject[props.Count];
            props.CopyTo(array);
            var temp = array.ToList();

            for(int i=0; i<count; i++)
            {
                int rnd = Random.Range(0, temp.Count);
                var obj = temp[rnd];
                temp.Remove(obj);
                obj.SetActive(true);
            }

            //props[Random.Range(0, props.Count)].SetActive(true);
        }
    }

}
