namespace Blash
{
    public interface IListener
    {
        void EventPerformed(string eventName);
        void OnNotify(string eventName, object eventData);
    }
}
