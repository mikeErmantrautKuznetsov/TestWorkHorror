using UnityEngine;

public class DoorCheckEnterTrigger : MonoBehaviour
{
    [SerializeField]
    private ViewDoor _viewDoor;
    [SerializeField]
    private DoorController _doorController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _viewDoor.TurnText();
            if (_viewDoor.CloseDoor == false)
            {
                EventBus.Instance.Value.OnCloseDoor?.Invoke();
                _viewDoor.CloseDoor = true;
                _doorController.ChangeModel();
                _viewDoor.OffText();
            }
        }
    }
}
