using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace RenderScripter.BuildSmart.Utils
{
    [RequireComponent(typeof(ARRaycastManager))]
    public class BrickInteractionPlacer : MonoBehaviour
    {
        [SerializeField] private GameObject brickPrefab;
        
        private ARRaycastManager _arRaycastManager;
        private List<ARRaycastHit> _hits = new List<ARRaycastHit>();
        
        void Start()
        {
            _arRaycastManager = GetComponent<ARRaycastManager>();
        }

        void Update()
        {
            // Check for touch input or trigger button input from the XR Interaction Toolkit
            if (Input.touchCount > 0 || Input.GetButtonDown("Fire1"))
            {
                Vector2 touchPosition = Vector2.zero;

                // Get touch position if in AR mode, otherwise use the center of the screen or controller input
                if (Input.touchCount > 0)
                {
                    touchPosition = Input.GetTouch(0).position;
                }
                else
                {
                    touchPosition = new Vector2(Screen.width / 2, Screen.height / 2);
                }
                
                Debug.Log(touchPosition);

                var ray = Camera.main.ScreenPointToRay(touchPosition);
                if (!Physics.Raycast(ray, out RaycastHit hitInfo)) return;
                
                var hitObject = hitInfo.collider.gameObject;
                
                Debug.Log(hitObject);

                if (hitObject.CompareTag("Brick"))
                {
                    // Use the hit normal to determine placement direction  
                    PlaceCubeAtNormal(hitInfo);
                }

            }
        }

        private void PlaceCubeAtNormal(RaycastHit hitInfo)
        {
            Vector3 hitPosition = hitInfo.point;
            Vector3 normal = hitInfo.normal;

            // Calculate the new position based on the normal direction
            Vector3 newPosition = hitPosition + normal;

            // Instantiate a new cube at the calculated position
            Instantiate(brickPrefab, newPosition, Quaternion.identity);
        }
    }
    
}
