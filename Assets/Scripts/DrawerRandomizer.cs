using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace JOML
{
    public class DrawerRandomizer : MonoBehaviour
    {
        [SerializeField]
        List<GameObject> openList;

        [SerializeField]
        List<GameObject> closedList;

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