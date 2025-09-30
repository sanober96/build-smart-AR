using UnityEngine;

namespace RenderScripter.BuildSmart
{
    public class MoveBaseUp : MonoBehaviour
    {
        [SerializeField] private float upValue = 0.1f;
        
        public void TranslateUp()
        {
            gameObject.transform.position += Vector3.up * upValue;
        }
    }
    
}
