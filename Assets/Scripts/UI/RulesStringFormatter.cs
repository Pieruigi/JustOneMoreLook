using TMPro;
using UnityEngine;

namespace JOML.UI
{


    public class RulesStringFormatter : MonoBehaviour
    {
        [SerializeField]
        TMP_Text textField;

        string original;

        private void Awake()
        {
            original = textField.text;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            UpdateText();
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnEnable()
        {
            UpdateText();
            
        }

        private void OnDisable()
        {
            
        }

        void UpdateText()
        {
            if (!RunManager.Instance) return;
            textField.SetText(original, RunManager.Instance.CurrentDay);
        }
    }
}