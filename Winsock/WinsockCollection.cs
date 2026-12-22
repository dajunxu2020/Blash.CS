//using Microsoft.VisualBasic.CompilerServices;
using System.Collections;
using System.ComponentModel;

namespace Winsock
{

    /// <History>
    /// 07.12.2007 - Added the "GetRemoteIPs" method to retrieve the remote
    ///               IPs of all the connections stored within the collection.
    /// 07.06.2007 - Added the "RaiseEventSafe" method to reuse the event
    ///               calling routine, and also made it so an event won't
    ///               be fired twice.
    /// 06.05.2007 - Added the "Connect" and "findKey" methods to make this
    ///               class more accessible when used on a client.
    /// </History>
    /// <summary>
    /// A collection of Winsock objects.
    /// </summary>
    public class WinsockCollection : CollectionBase
    {


        #region  Private Members 

        // These two hashtables store the key's and the values.
        // The base class's List store the GUID that ties the
        // keys to the values
        private Hashtable _keys;
        private Hashtable _values;

        // These are for auto removal of the Winsock object
        // when the Winsock's Disconnected event is raised.
        private Queue _autoRemoval;
        private bool _autoRemove = false;

        // These are for timing and removal of every Winsock
        // object in the collection - only used when the
        // Clear() method is run.
        private Queue _clearRemoval;
        private bool _clearRemove = false;
        private bool _clearOK = false;

        // Allows LegacySupport to work in a multi-client
        // environment
        private bool _legacySupport = false;

        #endregion

        #region  Constructor 

        /// <summary>
        /// Initializes a new instance of the WinsockCollection class.
        /// </summary>
        /// <param name="auto_remove">
        /// Determines if the collection should automatically remove the
        /// connection when the Disconnected event is fired.
        /// </param>
        /// <param name="legacy_support">
        /// Enables LegacySupport for connections accepted using the
        /// collections Accept method.
        /// </param>
        public WinsockCollection(bool auto_remove = false, bool legacy_support = false)
        {
            _keys = new Hashtable();
            _values = new Hashtable();
            _autoRemoval = new Queue();
            _autoRemove = auto_remove;
            _clearRemoval = new Queue();
            _legacySupport = legacy_support;
        }

        #endregion

        #region  Overriden Methods 

        /// <summary>
        /// Run when the base class's list is finished clearing.
        /// Triggers clearing of the keys and values - closing
        /// all connections.
        /// </summary>
        protected override void OnClearComplete()
        {
            base.OnClearComplete();
            _keys.Clear();
            bool b = _autoRemove;
            _autoRemove = false;
            _clearOK = false;
            _clearRemove = true;
            foreach (Winsock wsk in _values.Values)
                wsk.Close();
            _clearOK = true;
            _autoRemove = b;
        }

        /// <summary>
        /// Causes the CountChanged event to be triggered when an item is added to the collection.
        /// </summary>
        protected override void OnInsertComplete(int index, object value)
        {
            base.OnInsertComplete(index, value);
            OnCountChanged(List.Count - 1, List.Count);
        }

        /// <summary>
        /// Causes the CountChanged event to be triggered when an item is removed from the collection.
        /// </summary>
        protected override void OnRemoveComplete(int index, object value)
        {
            base.OnRemoveComplete(index, value);
            OnCountChanged(List.Count + 1, List.Count);
        }

        #endregion

        #region  Private Methods 

        /// <summary>
        /// Run during the Clearing of the collection.
        /// The method actually clears the values safely
        /// so as not to cause exceptions.  Triggered via
        /// the last Disconnected event.
        /// </summary>
        private void ClearAllValues()
        {
            while (_values.Count > 0)
            {
                if (_clearOK && _clearRemoval.Count > 0)
                {
                    int i = _values.Count;
                    Guid gid2Rem = (Guid)_clearRemoval.Dequeue();
                    _values.Remove(gid2Rem);
                    OnCountChanged(i, _values.Count);
                }
            }
        }

        /// <summary>
        /// Attemps to retrieve the GUID of the item at the index specified.
        /// </summary>
        /// <param name="index">The zero-based index of the GUID you are attempting to find.</param>
        private Guid getGID(int index)
        {
            return (Guid)List[index];
        }

