using System.Data;
using System.Diagnostics;

namespace WPSNET.Common
{

    public enum EventType
    {
        Created = 0,
        Changed = 1,
        Deleted = 2,
        Undo = 3,
    }

    public class BroadcastEventArgs : EventArgs
    {
        public string EventName { get; set; }

        public EventType Type { get; set; }

        public int ModelID { get; set; } = 0;

        public int WBMID { get; set; } = 0;

        public int ObjectID { get; set; } = 0;

        public int ObjectOID { get; set; } = 0;

        public string ObjectType { get; set; } = string.Empty;

        public BroadcastEventArgs(string name)
        {
            this.EventName = name;
            string[] parts = name.Split('.');
            if (parts.Length == 2)
            {
                this.ObjectType = parts[0];
                this.Type = Enum.Parse<EventType>(parts[1]);
            }
        }

#if WPS_Specific
        public bool IsForModel(WBMModel model)
        {
            return this.ModelID > 0 && this.ModelID == model.ID;
        }

        public bool NotForModel(WBMModel model)
        {
            return this.ModelID == 0 || this.ModelID != model.ID;
        }

        public bool IsForManual(WBM manual)
        {
            return this.WBMID > 0 && this.WBMID == manual.ID;
        }

        public bool NotForManual(WBM manual)
        {
            return this.WBMID == 0 || this.WBMID != manual.ID;
        }

#endif
        public bool IsForType<T>()
        {
            return this.ObjectType == typeof(T).Name;
        }

        public bool NotForType<T>()
        {
            return this.ObjectType != typeof(T).Name;
        }
    }

    public class Dispatcher
    {

        private static int _maxID = 0;
        private static string _host = Environment.MachineName.ToUpper();
        private static int _processID = System.Diagnostics.Process.GetCurrentProcess().Id;

#if SQL_specific
        private static SQLDB? _db;
        private static SQLListener? _DBListener = null;
#endif

        private static event EventHandler<BroadcastEventArgs>? _handler;

        public static string ObjectEventName(string objType, EventType eventType)
        {
            return $"{objType}.{eventType.ToString()}";
        }

#if WPS_Specific
        public static void Initialize(SQLDB db)
        {
            _db = db;
            _DBListener = db.CreateListener();
            _DBListener.Start();
            _startWatchingWPSEvents();
        }
#endif

        public static void RegisterListener(IListener listener)
        {
            _handler -= listener.EventRaising;
            _handler += listener.EventRaising;
        }

        public static void UnRegisterListener(IListener listener)
        {
            _handler -= listener.EventRaising;
        }

        public static void BroadcastEvent(object sender, string EventName)
        {
            BroadcastEventArgs e = new BroadcastEventArgs(EventName);
            postEvent(sender, e);
        }



#if WPS_specific

        public static string ObjectEventName(BaseObject obj, EventType eventType)
        {
            //return $"{obj.GetType().Name}.{eventType.ToString()}";
            return ObjectEventName(obj.GetType().Name, eventType);
        }


        public static void BroadcastEvent(object sender, WBM manual, BaseObject obj, EventType eventType)
        {
            string eventName = ObjectEventName(obj, eventType);
            BroadcastEventArgs e = new BroadcastEventArgs(eventName);
            e.WBMID = manual.ID;
            e.ModelID = manual.Model.ID;
            e.ObjectID = obj.ID;
            if (obj is ModelObject modelObj)
            {
                e.ObjectOID = modelObj.OID;
            }
            postEvent(sender, e);
        }

        public static void BroadcastEvent(object sender, WBMModel model, BaseObject obj, EventType eventType)
        {
            string eventName = ObjectEventName(obj, eventType);
            BroadcastEventArgs e = new BroadcastEventArgs(eventName);
            e.ModelID = model.ID;
            e.ObjectID = obj.ID;
            if (obj is ModelObject modelObj)
            {
                e.ObjectOID = modelObj.OID;
            }
            postEvent(sender, e);
        }


        public static void BroadcastEvent(object sender, WBM manual, Type objType, EventType eventType)
        {
            string eventName = ObjectEventName(objType.Name, eventType);
            BroadcastEventArgs e = new BroadcastEventArgs(eventName);
            e.WBMID = manual.ID;
            e.ModelID = manual.Model.ID;
            postEvent(sender, e);
        }

        public static void BroadcastEvent(object sender, WBM manual, string EventName)
        {
            BroadcastEventArgs e = new BroadcastEventArgs(EventName);
            e.ModelID = manual.Model.ID;
            e.WBMID = manual.ID;
            e.ObjectOID = manual.OID;
            postEvent(sender, e);
        }

