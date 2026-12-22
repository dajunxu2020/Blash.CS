namespace Stock
{

    [Serializable()]
    public class SingleQuote : IComparable, ICloneable
    {

        protected DateTime _T; // date/time
        protected float _O; // open
        protected float _H; // high/ask
        protected float _L; // low/bid
        protected float _C; // close
        protected float _W; // wap
        protected long _V; // volume
        protected int _I; // index
        protected TAData _A;
        protected object _X;  // extra data

        public DateTime T
        {
            get
            {
                return _T;
            }
        }

        public void SetT(DateTime t)
        {
            _T = t;
        }

        public float O
        {
            get
            {
                return _O;
            }
            // Set(value As Single)

            // End Set
        }

        public void SetO(float value)
        {
            _O = value;
        }

        public float H
        {
            get
            {
                return _H;
            }
        }

        public void SetH(float value)
        {
            _H = value;
        }

        public float L
        {
            get
            {
                return _L;
            }
        }

        public void SetL(float value)
        {
            _L = value;
        }

        public float C
        {
            get
            {
                return _C;
            }
        }

        public void SetC(float value)
        {
            _C = value;
        }

        public float W
        {
            get
            {
                return _W;
            }
        }

        public long V
        {
            get
            {
                return _V;
            }
        }

        public void SetV(long value)
        {
            _V = value;
        }

        public int I
        {
            get
            {
                return _I;
            }
        }

        internal void SetIndex(int value)
        {
            _I = value;
        }

        public TAData A
        {
            get
            {
                return _A;
            }
        }

        public void UpdateTAData(TAData data)
        {
            _A = data;
        }

        public object X
        {
            get
            {
                return _X;
            }
        }

        public void UpdateX(object obj)
        {
            _X = obj;
        }

        public SingleQuote()
        {

        }

        public SingleQuote(decimal Open, decimal Low, decimal High, decimal Close, long Volume, DateTime Time)
        {
            _O = (float)Open;
            _L = (float)Low;
            _H = (float)High;
            _C = (float)Close;
            _V = Volume;
            _T = Time;
        }

        public SingleQuote(float Open, float Low, float High, float Close, long Volume, DateTime Time)
        {
            _O = Open;
            _L = Low;
            _H = High;
            _C = Close;
            _V = Volume;
            _T = Time;
        }

        public SingleQuote(float Open, float Low, float High, float Close, float Wap, long Volume, DateTime Time, int I, TAData A, object X)
        {
            _O = Open;
            _L = Low;
            _H = High;
            _C = Close;
            _W = Wap;
            _V = Volume;
            _T = Time;
            _I = I;
            _A = A;
            _X = X;
        }

        public object Clone()
        {
            SingleQuote newObj = (SingleQuote)MemberwiseClone();
            ICloneable exData = (ICloneable)_X;
            if (exData is not null)
            {
                newObj._X = exData.Clone();
            }
            return newObj;
        }

        public void Merge(SingleQuote Quote, bool UseEndTime)
        {
            float Vw = _V * GetW() + Quote.V * Quote.GetW();
            _C = Quote.C;
            _V = _V + Quote.V;
            if (_H < Quote.H)
            {
                _H = Quote._H;
            }
            if (_L > Quote.L)
            {
                _L = Quote._L;
            }
            if (Vw == 0f)
            {
                _W = GetW();
            }
            else
            {
                _W = Vw / _V;
            }
            if (UseEndTime & _T < Quote.T)
            {
                _T = Quote.T;
            }
        }

        public void Merge(DateTime Time, float Price, long Volume)
        {
            if (_T < Time)
            {
                _T = Time;
            }
            _W = (GetW() * _V + Price * Volume) / (_V + Volume);
            _V += Volume;
            if (Price < _L)
            {
                _L = Price;
            }
            if (Price > _H)
            {
                _H = Price;
            }
            _C = Price;
        }

        public float GetW()
        {
            if (_W == 0f | _W == _C)
            {
                return (_O + _H + _L + _C * 2f) / 5f;
            }
            else
            {
                return _W;
            }
        }

        public void SetW(float WVal)
        {
            _W = WVal;
            if (_W > _H | _W < _L)
            {
                _W = GetW();
            }
        }

        public float Range
        {
            get
            {
                return _H - _L;
            }
        }

        public float Stoc(float P)
        {
            try
            {
                return (P - _L) / (_H - _L);
            }
            catch
            {
                return 0f;
            }
        }

        public bool IsValid()
        {
            if (_V <= 0L || _O <= 0f || _L <= 0f || _H <= 0f)
            {
                return false;
            }
            if (_H < _O || _H < _L || _H < _C)
            {
                return false;
            }
            if (_L > _O || _L > _H || _L > _C)
            {
                return false;
            }
            return T > DateTime.MinValue;
        }

        public void DebugDump()
        {
            Console.WriteLine("{6:MM/dd/yy hh:mm} O: {0:0.00} L: {1:0.00} H: {2:0.00} C: {3:0.00} W:{4:0.00} V: {5:0}", _O, _L, _H, _C, _W, _V, T);
        }

        public void ApplyRatio(float R)
        {
            _O = _O * R;
            _L = _L * R;
            _H = _H * R;
            _C = _C * R;
            _W = _W * R;
            _V = (long)Math.Round(_V / R);
        }

        public int CompareTo(object obj)
        {
            // Throw New NotImplementedException()
            return DateTime.Compare(_T, ((SingleQuote)obj).T);
        }

    }


    [Serializable()]
    public class MutableSingleQuote : SingleQuote, ICloneable
    {

        public MutableSingleQuote(SingleQuote quote)
        {
            _T = quote.T;
            _O = quote.O;
            _H = quote.H;
            _L = quote.L;
            _C = quote.C;
            _W = quote.W;
            _V = quote.V;
            _I = quote.I;
            _A = quote.A;
            _X = quote.X;
        }

        public new object Clone()
        {
            return MemberwiseClone();
        }

        public float O1
        {
            get
            {
                return _O;
            }
            set
            {
                _O = value;
            }
        }

    }
}