        /// <summary>
        /// Attempts to retrieve the GUID of the item using the Key given to the item.
        /// </summary>
        /// <param name="key">The key whose GUID you are looking for.</param>
        private Guid getGID(object key)
        {
            foreach (Guid gid in _keys.Keys)
            {
                if (ReferenceEquals(_keys[gid], key))
                    return gid;
            }
            return Guid.Empty;
        }

        /// <summary>
        /// Removes the given GUID and it's ties from the collections.
        /// </summary>
        /// <param name="gid">The GUID to remove.</param>
        private void RemoveGID(Guid gid)
        {
            if (gid != Guid.Empty)
            {
                ((Winsock)_values[gid]).Dispose();
                _values.Remove(gid);
                _keys.Remove(gid);
                List.Remove(gid);
            }
        }

        /// <summary>
        /// Adds a winsock value to the collection.
        /// </summary>
        /// <param name="gid">The GUID of the object.</param>
        /// <param name="key">The Key of the object (may be nothing).</param>
        /// <param name="value">The Winsock that is to be added to the collection.</param>
        /// <remarks>Attaches handlers to each Winsock event so the collection can act as a proxy.</remarks>
        private void Add(Guid gid, object key, Winsock value)
        {
            value.Connected += OnConnected;
            value.ConnectionRequest += OnConnectionRequest;
            value.DataArrival += OnDataArrival;
            value.Disconnected += OnDisconnected;
            value.ErrorReceived += OnErrorReceived;
            value.SendComplete += OnSendComplete;
            value.SendProgress += OnSendProgress;
            value.ReceiveComplete += OnReceiveComplete;
            value.ReceiveProgress += OnReceiveProgress;
            value.StateChanged += OnStateChanged;
            _keys.Add(gid, key);
            _values.Add(gid, value);
            List.Add(gid);
        }

        /// <summary>
        /// Method to remove an object automatically - threaded to avoid problems.
        /// </summary>
        private void RemovalThread()
        {
            System.Threading.Thread.Sleep(50);
            Guid gid = (Guid)_autoRemoval.Dequeue();
            RemoveGID(gid);
        }

        #endregion

        #region  Public Methods 

        /// <summary>
        /// Retrieves the GUID assigned to the specified Winsock object in the collection.
        /// </summary>
        /// <param name="value">The Winsock object to find the GUID of.</param>
        public Guid findGID(Winsock value)
        {
            if (!ContainsValue(value))
                return Guid.Empty;
            foreach (Guid gid in _values.Keys)
            {
                if (ReferenceEquals(_values[gid], value))
                    return gid;
            }
            return Guid.Empty;
        }

        /// <summary>
        /// Retrieves the Key assigned to the specified Winsock object in the collection.
        /// </summary>
        /// <param name="value">The Winsock object to find the Key of.</param>
        /// <returns>The key object that was assigned to the Winsock - may be Nothing.</returns>
        public object findKey(Winsock value)
        {
            var gid = findGID(value);
            if (gid == Guid.Empty)
                return null;
            return _keys[gid];
        }

        /// <summary>
        /// Determines if the collection contains the key specified.
        /// </summary>
        /// <param name="key">The key to search the collection for.</param>
        public bool ContainsKey(object key)
        {
            if (key is null)
            {
                throw new ArgumentNullException("key");
            }
            return _keys.ContainsValue(key);
        }

        /// <summary>
        /// Determines if the collection contains the specified value.
        /// </summary>
        /// <param name="value">The value to search the collection for.</param>
        public bool ContainsValue(Winsock value)
        {
            return _values.ContainsValue(value);
        }

        /// <summary>
        /// Removes the value at the specified index.  Use this instead of RemoveAt.
        /// </summary>
        /// <param name="index">The zero-based index of the item you wish to remove.</param>
        public void Remove(int index)
        {
            var gid = getGID(index);
            RemoveGID(gid);
        }

        /// <summary>
        /// Removes the value with the specified key.
        /// </summary>
        /// <param name="key">The key of the value you wish to remove.</param>
        public void Remove(object key)
        {
            if (key is int)
            {
                var gidIndex = getGID((int) key);
                RemoveGID(gidIndex);
                return;
            }
            if (!ContainsKey(key))
                return;
            var gid = getGID(key);
            RemoveGID(gid);
        }

