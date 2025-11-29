using UnityEngine;

public class PrepareCoffeeView : MonoBehaviour
{
    [SerializeField]
    private GameObject _textGiveCoffeeClient;
    [SerializeField]
    private ViewDoor _viewDoor;
    [SerializeField]
    private CoffeeMachineTrigger _coffeeMachineTrigger;
    [SerializeField]
    private ParticleSystem _steamActive;
    [SerializeField]
    private GameObject _capFull;
    [SerializeField]
    private GameObject _capVoid;
    [SerializeField]
    private GameObject _pointPrepareCoffee;
    [SerializeField]
    private GameObject _pointGiveCoffeeClient;
    [SerializeField]
    private GameObject _pointStartGame;

    private void Update()
    {
        _coffeeMachineTrigger.PlayerStartCoffeeMachine();
    }

    public void SetActivePrepareCoffee()
    {
        _steamActive.Play();
        _viewDoor.StartPrepareCoffee();
        _pointPrepareCoffee.SetActive(true);
        _pointGiveCoffeeClient.SetActive(false);
        _textGiveCoffeeClient.SetActive(false);
        _pointStartGame.SetActive(false);
    }

    public void SetActiveFinishPrepare()
    {
        _steamActive.Stop();
        _textGiveCoffeeClient.SetActive(true);
        _pointPrepareCoffee.SetActive(false);
        _pointGiveCoffeeClient.SetActive(true);
        _capFull.SetActive(true);
        _capVoid.SetActive(false);
        _pointStartGame.SetActive(true);
    }
}
