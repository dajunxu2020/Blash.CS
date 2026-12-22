namespace WPSNET.Common
{
    public interface IListener
    {
        void EventRaising(object? sender, BroadcastEventArgs e);
    }
}
