using UnityEngine;

public class ClientFactory : MonoBehaviour
{
    [SerializeField]
    private GameObjectEnum[] _transform;
    [SerializeField]
    private Factory _factory;

    public void Spawn()
    {
        foreach (GameObjectEnum gameObjectEnum in _transform)
        {
            switch (gameObjectEnum.TypeGameObject())
            {
                case Enum.Player:
                    _factory.CreateGameObjects(Enum.Player, gameObjectEnum.transform.position);
                    break;
                case Enum.ClientInside:
                    _factory.CreateGameObjects(Enum.ClientInside, gameObjectEnum.transform.position);
                    break;
                case Enum.ClientOutSide:
                    _factory.CreateGameObjects(Enum.ClientOutSide, gameObjectEnum.transform.position);
                    break;
            }
        }
    }
}
