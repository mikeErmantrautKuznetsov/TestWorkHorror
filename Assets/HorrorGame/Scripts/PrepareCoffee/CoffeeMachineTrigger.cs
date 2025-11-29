using UnityEngine;

public class CoffeeMachineTrigger : MonoBehaviour
{
    public bool IsPlayerNearCoffeeMachine;

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "CapOfCoffee")
        {
            IsPlayerNearCoffeeMachine = true;
            PlayerStartCoffeeMachine();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IsPlayerNearCoffeeMachine = false;
    }

    private void Update()
    {
        PlayerStartCoffeeMachine();
    }

    public void PlayerStartCoffeeMachine()
    {
        if (Input.GetKeyDown(KeyCode.E) && IsPlayerNearCoffeeMachine == true)
        {
            EventBus.Instance.Value.OnPlaySoundPrepareCoffee?.Invoke();
        }
    }
}
