namespace Stock
{
    [Serializable()]
    public class TAData : ICloneable
    {

        private float m_RSI;
        private float m_MACD;
        private float m_EMALarge;    // long	ema	for MACD
        private float m_EMASmall;    // short	ema	for MACD
        private float m_MACDSignal;      // signal for MACD
        private float m_BbUb;
        private float m_BbLb;

        public float RSI
        {
            get
            {
                return m_RSI;
            }
            set
            {
                m_RSI = value;
            }
        }

        public float EMALarge
        {
            get
            {
                return m_EMALarge;
            }
            set
            {
                m_EMALarge = value;
            }
        }

        public float EMASmall
        {
            get
            {
                return m_EMASmall;
            }
            set
            {
                m_EMASmall = value;
            }
        }

        public float MACD
        {
            get
            {
                return m_MACD;
            }
            set
            {
                m_MACD = value;
            }
        }

        public float MACDSignal
        {
            get
            {
                return m_MACDSignal;
            }
            set
            {
                m_MACDSignal = value;
            }
        }

        public float MACDHistogram
        {
            get
            {
                return m_MACD - m_MACDSignal;
            }
        }

        public float BbUB
        {
            get
            {
                return m_BbUb;
            }
            set
            {
                m_BbUb = value;
            }
        }

        public float BbLB
        {
            get
            {
                return m_BbLb;
            }
            set
            {
                m_BbLb = value;
            }
        }

        public float BBRange
        {
            get
            {
                return m_BbUb - m_BbLb;
            }
        }

        public float BBMean
        {
            get
            {
                return (m_BbUb + m_BbLb) / 2f;
            }
        }

        public float get_BBLevel(float percent)
        {
            return (m_BbUb - m_BbLb) * percent + m_BbLb;
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

    }
}