using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets;

namespace RenderScripter.BuildSmart.Utils
{
    public class ARPlaneVisualManager : MonoBehaviour
    {
        [SerializeField] private ARPlaneManager arPlaneManager;
        [SerializeField] private GameObject planePrefab;
        readonly List<ARFeatheredPlaneMeshVisualizerCompanion> featheredPlaneMeshVisualizerCompanions = new List<ARFeatheredPlaneMeshVisualizerCompanion>();
        private void OnEnable()
        {
            arPlaneManager.trackablesChanged.AddListener(OnPlaneChanged);
        }

        private void OnDisable()
        {
            arPlaneManager.trackablesChanged.RemoveListener(OnPlaneChanged);
        }
        
        void OnPlaneChanged(ARTrackablesChangedEventArgs<ARPlane> eventArgs)
        {
            if (eventArgs.added.Count > 0)
            {
                foreach (var plane in eventArgs.added)
                {
                    if (plane.TryGetComponent<ARFeatheredPlaneMeshVisualizerCompanion>(out var visualizer))
                    {
                        featheredPlaneMeshVisualizerCompanions.Add(visualizer);
                    }
                }
            }

            if (eventArgs.removed.Count > 0)
            {
                foreach (var plane in eventArgs.removed)
                {
                    if (plane.Value != null && plane.Value.TryGetComponent<ARFeatheredPlaneMeshVisualizerCompanion>(out var visualizer))
                        featheredPlaneMeshVisualizerCompanions.Remove(visualizer);
                }
            }

            // Fallback if the counts do not match after an update
            if (arPlaneManager.trackables.count != featheredPlaneMeshVisualizerCompanions.Count)
            {
                featheredPlaneMeshVisualizerCompanions.Clear();
                foreach (var trackable in arPlaneManager.trackables)
                {
                    if (trackable.TryGetComponent<ARFeatheredPlaneMeshVisualizerCompanion>(out var visualizer))
                    {
                        featheredPlaneMeshVisualizerCompanions.Add(visualizer);
                    }
                }
            }
        }
        
        public void ChangePlaneVisibility(bool setVisible)
        {
            var count = featheredPlaneMeshVisualizerCompanions.Count;
            for (int i = 0; i < count; ++i)
            {
                featheredPlaneMeshVisualizerCompanions[i].visualizeSurfaces = setVisible;
            }

            if (!setVisible)
            {
                arPlaneManager.planePrefab = null;
            }
            else
            {
                arPlaneManager.planePrefab = planePrefab;
            }
        }
    }
    
}
