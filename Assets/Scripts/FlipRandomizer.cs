using UnityEngine;

namespace JOML
{
    
    public class FlipRandomizer : MonoBehaviour
    {
        [SerializeField]
        bool x = false, y = false, z = false;

        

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