using UnityEngine;

public class ClientBehaviorView : MonoBehaviour
{
    [SerializeField]
    private ClientBehaviorController _clientBehaviorController;

    private void Update()
    {
        _clientBehaviorController.LookAtTarget();
        _clientBehaviorController.MoveToTarget();
    }
}
