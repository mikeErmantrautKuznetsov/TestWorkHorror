using UnityEngine;

public class PickUpCapController : MonoBehaviour, IPickUpCoffee
{
    [SerializeField]
    private float _pickUpDistance;
    [SerializeField]
    private LayerMask _pickUp;
    [SerializeField]
    private Camera _mainCamera;

    public void PickUpCoffee()
    {
        if(Physics.Raycast(_mainCamera.transform.position, _mainCamera.transform.forward, 
            out RaycastHit hit, _pickUpDistance, _pickUp))
        {
            hit.transform.position = _mainCamera.transform.position + _mainCamera.transform.forward * 0.5f;
        }
    }
}
