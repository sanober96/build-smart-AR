using System.Collections.Generic;
using RenderScripter.BuildSmart;
using RenderScripter.BuildSmart.Utils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ARBrickInteractor : Singleton<ARBrickInteractor>
{
    [SerializeField] private XRRayInteractor rayInteractor;
    
    public GameObject reticle;
    public GameObject brickPrefab; 
    public XRRayInteractor RayInteractor => rayInteractor;
    
    public UnityEvent<GameObject> OnSelectBrick;
    
    private GameObject _selectedBrick;
    private int _bricksCount = 0;
    private Vector3 currentNormal = Vector3.zero;
    private GameObject collider  = null;

    private bool _isActive;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _isActive = true;
        _bricksCount = 0;
    }
    
    void FixedUpdate()
    {   
        if (!_isActive) return;
        
        if (!SpawnManager.Instance.IsBaseSpawned()) return;
        
        // Fire a ray from Camera to hit the object
        if (rayInteractor.TryGetCurrent3DRaycastHit(out RaycastHit hit))
        {
            // get the collider with the tag
            if (hit.collider != null && hit.collider.CompareTag("Brick"))
            {
                //Swap to Default Material
                SwapToDefaultMaterialHelper();
                
                _selectedBrick = hit.collider.gameObject;
                
                collider = hit.collider.gameObject;

                SwapToSelectedMaterialHelper();
                
                reticle.transform.position = hit.point;
                
                currentNormal = hit.normal;
                
                reticle.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
                reticle.SetActive(true);
                OnSelectBrick.Invoke(_selectedBrick);
            }
            
            else
            {
                reticle.SetActive(false);
                SwapToDefaultMaterialHelper();
                _selectedBrick = null;
            }
        }
        
        else
        {
            reticle.SetActive(false);
            SwapToDefaultMaterialHelper();
            _selectedBrick = null;
        }
        
    }

    private void SwapToDefaultMaterialHelper()
    {
        if (_selectedBrick == null) return;
        if (_selectedBrick.TryGetComponent<SwapMaterial>(out SwapMaterial swapMaterial))
        {
            swapMaterial.SwapToDefaultMaterial();
        }

    }
    
    private void SwapToSelectedMaterialHelper()
    {
        if (_selectedBrick == null) return;
        if (_selectedBrick.TryGetComponent<SwapMaterial>(out SwapMaterial swapMaterial))
        {
            swapMaterial.SwapToSelectedMaterial();
        }

    }
    
    public void SpawnBrick()
    {
        var direction = currentNormal;
        var instantiatedBrick = Instantiate(brickPrefab, collider.gameObject.transform.position, collider.gameObject.transform.rotation);
        instantiatedBrick.transform.Translate(Vector3.Scale(brickPrefab.transform.localScale, direction), Space.Self);

        _bricksCount++;
    }


    public void DeleteBrick()
    {
        if (_selectedBrick == null) return;
        if (_bricksCount == 0) return;
        Destroy(_selectedBrick);
        _bricksCount--;
    }

    public void ToggleInteraction()
    {
        _isActive = !_isActive;
        reticle.SetActive(_isActive);
        SwapToDefaultMaterialHelper();
        _selectedBrick = null;
    }
}