        private static void DispatchCacheEvent<T>(WBMModel model, EventType type, int id)
    where T : ICacheable<WBMModel>
        {
            switch (type)
            {
                case EventType.Created: T.AddItem(model, id); break;
                case EventType.Changed: T.UpdateItem(model, id); break;
                case EventType.Deleted: T.DeleteItem(model, id); break;
            }
        }


        private static void updateCache(BroadcastEventArgs e)
        {
            if (e.WBMID > 0)
            {
                WBMModel model = WBMModel.Find(e.ModelID);
                switch (e.ObjectType)
                {
                    case nameof(WBM): DispatchCacheEvent<WBM>(model, e.Type, e.WBMID); break;
                }
            }
            else if (e.ModelID > 0)
            {
                WBMModel model = WBMModel.Find(e.ModelID);
                switch (e.ObjectType)
                {
                    case nameof(Configuration): DispatchCacheEvent<Configuration>(model, e.Type, e.ObjectID); break;
                    case nameof(Mnemonic): DispatchCacheEvent<Mnemonic>(model, e.Type, e.ObjectID); break;
                    case nameof(SMV): DispatchCacheEvent<SMV>(model, e.Type, e.ObjectID); break;
                    case nameof(WBM): DispatchCacheEvent<WBM>(model, e.Type, e.ObjectID); break;
                    case nameof(BlockQual): DispatchCacheEvent<BlockQual>(model, e.Type, e.ObjectID); break;
                }
            }

        }

#endif
        private static void propagateEvent(object sender, BroadcastEventArgs e)
        {
            //update cache 
#if WPS_Specific
            updateCache(e);
#endif
            _handler?.Invoke(sender, e);
        }

        private static void postEvent(object sender, BroadcastEventArgs e)
        {
#if SQL_specific
            if (_db != null)
            {
                string sql = $"INSERT INTO WPSEvents(Host,[Time],Instance,EName,ModelID,WBMID,ObjID,ObjOID,ObjType) Values('{_host}',GETDATE(),{_processID},'{e.EventName}',{e.ModelID},{e.WBMID},{e.ObjectID},{e.ObjectOID},'{e.ObjectType}');";
                _db.ExecuteCommand(sql);
            }
#endif
            propagateEvent(sender, e);
        }

#if SQL_Specific
        private static void _startWatchingWPSEvents()
        {
            try
            {
                //_maxID = (int)_db?.GetScalarValue("SELECT MAX(EID) as maxID FROM WPSEvents;");
                _maxID = Convert.ToInt32(_db?.GetScalarValue("SELECT MAX(EID) as maxID FROM WPSEvents;"));
            }
            catch { }
            string sql;

            sql = $"SELECT EID FROM [dbo].[WPSEvents] WHERE [dbo].[WPSEvents].[EID]>{_maxID} AND ([Host]<>'{_host}' OR Instance<>{_processID});";

            //less restriction for testing
            //sql = $"SELECT EID FROM [dbo].[WPSEvents] WHERE [dbo].[WPSEvents].[EID]>{_maxID};";

            _DBListener?.RegisterListener(OnTableChanges, sql);
        }

        public static void OnTableChanges(object sender, SqlNotificationEventArgs e)
        {
            //if (e.Info == SqlNotificationInfo.Insert || e.Info == SqlNotificationInfo.Update || e.Info == SqlNotificationInfo.Delete)
            if (e.Info == SqlNotificationInfo.Insert)
            {
                string sql = $"SELECT * FROM [WPSEvents] E0 INNER JOIN (SELECT MAX(EID) AS MaxID FROM WPSEvents WHERE EID>{_maxID} AND (Host<>'{_host}' OR Instance<>{_processID})) E1 ON E0.EID = E1.MaxID;";
                Debug.Assert(_db != null);
                DataRow? row = _db.GetDataRow(sql);
                if (row != null)
                {
                    BroadcastEventArgs arg = new BroadcastEventArgs(row.GetString("EName"));
                    //arg.ModelID = row.Value<int>("ModelID", 0);
                    //arg.WBMID = row.Value<int>("WBMID", 0);
                    //arg.ObjectID = row.Value<int>("ObjID", 0);
                    arg.ModelID = row.GetInt("ModelID");
                    arg.WBMID = row.GetInt("WBMID");
                    arg.ObjectID = row.GetInt("ObjID");
                    arg.ObjectOID = row.GetInt("ObjOID");
                    arg.ObjectType = row.GetString("ObjType");
                    propagateEvent(sender, arg);
                }

                SqlDependency dependency = (SqlDependency)sender;
                dependency.OnChange -= OnTableChanges;
                // Re-register the SqlDependency to continue receiving notifications. 
                _startWatchingWPSEvents();
            }
        }
#endif
    }
}