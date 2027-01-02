using UnityEngine;

namespace JOML
{
    public class TrainCar : MonoBehaviour
    {
        [SerializeField]
        float offset;

        private void Awake()
        {
            
            //animator.StopPlayback();
            
            //animator.playbackTime = offset;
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

        private void OnEnable()
        {
            var animator = GetComponent<Animator>();
            animator.SetFloat("Offset", offset);
        }
    }
}