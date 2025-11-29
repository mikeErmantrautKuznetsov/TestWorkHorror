using System;

public class EventBus
{
    private static Lazy<EventBus> _instance;

    public static Lazy<EventBus> Instance
    {
        get
        {
            if (_instance == null)
                _instance = new Lazy<EventBus>();

            return _instance;
        }
    }

    public Action OnDeadPlayer;
    public Action OnStartFollow;
    public Action OnCloseDoor;
    public Action OnPlaySoundPrepareCoffee;
}

