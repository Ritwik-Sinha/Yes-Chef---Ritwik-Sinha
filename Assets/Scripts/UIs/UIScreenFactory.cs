public class UIScreenFactory : ScreenFactory
{
    void Start()
    {
        GetScreen<PlayerHudUI>().HideScreen();
        GetScreen<StartScreenUI>().ShowScreen();
    }
}