        /// <summary>
        /// Removes the value with the specified Guid.
        /// </summary>
        /// <param name="gid">The Guid of the value you wish to remove.</param>
        public void Remove(Guid gid)
        {
            RemoveGID(gid);
        }

        /// <summary>
        /// Adds a value to the collection.
        /// </summary>
        /// <param name="value">The Winsock object to add to the collection.</param>
        /// <returns>Returns the GUID assigned to the element.</returns>
        public Guid Add(Winsock value)
        {
            var gid = Guid.NewGuid();
            Add(gid, null, value);
            return gid;
        }

        /// <summary>
        /// Adds a value to the collection.
        /// </summary>
        /// <param name="value">The Winsock object to add to the collection.</param>
        /// <param name="key">The Key of the element to add.</param>
        /// <returns>Returns the GUID assigned to the element.</returns>
        public Guid Add(Winsock value, object key)
        {
            var gid = Guid.NewGuid();
            Add(gid, key, value);
            return gid;
        }

        /// <summary>
        /// Accepts an incoming connection and adds it to the collection.
        /// </summary>
        /// <param name="client">The client to accept.</param>
        /// <returns>Returns the GUID assigned to the element.</returns>
        public Guid Accept(System.Net.Sockets.Socket client)
        {
            var wsk = new Winsock();
            wsk.LegacySupport = _legacySupport;
            var gid = Add(wsk, null);
            wsk.Accept(client);
            return gid;
        }

        /// <summary>
        /// Accepts an incoming connection and adds it to the collection.
        /// </summary>
        /// <param name="client">The client to accept.</param>
        /// <param name="key">The Key of the element to add.</param>
        /// <returns>Returns the GUID assigned to the element.</returns>
        public Guid Accept(System.Net.Sockets.Socket client, object key)
        {
            var wsk = new Winsock();
            wsk.LegacySupport = _legacySupport;
            var gid = Add(wsk, key);
            wsk.Accept(client);
            return gid;
        }

        /// <summary>
        /// Connects to a remote host and adds it to the collection.
        /// </summary>
        /// <param name="remoteHostOrIP">A <see cref="System.String" /> containing the Hostname or IP address of the remote host.</param>
        /// <param name="remotePort">A value indicating the port on the remote host to connect to.</param>
        /// <returns>Return the GUID assigned to the element.</returns>
        public Guid Connect(string remoteHostOrIP, int remotePort)
        {
            var wsk = new Winsock();
            wsk.Protocol = WinsockProtocols.Tcp;
            wsk.LegacySupport = _legacySupport;
            var gid = Add(wsk, null);
            ((Winsock)_values[gid]).Connect(remoteHostOrIP, remotePort);
            return default;
        }
        /// <summary>
        /// Connects to a remote host and adds it to the collection.
        /// </summary>
        /// <param name="remoteHostOrIP">A <see cref="System.String" /> containing the Hostname or IP address of the remote host.</param>
        /// <param name="remotePort">A value indicating the port on the remote host to connect to.</param>
        /// <param name="key">The Key of the element to add.</param>
        /// <returns>Return the GUID assigned to the element.</returns>
        public Guid Connect(string remoteHostOrIP, int remotePort, object key)
        {
            var wsk = new Winsock();
            wsk.Protocol = WinsockProtocols.Tcp;
            wsk.LegacySupport = _legacySupport;
            var gid = Add(wsk, key);
            ((Winsock)_values[gid]).Connect(remoteHostOrIP, remotePort);
            return default;
        }

        /// <summary>
        /// Gets an Array of all the remote IP addresses of each connection in this collection.
        /// </summary>
        public ArrayList GetRemoteIPs()
        {
            var ar = new ArrayList();
            foreach (object key in _values.Keys)
                ar.Add(((Winsock)_values[key]).RemoteHost);
            return ar;
        }

        #endregion

        #region  Public Properties 

        /// <summary>
        /// Gets a Collection containing all the keys in this collection.
        /// </summary>
        public ICollection Keys
        {
            get
            {
                return _keys.Values;
            }
        }

        /// <summary>
        /// Gets a Collection containing all the values in this collection.
        /// </summary>
        public ICollection Values
        {
            get
            {
                return _values.Values;
            }
        }

