using UnityEngine;

public class FPSClamper : MonoBehaviour
{

    [SerializeField]
    int target = -1;
    private void Awake()
    {
        Application.targetFrameRate = target;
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
