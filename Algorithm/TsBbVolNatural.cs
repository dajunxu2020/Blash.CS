using Stock;

namespace Blash
{
    internal class TsBbVolNatural
    {
        private QuoteSeries m_Quotes;
        private TechAnalyzer m_TA;

        private short m_BarsBB;
        private short m_BarsWatch;

        private short m_Count;
        private bool m_NarrowBand;
        private bool m_WideBand;

        public enum BAR_POSITION
        {
            _psNoBar    = -2,
            psMiddleBar =  0,
            psHighBar   =  1,
            psLowBar    = -1
        }

        public enum HIT_LEVEL
        {
            hlTop = 3,
            hlAvg = 2,
            hlBot = 1,
            hlNil = 0
        }

        // cached Fibonacci levels used throughout
        private static readonly float Fib236 = Fibonacci.Level(FibLevel.F02);
        private static readonly float Fib382 = Fibonacci.Level(FibLevel.F03);
        private static readonly float Fib618 = Fibonacci.Level(FibLevel.F06);
        private static readonly float Fib764 = Fibonacci.Level(FibLevel.F07);

        public TsBbVolNatural()
        {
            m_TA = new TechAnalyzer();
            m_TA.MAMethod = MovingAverage.NaturalVolume;
            m_BarsWatch = 5;
            m_BarsBB    = 20;
        }

        private BAR_POSITION _getBarPos(int i, float lb, float ub)
        {
            float bandMid  = (lb + ub) / 2f;
            float bandRange = ub - lb;
            float longBar  = bandRange * Fib764;
            float shortBar = bandRange * Fib236;
            float hiLevel  = m_Quotes[i].L + m_Quotes[i].Range * Fib764;
            float loLevel  = m_Quotes[i].L + m_Quotes[i].Range * Fib236;

            if (m_Quotes[i].Range >= longBar)
            {
                if      (m_Quotes[i].C > bandMid) return BAR_POSITION.psHighBar;
                else if (m_Quotes[i].C < bandMid) return BAR_POSITION.psLowBar;
                else                              return BAR_POSITION.psMiddleBar;
            }
            else if (m_Quotes[i].Range <= shortBar)
            {
                if      (m_Quotes[i].L > bandMid) return BAR_POSITION.psHighBar;
                else if (m_Quotes[i].H < bandMid) return BAR_POSITION.psLowBar;
                else                              return BAR_POSITION.psMiddleBar;
            }
            else if (loLevel >= bandMid || m_Quotes[i].H >= lb + longBar)
            {
                return BAR_POSITION.psHighBar;
            }
            else if (hiLevel <= bandMid || m_Quotes[i].L <= lb + shortBar)
            {
                return BAR_POSITION.psLowBar;
            }
            else if (m_Quotes[i].C > hiLevel) return BAR_POSITION.psHighBar;
            else if (m_Quotes[i].C < loLevel) return BAR_POSITION.psLowBar;
            else                              return BAR_POSITION.psMiddleBar;
        }

        public int GetTrendBars(ref short hiBars, ref short loBars, ref int fullBars,
            ref HIT_LEVEL lastHit, ref BAR_POSITION lastBar, ref float moneyFlow,
            int index = -1, bool continuous = false)
        {
            float lb = 0f, ub = 0f;
            float flowIn = 0f, flowOut = 0f;
            int trendBars = 0;

            BAR_POSITION trend = BAR_POSITION._psNoBar;
            lastBar  = BAR_POSITION._psNoBar;
            fullBars = 0;
            hiBars   = 0;
            loBars   = 0;
            moneyFlow = 0f;

            if (index < 0)
                index = m_Quotes.Count - 1;

            for (int i = index; i >= index - m_BarsWatch + 1; i--)
            {
                if (!m_TA.BollingerBand(m_BarsBB, i, ref lb, ref ub))
                {
                    if (trendBars == 0) trendBars = -m_BarsWatch - 1;
                    return trendBars;
                }

                BAR_POSITION bar = _getBarPos(i, lb, ub);

                if (trend == BAR_POSITION._psNoBar && bar != BAR_POSITION.psMiddleBar)
                    trend = bar;

                if (i == index)
                {
                    float c    = m_Quotes[index].C;
                    float top  = lb + (ub - lb) * Fib764;
                    float bot  = lb + (ub - lb) * Fib236;
                    float mid1 = lb + (ub - lb) * Fib382;
                    float mid2 = lb + (ub - lb) * Fib618;

                    if      (c > top)              lastHit = HIT_LEVEL.hlTop;
                    else if (c < bot)              lastHit = HIT_LEVEL.hlBot;
                    else if (c > mid1 && c < mid2) lastHit = HIT_LEVEL.hlAvg;
                    else                           lastHit = HIT_LEVEL.hlNil;

                    lastBar = bar;
                }

                if (bar == BAR_POSITION.psHighBar)
                {
                    hiBars++;
                    flowIn += m_Quotes[i].GetW() * m_Quotes[i].V;
                }
                else if (bar == BAR_POSITION.psLowBar)
                {
                    loBars++;
                    flowOut += m_Quotes[i].GetW() * m_Quotes[i].V;
                }

                switch (trend)
                {
                    case BAR_POSITION.psHighBar:
                        if (bar == BAR_POSITION.psLowBar && continuous) return hiBars;
                        if (m_Quotes[i].H > lb + (ub - lb) * Fib764)   fullBars++;
                        break;

                    case BAR_POSITION.psLowBar:
                        if (bar == BAR_POSITION.psHighBar && continuous) return -loBars;
                        if (m_Quotes[i].L < lb + (ub - lb) * Fib236)    fullBars++;
                        break;
                }
            }

            if      (hiBars > loBars) return  hiBars;
            else if (hiBars < loBars) return -loBars;
            else                      return  0;
        }