        /// <summary>
        /// Gets or sets the Winsock at the specified index.
        /// </summary>
        /// <param name="index">A zero-based index of the Winsock to get or set.</param>
        public Winsock this[int index]
        {
            get
            {
                var gid = getGID(index);
                return (Winsock)_values[gid];
            }
            set
            {
                var gid = getGID(index);
                if (!_values.ContainsKey(gid))
                {
                    Add(gid, null, value);
                }
                else
                {
                    _values[gid] = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the Winsock associated with the specified key.
        /// </summary>
        /// <param name="key">The key whose value to get or set.</param>
        public Winsock this[object key]
        {
            get
            {
                var gid = getGID(key);
                return (Winsock)_values[gid];
            }
            set
            {
                var gid = getGID(key);
                if (!_values.ContainsKey(gid))
                {
                    Add(gid, null, value);
                }
                else
                {
                    _values[gid] = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the Winsock associated with the specified GUID.
        /// </summary>
        /// <param name="gid">The GUID whose value to get or set.</param>
        public Winsock this[Guid gid]
        {
            get
            {
                return (Winsock)_values[gid];
            }
            set
            {
                if (!_values.ContainsKey(gid))
                {
                    Add(gid, null, value);
                }
                else
                {
                    _values[gid] = value;
                }
            }
        }

        #endregion

        #region  Events 

        /// <summary>
        /// Occurs when data arrives on the socket.
        /// </summary>
        /// <remarks>Raised only after all parts of the data have been collected.</remarks>
        public event DataArrivalEventHandler DataArrival;

        public delegate void DataArrivalEventHandler(object sender, WinsockDataArrivalEventArgs e);
        /// <summary>
        /// Occurs when sending of data is completed.
        /// </summary>
        public event SendCompleteEventHandler SendComplete;

        public delegate void SendCompleteEventHandler(object sender, WinsockSendEventArgs e);
        /// <summary>
        /// Occurs when disconnected from the remote computer (client and server).
        /// </summary>
        public event DisconnectedEventHandler Disconnected;

        public delegate void DisconnectedEventHandler(object sender, EventArgs e);
        /// <summary>
        /// Occurs when connection is achieved (client and server).
        /// </summary>
        public event ConnectedEventHandler Connected;

        public delegate void ConnectedEventHandler(object sender, WinsockConnectedEventArgs e);
        /// <summary>
        /// Occurs on the server when a client is attempting to connect.
        /// </summary>
        /// <remarks>Client registers connected at this point. Server must Accept in order for it to be connected.</remarks>
        public event ConnectionRequestEventHandler ConnectionRequest;

        public delegate void ConnectionRequestEventHandler(object sender, WinsockConnectionRequestEventArgs e);
        /// <summary>
        /// Occurs when an error is detected in the socket.
        /// </summary>
        /// <remarks>May also be raised on disconnected (depending on disconnect circumstance).</remarks>
        public event ErrorReceivedEventHandler ErrorReceived;

        public delegate void ErrorReceivedEventHandler(object sender, WinsockErrorReceivedEventArgs e);
        /// <summary>
        /// Occurs when the state of the socket changes.
        /// </summary>
        public event StateChangedEventHandler StateChanged;

        public delegate void StateChangedEventHandler(object sender, WinsockStateChangedEventArgs e);
        /// <summary>
        /// Occurs when the send buffer has been sent but not all the data has been sent yet.
        /// </summary>
        public event SendProgressEventHandler SendProgress;

        public delegate void SendProgressEventHandler(object sender, WinsockSendEventArgs e);
        /// <summary>
        /// Occurs when the number of items in the collection has changed.
        /// </summary>
        public event CountChangedEventHandler CountChanged;

        public delegate void CountChangedEventHandler(object sender, WinsockCollectionCountChangedEventArgs e);

        /// <summary>
        /// Triggers an event declared at module level within a class, form, or document in a thread-safe manner.
        /// </summary>
        /// <param name="ev">The event to be raised.</param>
        /// <param name="args">The arguements for the event.</param>
        private void RaiseEventSafe(Delegate ev, ref object[] args)
        {
            bool bFired;
            if (ev is not null)
            {
                foreach (Delegate singleCast in ev.GetInvocationList())
                {
                    bFired = false;
                    try
                    {
                        ISynchronizeInvoke syncInvoke = null;
                        if (singleCast.Target is ISynchronizeInvoke)
                        {
                            syncInvoke = (ISynchronizeInvoke)singleCast.Target;
                        }
                        if (syncInvoke is not null && syncInvoke.InvokeRequired)
                        {
                            bFired = true;
                            syncInvoke.BeginInvoke(singleCast, args);
                        }
                        else
                        {
                            bFired = true;
                            singleCast.DynamicInvoke(args);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!bFired)
                            singleCast.DynamicInvoke(args);
                    }
                }
            }
        }

        /// <summary>
        /// Raises the Connected event.
        /// </summary>
        protected internal void OnConnected(object sender, WinsockConnectedEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(Connected, ref argargs);
        }

        /// <summary>
        /// Raises the ConnectionRequest event, and closes the socket if the ConnectionRequest was rejected.
        /// </summary>
        protected internal void OnConnectionRequest(object sender, WinsockConnectionRequestEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(ConnectionRequest, ref argargs);
        }

        /// <summary>
        /// Raises the DataArrival event.
        /// </summary>
        protected internal void OnDataArrival(object sender, WinsockDataArrivalEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(DataArrival, ref argargs);
        }

        /// <summary>
        /// Raises the Disconnected Event.
        /// </summary>
        protected internal void OnDisconnected(object sender, EventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(Disconnected, ref argargs);
            if (_clearRemove)
            {
                var gid = findGID((Winsock)sender);
                _clearRemoval.Enqueue(gid);
                if (_clearRemoval.Count == _values.Count)
                {
                    var thd = new System.Threading.Thread(ClearAllValues);
                    thd.Start();
                    _clearRemove = false;
                }
            }
            else if (_autoRemove)
            {
                var gid = findGID((Winsock)sender);
                _autoRemoval.Enqueue(gid);
                var thd = new System.Threading.Thread(RemovalThread);
                thd.Start();
            }
        }

        /// <summary>
        /// Raises the ErrorReceived event.
        /// </summary>
        protected internal void OnErrorReceived(object sender, WinsockErrorReceivedEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(ErrorReceived, ref argargs);
        }

        /// <summary>
        /// Occurs when the receive buffer has been filled but not all the data has been received yet.
        /// </summary>
        public event ReceiveProgressEventHandler ReceiveProgress;

        public delegate void ReceiveProgressEventHandler(object sender, WinsockReceiveEventArgs e);
        /// <summary>
        /// Occurs when receiving of data is completed.
        /// </summary>
        public event ReceiveCompleteEventHandler ReceiveComplete;

        public delegate void ReceiveCompleteEventHandler(object sender, WinsockReceiveEventArgs e);

        /// <summary>
        /// Raises the SendComplete event.
        /// </summary>
        protected internal void OnSendComplete(object sender, WinsockSendEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(SendComplete, ref argargs);
        }

        /// <summary>
        /// Raises the SendProgress event.
        /// </summary>
        protected internal void OnSendProgress(object sender, WinsockSendEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(SendProgress, ref argargs);
        }

        /// <summary>
        /// Raises the ReceiveComplete event.
        /// </summary>
        protected internal void OnReceiveComplete(object sender, WinsockReceiveEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ReceiveComplete, ref argargs);
        }

        /// <summary>
        /// Raises the ReceiveProgress event.
        /// </summary>
        protected internal void OnReceiveProgress(object sender, WinsockReceiveEventArgs e)
        {
            var argargs = new object[] { this, e };
            RaiseEventSafe(ReceiveProgress, ref argargs);
        }

        /// <summary>
        /// Raises the StateChanged event.
        /// </summary>
        protected internal void OnStateChanged(object sender, WinsockStateChangedEventArgs e)
        {
            var argargs = new object[] { sender, e };
            RaiseEventSafe(StateChanged, ref argargs);
        }

        /// <summary>
        /// Raises the count changed event.
        /// </summary>
        private void OnCountChanged(int old_count, int new_count)
        {
            var e = new WinsockCollectionCountChangedEventArgs(old_count, new_count);
            var argargs = new object[] { this, e };
            RaiseEventSafe(CountChanged, ref argargs);
        }

        #endregion

    }
}