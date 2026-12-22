namespace Blash
{
    public enum OrderTypes
    {
        LIMIT = 1,
        MARKET = 2,
        STOPMARKET = 3,
        STOPLIMIT = 4,
        TSTOP = 5
    }

    public enum ActionTypes
    {
        Buy = 1,
        Sell = 2,
        Short = 3,
        Cover = 4
    }

    public enum AccountInfoTypes
    {
        Balances = 1,
        Positions = 2,
        Transactions = 3
    }

    public enum TIFTypes
    {
        DAY = 1,
        GTC = 2,
        GTD = 3
    }

    public enum TradeBrokers
    {
        AMTRADE = 1,
        IBTRADE = 2
    }

    public interface IBroker
    {
        bool Login(string AccountName, string UserName, string Password, object LoginInfo = null);
        void Logout();
        string PlaceOrder(TradeOrder Order);
        string ModifyOrder(string orderID, TradeOrder Order);
        string CancelOrder(string[] orderIDs);
        string GetAccountInfo(AccountInfoTypes InfoType, object Args);
    }

    public class TradeOrder
    {
        public string Symbol;
        public ActionTypes Action;
        public OrderTypes OrderType;
        public float LimitPrice;
        public int Quantity;
        public TIFTypes Tif;
        public DateTime TifDate;
        public string Route;
        public string Options;

        public string ActionName
        {
            get
            {
                switch (Action)
                {
                    case ActionTypes.Buy:
                        {
                            return "BUY";
                        }
                    case ActionTypes.Cover:
                        {
                            return "COVER";
                        }
                    case ActionTypes.Sell:
                        {
                            return "SELL";
                        }
                    case ActionTypes.Short:
                        {
                            return "SHORT";
                        }

                    default:
                        {
                            throw new Exception("Invalid action definition");
                        }
                }
            }
        }

        public string TIFName
        {
            get
            {
                switch (Tif)
                {
                    case TIFTypes.DAY:
                        {
                            return "DAY";
                        }
                    case TIFTypes.GTC:
                        {
                            return "GTC";
                        }
                    case TIFTypes.GTD:
                        {
                            return "GTD";
                        }

                    default:
                        {
                            throw new Exception("Invalid TIF definition");
                        }
                }
            }
        }

        public string OrderTypeName
        {
            get
            {
                switch (OrderType)
                {
                    case OrderTypes.LIMIT:
                        {
                            return "LIMIT";
                        }
                    case OrderTypes.MARKET:
                        {
                            return "MARKET";
                        }
                    case OrderTypes.STOPLIMIT:
                        {
                            return "STOPLIMIT";
                        }
                    case OrderTypes.STOPMARKET:
                        {
                            return "STOPMARKET";
                        }
                    case OrderTypes.TSTOP:
                        {
                            return "TSTOP";
                        }

                    default:
                        {
                            throw new Exception("Invalid trade type definition");
                        }
                }
            }
        }

    }
}