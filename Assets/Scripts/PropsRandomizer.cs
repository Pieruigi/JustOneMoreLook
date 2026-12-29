using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

namespace JOML
{
    public class PropsRandomizer : MonoBehaviour
    {
        [SerializeField]
        List<GameObject> props;

        [SerializeField]
        int min = 1, max = 1;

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
