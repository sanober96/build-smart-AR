using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace RenderScripter.BuildSmart.Core
{
    public class BrickAxisController : MonoBehaviour
    {
        [SerializeField] private GameObject _axis;
        
        private void Activate()
        {
            _axis.SetActive(true);
        }

        private void Deactivate()
        {
            _axis.SetActive(false);
        }

        public void Toggle()
        {
            if (_axis.activeInHierarchy)
            {
                Deactivate();
            }
            else
            {
                Activate();
            }
        }
            
    }
 
}
