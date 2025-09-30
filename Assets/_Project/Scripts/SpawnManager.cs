using System;
using RenderScripter.BuildSmart.Utils;
using UnityEngine;
using UnityEngine.Events;

namespace RenderScripter.BuildSmart
{
    public class SpawnManager : Singleton<SpawnManager>
    {
        public UnityEvent OnSpawn = new UnityEvent();
        
        private bool _isBaseSpawned = false;
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public bool IsBaseSpawned()
        {
            return _isBaseSpawned;
        }
        
        public void OnObjectSpawned()
        {
            _isBaseSpawned = true;
        }
    }
    
}
