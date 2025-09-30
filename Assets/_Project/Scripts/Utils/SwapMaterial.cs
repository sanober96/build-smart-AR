using UnityEngine;

namespace RenderScripter.BuildSmart.Utils
{
    public class SwapMaterial : MonoBehaviour
    {
        [SerializeField] private Material defautMaterial;
        [SerializeField] private Material selectedMaterial;
        
        public void SwapToSelectedMaterial()
        {
            if (selectedMaterial == null) return;
            
            if (GetComponent<MeshRenderer>().sharedMaterial == selectedMaterial) return;
            
            GetComponent<MeshRenderer>().sharedMaterial = selectedMaterial;
        }
        
        public void SwapToDefaultMaterial()
        {
            if (defautMaterial == null) return;
            
            if (GetComponent<MeshRenderer>().sharedMaterial == defautMaterial) return;
            
            GetComponent<MeshRenderer>().sharedMaterial = defautMaterial;
        }
    }
    
}
