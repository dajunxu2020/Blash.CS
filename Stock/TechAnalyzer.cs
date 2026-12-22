namespace Stock
{
    public enum MovingAverage
    {
        Simple = 0,
        EMA = 1,
        VolumeAdjusted = 2,
        Weighted = 3,
        NaturalVolume = 4
    }

    public class MACDBar
    {

        private int _index;
        private int _count;
        private float _energy;

        public MACDBar(int I, float e)
        {
            _index = I;
            _count = 1;
            _energy = e;
        }

        public void Add(float e)
        {
            if (e > 0f ^ _energy > 0f)
            {
                throw new Exception("invalid parameter");
            }
            _count += 1;
            _energy += e;
        }

        public float AvgEnergy()
        {
            return _energy / _count;
        }

        public int Index
        {
            get
            {
                return _index;
            }
        }

        public int Count
        {
            get
            {
                return _count;
            }
        }

        public float Energy
        {
            get
            {
                return _energy;
            }
        }


    }

    public class MACDBars
    {

        private List<MACDBar> _bars;
        public MACDBars()
        {
            _bars = new List<MACDBar>();
        }


        public void Add(MACDBar bar)
        {
            _bars.Add(bar);
        }

        public List<MACDBar> Bars
        {
            get
            {
                return _bars;
            }
        }

        public float GetMaxEnergy()
        {

            float maxEnergy = float.MinValue;
            foreach (MACDBar b in _bars)
            {
                float e = Math.Abs(b.Energy);
                if (e > maxEnergy)
                {
                    maxEnergy = e;
                }
            }

            return maxEnergy;

        }

        public float GetMinEnergy()
        {
            float minEnergy = float.MaxValue;
            foreach (MACDBar b in _bars)
            {
                float e = Math.Abs(b.Energy);
                if (e < minEnergy)
                {
                    minEnergy = e;
                }
            }
            return minEnergy;
        }

        public int GetMaxBarCount()
        {

            int maxCount = int.MinValue;
            foreach (MACDBar b in _bars)
            {
                if (b.Count > maxCount)
                {
                    maxCount = b.Count;
                }
            }
            return maxCount;

        }

        public int GetMinBarCount()
        {
            int minCount = int.MaxValue;
            foreach (MACDBar b in _bars)
            {
                if (b.Count < minCount)
                {
                    minCount = b.Count;
                }
            }
            return minCount;

        }

        public List<float> GetEnergyTotals()
        {
            float negEnergyTotal = 0f;
            float posEnergyTotal = 0f;

            foreach (MACDBar b in _bars)
            {
                if (b.Energy < 0f)
                {
                    negEnergyTotal += b.Energy;
                }
                else
                {
                    posEnergyTotal += b.Energy;
                }
            }
            var totals = new List<float>();
            totals.Add(negEnergyTotal);
            totals.Add(posEnergyTotal);
            return totals;
        }

        public float GetAvgEnergy()
        {
            float total = 0f;
            foreach (MACDBar b in _bars)
                total += Math.Abs(b.Energy);

            return total;

        }



    }

    public class TechAnalyzer
    {

        private const int EMA_MinBars = 20;
        private const int EMA_MaxBars = 500;

        private bool m_UseAllSamples = false;

        private QuoteSeries m_Quotes;

        private MovingAverage m_MaMethod;

        public bool UseAllSamples
        {
            get
            {
                return m_UseAllSamples;
            }
            set
            {
                m_UseAllSamples = value;
            }
        }

        public MovingAverage MAMethod
        {
            set
            {
                m_MaMethod = value;
            }
        }

        public void SetQuotes(QuoteSeries Quotes)
        {
            m_Quotes = Quotes;
        }

        public bool BollingerBandNew(int ExpectedSize, int Index, ref float Lb, ref float Ub)
        {

            int SampleSize = _getSampleSize(Index, ExpectedSize);

            if (SampleSize == 0)
            {
                return false;
            }

            int I;
            float wt, ws = default;
            float mvavg, wq, ss = default, StdDev;
            mvavg = MA(SampleSize, Index);
            var loopTo = SampleSize - 1;
            for (I = 0; I <= loopTo; I++)
            {
                wt = _Weight(SampleSize, Index - I, (short)I);
                wq = m_Quotes[Index - I].GetW();
                ws = ws + wt;
                ss = ss + wt * (wq - mvavg) * (wq - mvavg);
            }
            if (ws <= 0f)
            {
                return false;
            }
            StdDev = (float)Math.Sqrt((double)(ss / ws));
            mvavg = MA(SampleSize, Index);
            Lb = mvavg - StdDev * 2f;
            Ub = mvavg + StdDev * 2f;
            return true;
        }

        public bool BollingerBand(int BarsBB, int Index, ref float Lb, ref float Ub)
        {

            if (!_validateSampleSize(ref Index, BarsBB))
            {
                return false;
            }

            // should make sure Index < m_Quotes.count

            int I;
            float wt, ws = default;
            float mvavg, wq, ss = default, StdDev;
            mvavg = MA(BarsBB, Index);
            var loopTo = BarsBB - 1;
            for (I = 0; I <= loopTo; I++)
            {
                wt = _Weight(BarsBB, Index - I, (short)I);
                wq = m_Quotes[Index - I].GetW();
                ws = ws + wt;
                ss = ss + wt * (wq - mvavg) * (wq - mvavg);
            }
            if (ws <= 0f)
            {
                return false;
            }
            StdDev = (float)Math.Sqrt((double)(ss / ws));
            mvavg = MA(BarsBB, Index);
            Lb = mvavg - StdDev * 2f;
            Ub = mvavg + StdDev * 2f;
            return true;
        }

        private float _stocRSI(int BarsRSI, int Index)
        {
            if (!_validateSampleSize(ref Index, BarsRSI))
            {
                return 0f;
            }

            SingleQuote Quote, QuotePrev;
            float loss = default, gain = default, Rs;
            float gainLast = default, lossLast = default;
            int I;
            var loopTo = BarsRSI - 1;
            for (I = 1; I <= loopTo; I++)
            {
                Quote = m_Quotes[Index - I];
                QuotePrev = m_Quotes[Index - I - 1];
                if (QuotePrev.GetW() < Quote.GetW())
                {
                    gain = gain + Quote.GetW() - QuotePrev.GetW();
                }
                else
                {
                    loss = loss + QuotePrev.GetW() - Quote.GetW();
                }
            }

            QuotePrev = m_Quotes[Index - 1];
            Quote = m_Quotes[Index];
            if (QuotePrev.GetW() < Quote.GetW())
            {
                gainLast = Quote.GetW() - QuotePrev.GetW();
            }
            else
            {
                lossLast = QuotePrev.GetW() - Quote.GetW();
            }

            if (lossLast == 0f & loss == 0f)
            {
                Rs = 0f;
            }
            else
            {
                Rs = (gain * (BarsRSI - 1) / BarsRSI + gainLast) / (loss * (BarsRSI - 1) / BarsRSI + lossLast);
            }

            return 100f - 100f / (1f + Rs);

        }

        public float StocRSI(int BarsStoc, int BarsRSI, int Index)
        {
            if (!_validateSampleSize(ref Index, BarsStoc))
            {
                return 0f;
            }

            int I;
            float MaxRSI, MinRSI;
            float CurRSI;

            MinRSI = 100f;
            MaxRSI = 0f;
            var loopTo = BarsStoc - 1;
            for (I = 0; I <= loopTo; I++)
            {
                CurRSI = _stocRSI(BarsStoc, Index - I);
                if (CurRSI < MinRSI)
                {
                    MinRSI = CurRSI;
                }
                if (CurRSI > MaxRSI)
                {
                    MaxRSI = CurRSI;
                }
            }

            CurRSI = _stocRSI(BarsRSI, Index);
            return (CurRSI - MinRSI) / (MaxRSI - MinRSI);

        }

        private int _getSampleSize(int Offset, int ExpectedSize)
        {
            if (Offset > m_Quotes.Count)
            {
                Offset = m_Quotes.Count - 1;
            }

            if (m_UseAllSamples)
            {
                if (Offset < 1 | m_Quotes.Count < 2)
                {
                    return 0;
                }
                else if (Offset + 1 < ExpectedSize)
                {
                    // the number of all samples can be used should be "size - 1", 
                    // for example offset = 2, then size = 3, so number of sample can be used = 2
                    return Offset;
                }
                else
                {
                    return ExpectedSize;
                }
            }
            else if (Offset + 1 < ExpectedSize | m_Quotes.Count < ExpectedSize)
            {
                return 0;
            }
            else
            {
                return ExpectedSize;
            }
        }

        private bool _validateSampleSize(ref int Offset, int Bars)
        {
            // ByVal should be used as ByRef for Offset
            // Set to ByRef could avoid problem for the case when Offset is really > m_Quotes.Count - 1, although this shouldn't never happen
            // invalid Offset used in calling function could cause not drawing chart correctly.
            if (Offset > m_Quotes.Count)
            {
                Offset = m_Quotes.Count - 1;
            }

            if (Offset < Bars - 1 || m_Quotes.Count < Bars)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public float RSI(float N, int index = -1)
        {

            if (N > m_Quotes.Count)
            {
                N = m_Quotes.Count;
            }

            if (index < 0)
            {
                index = m_Quotes.Count - 1;
            }

            SingleQuote Quote, QuotePrev;

            int I;

            float loss = 0f;
            float gain = 0f;

            var loopTo = (int)Math.Round(N);
            for (I = 1; I <= loopTo; I++)
            {
                // For I = begIndex To index
                Quote = m_Quotes[I];
                QuotePrev = m_Quotes[I - 1];
                if (Quote.C < QuotePrev.C)
                {
                    loss += QuotePrev.C - Quote.C;
                }
                else
                {
                    gain += Quote.C - QuotePrev.C;
                }
            }

            gain = gain / N;
            loss = loss / N;

            float K = 2f / (N + 1f); // standard EMA
            K = 1f / N; // for welder's version 

            var loopTo1 = index;
            for (I = (int)Math.Round(N + 1f); I <= loopTo1; I++)
            {
                Quote = m_Quotes[I];
                QuotePrev = m_Quotes[I - 1];
                if (Quote.C < QuotePrev.C)
                {
                    loss = loss * (1f - K) + (QuotePrev.C - Quote.C) * K;
                    gain = gain * (1f - K);
                }
                else
                {
                    loss = loss * (1f - K);
                    gain = gain * (1f - K) + (Quote.C - QuotePrev.C) * K;
                }
            }

            return gain / (gain + loss) * 100f;

        }

        public float RSI_EMA(float N, int index = -1)
        {
            if (index < 0)
            {
                index = m_Quotes.Count - 1;
            }
            else if (index > m_Quotes.Count - 1)
            {
                throw new Exception("invalid index");
            }

            var quotesU = new QuoteSeries();
            var quotesD = new QuoteSeries();

            int begindex = index - EMA_MinBars;
            if (begindex < 1)
            {
                begindex = 1;
            }


            float diff;
            for (int i = index, loopTo = begindex; i >= loopTo; i -= 1)
            {
                diff = m_Quotes[i].C - m_Quotes[i - 1].C;
                if (diff > 0f)
                {
                    quotesU.AddQuote(m_Quotes[i].T, diff, diff, diff, diff, diff, m_Quotes[i].V);
                    quotesD.AddQuote(m_Quotes[i].T, 0f, 0f, 0f, 0f, 0f, m_Quotes[i].V);
                }
                else
                {
                    quotesU.AddQuote(m_Quotes[i].T, 0f, 0f, 0f, 0f, 0f, m_Quotes[i].V);
                    quotesD.AddQuote(m_Quotes[i].T, -diff, -diff, -diff, -diff, -diff, m_Quotes[i].V);
                }
            }

            quotesU.Sort();
            quotesD.Sort();

            var tempQuotes = m_Quotes;

            m_Quotes = quotesU;
            float emaU = EMA((int)Math.Round(N), m_Quotes.Count - 1);

            m_Quotes = quotesD;
            float emaD = EMA((int)Math.Round(N), m_Quotes.Count - 1);

            m_Quotes = tempQuotes;

            float rs = emaU / emaD;

            return 100f - 100f / (1f + rs);
        }

        public float EMA(int N, int Index)
        {

            if (Index > m_Quotes.Count - 1)
            {
                throw new Exception("invalid index");
            }

            if (m_Quotes.Count < N)
            {
                N = m_Quotes.Count;
            }

            float result = 0f;
            int Num = 0;
            int MaxBars = EMA_MaxBars;
            if (m_Quotes.Count < MaxBars)
            {
                MaxBars = m_Quotes.Count;
            }

            int begIndex = Index - N + 1;
            if (begIndex <= 0)
            {
                begIndex = 0;
                result = m_Quotes[begIndex].C;
                begIndex = 1;
            }
            else
            {
                int SMABeginIndex = Index - MaxBars;
                if (N > MaxBars)
                {
                    SMABeginIndex = Index - N;
                }
                if (SMABeginIndex < 0)
                {
                    SMABeginIndex = 0;
                }
                int endIndex = SMABeginIndex + N - 1;
                if (endIndex > Index - N)
                {
                    endIndex = Index - N;
                }
                result = 0f;
                for (int i = SMABeginIndex, loopTo = endIndex; i <= loopTo; i++)
                {
                    result += m_Quotes[i].C;
                    Num += 1;
                }
                result /= Num;
                begIndex = endIndex + 1;
            }

            float k = (float)(2d / (N + 1));

            Num = 0;
            for (int i = begIndex, loopTo1 = Index; i <= loopTo1; i++)
            {
                result = m_Quotes[i].C * k + result * (1f - k);
                Num += 1;
            }

            return result;

        }

        public float MACD(int smallN, int LargeN, int N, ref float signal, int index = -1)
        {

            if (index < 0)
            {
                index = m_Quotes.Count - 1;
            }
            else if (index > m_Quotes.Count - 1)
            {
                throw new Exception("invalid index");
            }

            var quotes = new QuoteSeries();
            quotes.AllowNegative = true;

            float result = EMA(smallN, index) - EMA(LargeN, index);

            int begindex = index - N - N;
            if (begindex < 0)
            {
                begindex = 0;
            }
            float c;
            for (int i = index - 1, loopTo = begindex; i >= loopTo; i -= 1)
            {
                c = EMA(smallN, i) - EMA(LargeN, i);
                quotes.AddQuote(m_Quotes[i].T, c, c, c, c, c, m_Quotes[i].V);
            }

            quotes.Sort();
            // quotes.DebugDump()

            var tempQoutes = m_Quotes;

            m_Quotes = quotes;

            signal = EMA(N, quotes.Count - 1);

            m_Quotes = tempQoutes;

            return result;

        }

        public float MA(int BarsMA, int Index)
        {
            int I;
            float wt;
            float ss = default, ws = default;
            var loopTo = BarsMA - 1;
            for (I = 0; I <= loopTo; I++)
            {
                wt = _Weight(BarsMA, Index - I, (short)I);
                ws = ws + wt;
                ss = ss + wt * m_Quotes[Index - I].GetW();
            }
            return ss / ws;
        }

        // offset is 0 based
        private float _Weight(int BarsMA, int Index, short Offset)
        {
            float wt;
            switch (m_MaMethod)
            {
                case MovingAverage.Simple:
                    {
                        wt = 1f;
                        break;
                    }
                case MovingAverage.VolumeAdjusted:
                    {
                        wt = m_Quotes[Index].V;
                        break;
                    }
                case MovingAverage.NaturalVolume:
                    {
                        var quote = m_Quotes[Index];
                        // wt = Fibonacci.GetValueAtLevel(FibLevel.F06, (quote.H - quote.L) / quote.C, Math.Abs(quote.C - quote.O) / quote.C)
                        wt = (float)(quote.V / (double)(Offset + 1));
                        break;
                    }
                case MovingAverage.Weighted:
                    {
                        wt = BarsMA - Offset;
                        break;
                    }

                default:
                    {
                        throw new Exception("TechAnalyzer : Unsupported weight method");
                    }
            }
            return wt;
        }

        public QuoteSeries Quotes
        {
            get
            {
                return m_Quotes;
            }
        }

        public float GetTrend(int NumBars, int index = -1)
        {
            // what's the general Tech Analysis to determine the trend?
            if (index == -1)
            {
                index = m_Quotes.Count - 1;
            }
            float avgPrice = MA(NumBars, index);
            return m_Quotes[index].C - avgPrice;
        }

        public void UpdateQuotesTAData()
        {

            float Ub = default, Lb = default;

            for (int I = m_Quotes.Count - 1; I >= EMA_MinBars - 1; I -= 1)
            {
                if (BollingerBand(20, I, ref Lb, ref Ub))
                {
                    var qx = new TAData();
                    qx.BbLB = Lb;
                    qx.BbUB = Ub;
                    float signal = 0f;
                    qx.MACD = MACD(12, 26, 9, ref signal, I);
                    qx.MACDSignal = signal;
                    qx.EMALarge = EMA(26, I);
                    qx.EMASmall = EMA(12, I);
                    qx.RSI = RSI(14f, I);
                    Quotes.UpdateTAData(I, qx);
                }
            }

        }

        public MACDBars GetMACDBars()
        {

            if (m_Quotes.Count <= ChartGraphics.Bollinger_SampleSize)
            {
                return null;
            }

            var bars = new MACDBars();

            MACDBar bar = null;

            for (int i = 0, loopTo = m_Quotes.Count - 1; i <= loopTo; i++)
            {
                var qx = m_Quotes[i].A;
                if (qx is null)
                {
                    continue;
                }
                if (bar is null || bar.Energy > 0f ^ qx.MACDHistogram > 0f)
                {
                    bar = new MACDBar(i, qx.MACDHistogram);
                    bars.Add(bar);
                }
                else
                {
                    bar.Add(qx.MACDHistogram);
                }
            }

            return bars;

        }


    }
}