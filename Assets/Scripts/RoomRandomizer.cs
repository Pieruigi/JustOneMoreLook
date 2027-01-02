using UnityEngine;

namespace JOML
{
    public class RoomRandomizer : MonoBehaviour
    {
        [SerializeField]
        GameObject[] rooms;

        public GameObject CurrentRoom { get; private set; }

        
        private void Awake()
        {
            Randomize();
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
            RunManager.OnInspectionCompleted += HandleOnInspectionCompleted;
        }

        private void OnDisable()
        {
            RunManager.OnInspectionCompleted -= HandleOnInspectionCompleted;
        }

        private void HandleOnInspectionCompleted()
        {
                Randomize();
        }

        void HideAll()
        {
            foreach (GameObject room in rooms)
                room.SetActive(false);
        }

        void Randomize()
        {
            HideAll();
            CurrentRoom = rooms[Random.Range(0, rooms.Length)];
            CurrentRoom.SetActive(true);
        }
    }
}
