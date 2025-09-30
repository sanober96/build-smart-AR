using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RenderScripter.BuildSmart.Utils
{
    public class ToggleIcons : MonoBehaviour
    {
        [SerializeField] private Sprite stopSprite;
        [SerializeField] private Sprite resumeSprite;
        [SerializeField] private Image icon;
        
        private bool _isStopped;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _isStopped = false;
        }
        
        public void Toggle()
        {
            _isStopped = !_isStopped;
            icon.sprite = _isStopped ? resumeSprite : stopSprite;
        }
    }
}

