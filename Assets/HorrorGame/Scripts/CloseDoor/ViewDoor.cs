using UnityEngine;

public class ViewDoor : MonoBehaviour
{
    public bool CloseDoor;
    [SerializeField]
    private GameObject _textCloseDoor;
    [SerializeField]
    private GameObject _textTask;

    public void TurnText()
    {
        _textTask.SetActive(false);
        _textCloseDoor.SetActive(true);
    }

    public void OffText()
    {
        _textTask.SetActive(true);
        _textCloseDoor.SetActive(false);
    }

    public void StartPrepareCoffee()
    {
        _textTask.SetActive(false);
        _textCloseDoor.SetActive(false);
    }
}
