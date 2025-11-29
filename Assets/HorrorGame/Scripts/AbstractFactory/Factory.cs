using UnityEngine;

public class Factory : AbstractionFactory
{
    [SerializeField]
    private DataBaseGame _dataBaseGame;
    [SerializeField]
    private GameObject _playerClone;
    [SerializeField]
    private GameObject _clientCloneInside;
    [SerializeField]
    private GameObject _clientCloneOutside;

    public override GameObject CreateGameObjects(Enum enemyType, Vector3 position)
    {
        Quaternion rotation = Quaternion.Euler(0f, 90f, 0f);
        switch (enemyType)
        {
            case Enum.Player:
                var playerPrefab = Instantiate(_playerClone, position, Quaternion.identity);
                _dataBaseGame.AddObject(playerPrefab);
                break;
            case Enum.ClientInside:
                var clientInside = Instantiate(_clientCloneInside, position, rotation);
                _dataBaseGame.AddObject(clientInside);
                break;
            case Enum.ClientOutSide:
                var clientOutSide = Instantiate(_clientCloneOutside, position, rotation);
                _dataBaseGame.AddObject(clientOutSide);
                break;
        }
        return null;
    }
}
