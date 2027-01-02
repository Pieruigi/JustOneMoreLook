using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace JOML
{
    public class DrawerRandomizer : MonoBehaviour, IAnomalyRandomizer
    {
        [SerializeField]
        List<GameObject> openList;

        [SerializeField]
        List<GameObject> closedList;

        [SerializeField] private bool allowAnomaly = true;

        public bool AllowAnomaly => allowAnomaly;

        public bool CanGenerateAnomaly()
        {
            return GetOpenDrawerForAnomaly() >= 0;
        }

        public bool TryGenerateAnomaly()
        {
            int current = GetOpenDrawerForAnomaly();
            if (current < 0)
                return false;

            int next = Random.Range(0, openList.Count - 1);
            if (next >= current)
                next++;

            openList[current].SetActive(false);
            closedList[current].SetActive(true);
            closedList[next].SetActive(false);
            openList[next].SetActive(true);
            return true;
        }

        private int GetOpenDrawerForAnomaly()
        {
            if (!AllowAnomaly || !isActiveAndEnabled || openList == null || closedList == null
                || openList.Count < 2 || openList.Count != closedList.Count)
            {
                return -1;
            }

            var variants = new List<GameObject>(openList);
            variants.AddRange(closedList);
            if (!AnomalyVariants.AreIndependent(variants, transform))
                return -1;

            int current = -1;
            for (int i = 0; i < openList.Count; i++)
            {
                bool open = openList[i].activeSelf;
                if (open == closedList[i].activeSelf)
                    return -1;

                if (open)
                {
                    if (current >= 0)
                        return -1;

                    current = i;
                }
            }

            return current;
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
            // Close all
            for(int i = 0; i < openList.Count; i++)
            {
                openList[i].SetActive(false);
                closedList[i].SetActive(true);
            }

            // Randomize
            int rnd = Random.Range(0, openList.Count);

            openList[rnd].SetActive(true);
            closedList[rnd].SetActive(false);
        }
    }
}
