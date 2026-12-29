using UnityEngine;

namespace JOML
{
    public class RunManager : Singleton<RunManager>
    {

        public int CurrentDay { get; set; } = 1;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartNewRun();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void StartNewRun()
        {
            CurrentDay = 1;
        }
    }
}