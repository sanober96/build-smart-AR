using RenderScripter.BuildSmart.Core;
using RenderScripter.BuildSmart.Utils;
using UnityEngine;

namespace RenderScripter.BuildSmart
{
    public class BrickMovementManager : MonoBehaviour
    {
        private GameObject _lastSelectedBrickForMovement;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _lastSelectedBrickForMovement = null;
        }
        
        public void UpdateLastSelectedBrickForMovement(GameObject brick)
        {
            _lastSelectedBrickForMovement = brick;
        }
        
        public void ToggleMovementTool()
        {
            
            Debug.Log(_lastSelectedBrickForMovement);
            if (_lastSelectedBrickForMovement == null) return;
            
            if (_lastSelectedBrickForMovement.TryGetComponent<BrickAxisController>(out var controller))
            {
                controller.Toggle();
            }
        }
    }
    
}
