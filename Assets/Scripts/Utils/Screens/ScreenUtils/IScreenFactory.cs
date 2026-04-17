public interface IScreenFactory
{
    public T GetScreen<T>() where T : ScreenBase;
}