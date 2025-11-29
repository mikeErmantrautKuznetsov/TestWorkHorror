using UnityEngine;

public class PickUpCoffeeView : MonoBehaviour
{
    [SerializeField]
    private PickUpCapController _pickUpCoffee;

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            _pickUpCoffee.PickUpCoffee();
        }
    }
}