        public float GetStrength()
        {
            const int NumBars = 5;
            int index = m_Quotes.Count - 1;

            int   barCount = 0;
            float weight   = 0f;
            float xForce   = 0f;
            float dl = 0f, ds = 0f;
            float lb = 0f, ub = 0f;

            for (int i = index; i >= index - NumBars + 1; i--)
            {
                if (!m_TA.BollingerBand(m_BarsBB, i, ref lb, ref ub))
                    break;

                var q  = m_Quotes[i];
                float mb = (lb + ub) / 2f;
                float rb = (ub - lb) / 2f;
                float r  = q.H - q.L;
                float m  = (q.H + q.L) / 2f;
                float cw = (q.L + q.H + q.O + 2f * q.C) / 5f;

                if (i == index)
                {
                    dl = (ub - q.C) / mb;
                    ds = (q.C - lb) / mb;
                }

                float xf;
                if (m >= mb && cw > mb)
                    xf = rb * Math.Sign(ub - q.C) * (float)Math.Sqrt(Math.Abs((ub - q.C) * r)) / (rb * mb);
                else if (m < mb && cw < mb)
                    xf = rb * Math.Sign(q.C - lb) * (float)Math.Sqrt(Math.Abs((q.C - lb) * r)) / (rb * mb);
                else
                    xf = 0f;

                barCount++;
                float w = 1f / barCount;
                weight += w;
                xForce += w * xf;
            }

            if (barCount == 0) return 0f;

            xForce *= 100f * (xForce > 0f ? dl : ds) / weight;
            return xForce;
        }

        public int GetAvgBand(ref float avgLb, ref float avgUb, int numBars = 5)
        {
            float ubSum = 0f, lbSum = 0f, ws = 0f;
            float lb = 0f, ub = 0f;
            int bars = 0;

            for (int i = 0; i < numBars; i++)
            {
                int index = m_Quotes.Count - 1 - i;
                if (!m_TA.BollingerBand(m_BarsBB, index, ref lb, ref ub))
                    break;

                float wt = m_Quotes[index].V / (float)(i + 1);
                ubSum += 100f * wt * (m_Quotes[index].H - lb) / (ub - lb);
                lbSum += 100f * wt * (m_Quotes[index].L - lb) / (ub - lb);
                ws    += wt;
                bars++;
            }

            if (bars == 0) return 0;

            avgLb = lbSum / ws;
            avgUb = ubSum / ws;
            return bars;
        }

        public float GetAvgBandWidth()
        {
            float midPoint = 0f;
            return GetAvgBandWidth(ref midPoint);
        }

        public float GetAvgBandWidth(ref float midPoint)
        {
            float bandWidthSum = 0f, midPointSum = 0f;
            float lb = 0f, ub = 0f;
            int bars = 0;

            for (int i = 0; i < m_BarsWatch; i++)
            {
                if (!m_TA.BollingerBand(m_BarsBB, m_Quotes.Count - 1 - i, ref lb, ref ub))
                    break;
                bandWidthSum += (ub - lb) / (ub + lb);
                midPointSum  += (ub + lb) / 2f;
                bars++;
            }

            if (bars == 0) { midPoint = 0f; return 0f; }

            midPoint = midPointSum / bars;
            return bandWidthSum / bars;
        }

        public float GetAvgBarSize()
        {
            float barSizeSum = 0f;
            float lb = 0f, ub = 0f;

            for (int i = 0; i < m_BarsWatch; i++)
            {
                int index = m_Quotes.Count - 1 - i;
                if (m_TA.BollingerBand(m_BarsBB, index, ref lb, ref ub))
                    barSizeSum += m_Quotes[index].Range * 2f / (ub + lb);
            }

            return barSizeSum / m_BarsWatch;
        }

        public void SetQuotes(QuoteSeries quotes)
        {
            m_Quotes = quotes;
            m_TA.SetQuotes(quotes);
        }

        public short WatchBars
        {
            get => m_BarsWatch;
            set => m_BarsWatch = value;
        }

        public short BbBars => m_BarsBB;

        public bool GetBandEnvelope(ref float lb, ref float ub, int index = -1)
        {
            index = m_Quotes.Count + index;
            return m_TA.BollingerBand(m_BarsBB, index, ref lb, ref ub);
        }
    }
}
