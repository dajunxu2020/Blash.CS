using System;
using System.Collections.Generic;
using WPSNET.Common;

namespace Blash
{
    public class Dispatcher
    {
        private readonly Dictionary<string, IListener> m_Listeners = new Dictionary<string, IListener>();

        public void RegisterListener(IListener listener, string objID)
        {
            if (listener is null) return;
            m_Listeners[objID] = listener;
        }

        public void UnRegisterListener(string objID) => m_Listeners.Remove(objID);

        public void BroadcastEvent(string eventName)
        {
            foreach (var l in m_Listeners.Values)
                l.EventPerformed(eventName);
        }

        public void Notify(object objType, string objID, string eventName, ref object eventData)
        {
            string objTypeName = objType switch
            {
                null          => string.Empty,
                string s      => s.ToUpper(),
                _             => objType.GetType().Name.ToUpper()
            };

            if (string.IsNullOrEmpty(objID))
            {
                foreach (var l in m_Listeners.Values)
                {
                    if (string.IsNullOrEmpty(objTypeName) || objTypeName == l.GetType().Name.ToUpper())
                        l.OnNotify(eventName, eventData);
                }
            }
            else if (m_Listeners.TryGetValue(objID, out var listener))
            {
                listener.OnNotify(eventName, eventData);
            }
        }
    }
}
