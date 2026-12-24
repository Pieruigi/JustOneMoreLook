using UnityEngine;

namespace JOML
{
    public class TrainCar : MonoBehaviour
    {
        [SerializeField]
        float offset;

        private void Awake()
        {
            var animator = GetComponent<Animator>();
            //animator.StopPlayback();
            //animator.SetFloat("Offset", offset);
            animator.playbackTime = offset;
            //animator.StartPlayback();
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}