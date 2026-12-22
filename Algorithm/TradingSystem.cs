using Stock;
using System.Diagnostics;

namespace Blash
{
    public enum TradingPhase
    {
        Buying = 0,
        Selling = 1,
        BuyEntered = 2,
        SellEntered = 3,
        BuyEntering = 4,
        SellEntering = 5,
        BuyTracking = 6,
        SellTracking = 7
    }

    public enum TradingScheme
    {
        Minute5 = 0,
        Minute10 = 1,
        Hourly = 2,
        Daily = 3,
        Weekly = 4
    }

    public enum TrendSign
    {
        Unknown = 9973,
        Positive = 1,
        Negative = -1,
        Neutral = 0
    }

    public struct SchemeParameters
    {
        public TradingScheme Scheme;
        public TimeFrameValue HigherTimeFrame;
        public float HigherTimeFrameBarSize;
        public int MinimumTrendSigns;
        public int TurningSignThreshold;
        public float[] LevelTolerance;
    }

    public class TradingSystem
    {
        private const int Bollinger_Size = 20;
        private int m_SampleSize = 20;
        private SortedList<float, PriceLevel> m_PriceLevels;
        private TechAnalyzer m_TA = new TechAnalyzer();

        public int SampleSize
        {
            get => m_SampleSize;
            set => m_SampleSize = value;
        }

        public static string GetSignSymbol(TrendSign sign) => sign switch
        {
            TrendSign.Negative => "-",
            TrendSign.Neutral => "o",
            TrendSign.Positive => "+",
            _ => ""
        };

        public static string GetSignLiteral(TrendSign sign) => sign switch
        {
            TrendSign.Positive => "Positive",
            TrendSign.Negative => "Negative",
            _ => "Neutral"
        };

        private static readonly float _GetQuoteSign_M = Fibonacci.Level(FibLevel.F05);
        private static readonly float _GetQuoteSign_Band = Fibonacci.Level(FibLevel.F05) - Fibonacci.Level(FibLevel.F00);

        public static int GetQuoteSign(SingleQuote quote, float lb, float ub)
        {
            int category = 0;
            return GetQuoteSign(quote, lb, ub, ref category);
        }

        public static int GetQuoteSign(SingleQuote quote, float lb, float ub, ref int category)
        {
            float range = ub - lb;
            float L = (quote.L - lb) / range;
            float H = (quote.H - lb) / range;
            float O = (quote.O - lb) / range;
            float C = (quote.C - lb) / range;
            float W = (quote.GetW() - lb) / range;
            float gap = Math.Abs(O - C);

            if (L >= _GetQuoteSign_M)
            {
                category = 0; return 1;
            }
            else if (H <= _GetQuoteSign_M)
            {
                category = 1; return -1;
            }
            else if (L < 0f)
            {
                if (H < Fibonacci.Level(FibLevel.F06))
                {
                    category = 2; return -1;
                }
                else if (H < Fibonacci.Level(FibLevel.F07))
                {
                    category = 3; return -1;
                }
                else if (H < Fibonacci.Level(FibLevel.F08))
                {
                    category = 4;
                    if (C < _GetQuoteSign_M)
                        return (O < _GetQuoteSign_M || gap > _GetQuoteSign_Band) ? -1 : 0;
                    return 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F10))
                {
                    category = 5;
                    if (C < Fibonacci.Level(FibLevel.F06) && O < Fibonacci.Level(FibLevel.F06) && gap > _GetQuoteSign_Band)
                        return -1;
                    if (C >= Fibonacci.Level(FibLevel.F08) && gap > _GetQuoteSign_Band)
                        return 1;
                    return 0;
                }
                else
                {
                    category = 6;
                    if (C > Fibonacci.Level(FibLevel.F08) && gap >= _GetQuoteSign_Band) return 1;
                    if (C < Fibonacci.Level(FibLevel.F01) && gap >= _GetQuoteSign_Band) return -1;
                    return 0;
                }
            }
            else if (L < Fibonacci.Level(FibLevel.F01))
            {
                if (H < Fibonacci.Level(FibLevel.F06))
                {
                    category = 7;
                    return (C > _GetQuoteSign_M && O > _GetQuoteSign_M && C > O) ? 0 : -1;
                }
                else if (H < Fibonacci.Level(FibLevel.F07))
                {
                    category = 8;
                    return (C > _GetQuoteSign_M && O > _GetQuoteSign_M) ? 0 : -1;
                }
                else if (H < Fibonacci.Level(FibLevel.F08))
                {
                    category = 9;
                    if (C < _GetQuoteSign_M)
                        return (O < _GetQuoteSign_M || gap > _GetQuoteSign_Band) ? -1 : 0;
                    return 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F10))
                {
                    category = 10;
                    if (C > Fibonacci.Level(FibLevel.F08) && gap >= _GetQuoteSign_Band) return 1;
                    if (C < Fibonacci.Level(FibLevel.F02) && gap >= _GetQuoteSign_Band) return -1;
                    return 0;
                }
                else
                {
                    category = 11;
                    return C >= Fibonacci.Level(FibLevel.F08) ? 1 : 0;
                }
            }
            else if (L < Fibonacci.Level(FibLevel.F02))
            {
                if (H < Fibonacci.Level(FibLevel.F06))
                {
                    category = 12;
                    return (O - C >= _GetQuoteSign_Band || O >= _GetQuoteSign_M && C <= Fibonacci.Level(FibLevel.F02)) ? -1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F07))
                {
                    category = 13;
                    return (O < Fibonacci.Level(FibLevel.F06) && O - C > _GetQuoteSign_Band) ? -1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F08))
                {
                    category = 14;
                    if (C > Fibonacci.Level(FibLevel.F07) && gap > _GetQuoteSign_Band) return 1;
                    if (C < Fibonacci.Level(FibLevel.F01) && gap > _GetQuoteSign_Band) return -1;
                    return 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F10))
                {
                    category = 15;
                    return (C >= Fibonacci.Level(FibLevel.F07) && gap >= _GetQuoteSign_Band && W >= Fibonacci.Level(FibLevel.F06)) ? 1 : 0;
                }
                else
                {
                    category = 16;
                    return (C >= Fibonacci.Level(FibLevel.F07) && gap >= _GetQuoteSign_Band) ? 1 : 0;
                }
            }
            else if (L < Fibonacci.Level(FibLevel.F03))
            {
                if (H < Fibonacci.Level(FibLevel.F06))
                {
                    category = 17;
                    return (W <= Fibonacci.Level(FibLevel.F03) && C <= Fibonacci.Level(FibLevel.F03) && O <= _GetQuoteSign_M) ? -1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F07))
                {
                    category = 18; return 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F08))
                {
                    category = 19;
                    return (W >= Fibonacci.Level(FibLevel.F07) && C >= Fibonacci.Level(FibLevel.F07) && O >= _GetQuoteSign_M) ? 1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F10))
                {
                    category = 20;
                    return (C >= Fibonacci.Level(FibLevel.F07) && (O >= _GetQuoteSign_M || gap >= _GetQuoteSign_Band)) ? 1 : 0;
                }
                else
                {
                    category = 21;
                    return (C >= Fibonacci.Level(FibLevel.F07) && (O >= _GetQuoteSign_M || gap >= _GetQuoteSign_Band || W >= Fibonacci.Level(FibLevel.F07))) ? 1 : 0;
                }
            }
            else if (L < Fibonacci.Level(FibLevel.F05))
            {
                if (H < Fibonacci.Level(FibLevel.F06))
                {
                    category = 22; return 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F07))
                {
                    category = 23;
                    return (C > O && O > _GetQuoteSign_M && W > Fibonacci.Level(FibLevel.F06) && C > Fibonacci.Level(FibLevel.F06)) ? 1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F08))
                {
                    category = 24;
                    return (C > O && O > _GetQuoteSign_M) ? 1 : 0;
                }
                else if (H < Fibonacci.Level(FibLevel.F10))
                {
                    category = 25;
                    return (C > _GetQuoteSign_M && O > _GetQuoteSign_M || O < _GetQuoteSign_M && C > Fibonacci.Level(FibLevel.F08)) ? 1 : 0;
                }
                else
                {
                    category = 26; return 1;
                }
            }

            if (ub == lb || H == L)
                return 0;

            throw new Exception("What else?");
        }

        public void SetPriceLines(SortedList<float, PriceLevel> levels)
        {
            m_PriceLevels = levels;
        }

        public void SetQuotes(QuoteSeries quotes)
        {
            m_TA.SetQuotes(quotes);
        }

        private bool _getSign(int index, ref TrendSign sign)
        {
            float lb = 0f, ub = 0f;
            if (!m_TA.BollingerBand(Bollinger_Size, index, ref lb, ref ub))
                return false;

            int category = 0;
            sign = (TrendSign)GetQuoteSign(m_TA.Quotes[index], lb, ub, ref category);
            return true;
        }

        public TrendSign GetSign(DateTime begDate)
        {
            int index = m_TA.Quotes.FindIndex(begDate);
            return GetSign(m_TA.Quotes.Count - 1 - index);
        }

        public TrendSign GetSign(int offset)
        {
            TrendSign sign = default;
            return _getSign(m_TA.Quotes.Count - 1 - offset, ref sign) ? sign : TrendSign.Unknown;
        }

        public int GetTailLength(ref TrendSign tailSign, int offset = 0)
        {
            if (!_getSign(m_TA.Quotes.Count - offset - 1, ref tailSign))
                return 0;

            int tailLength = 1;
            TrendSign sign = default;

            for (int i = m_TA.Quotes.Count - offset - 2; i >= 0; i--)
            {
                if (!_getSign(i, ref sign) || sign != tailSign)
                    break;
                tailLength++;
            }

            return tailLength;
        }

        public int GetTrendLength(ref TrendSign trend, DateTime begDate, ref DateTime endDate)
        {
            int numNeutral = 0;
            return GetTrendLength(ref trend, begDate, ref endDate, ref numNeutral);
        }

        public int GetTrendLength(ref TrendSign trend, DateTime begDate, ref DateTime endDate, ref int NumNeutral)
        {
            TrendSign lastSign = default;
            int begIndex = -1;
            int endIndex = m_TA.Quotes.FindIndex(endDate);

            for (int i = m_TA.Quotes.FindIndex(begDate); i <= endIndex; i++)
            {
                if (_getSign(i, ref lastSign)) { begIndex = i; break; }
            }

            if (begIndex == -1)
                return 0;

            NumNeutral = lastSign == TrendSign.Neutral ? 1 : 0;
            int trendLength = 1;
            TrendSign sign = default;

            for (int i = begIndex + 1; i <= endIndex; i++)
            {
                if (!_getSign(i, ref sign))
                {
                    endDate = m_TA.Quotes[i].T;
                    break;
                }
                if (sign == TrendSign.Neutral) NumNeutral++;
                if (lastSign == TrendSign.Neutral)
                {
                    lastSign = sign;
                    trendLength++;
                }
                else if (sign == lastSign || sign == TrendSign.Neutral)
                {
                    trendLength++;
                }
                else
                {
                    endDate = m_TA.Quotes[i].T;
                    break;
                }
            }

            trend = lastSign;
            if (trend == TrendSign.Negative) trendLength = -trendLength;
            if (begIndex == endIndex) endDate = m_TA.Quotes.Last.T.AddDays(1);

            return trendLength;
        }

        public int GetTrendLength(ref TrendSign trend, int offset = 0)
        {
            int numNeutral = 0;
            return GetTrendLength(ref trend, offset, ref numNeutral);
        }

        public int GetTrendLength(ref TrendSign trend, int offset, ref int numNeutral)
        {
            TrendSign lastSign = default;
            if (!_getSign(m_TA.Quotes.Count - offset - 1, ref lastSign))
                return 0;

            numNeutral = lastSign == TrendSign.Neutral ? 1 : 0;
            int trendLength = 1;
            TrendSign sign = default;

            for (int i = m_TA.Quotes.Count - 2 - offset; i >= 0; i--)
            {
                if (!_getSign(i, ref sign)) break;
                if (sign == TrendSign.Neutral) numNeutral++;
                if (lastSign == TrendSign.Neutral)
                {
                    lastSign = sign;
                    trendLength++;
                }
                else if (sign == lastSign || sign == TrendSign.Neutral)
                {
                    trendLength++;
                }
                else
                {
                    break;
                }
            }

            trend = lastSign;
            if (trend == TrendSign.Negative) trendLength = -trendLength;

            return trendLength;
        }

        public TrendSign ForecastNextSign(SingleQuote quote, float lb, float ub)
        {
            float range = ub - lb;
            float L = (quote.L - lb) / range;
            float H = (quote.H - lb) / range;
            float O = (quote.O - lb) / range;
            float C = (quote.C - lb) / range;
            float W = (quote.GetW() - lb) / range;
            float shift = (C - O) * Fibonacci.Level(FibLevel.F06);

            var next = new SingleQuote();
            next.SetL((L + shift) * range + lb);
            next.SetH((H + shift) * range + lb);
            next.SetO((O + shift) * range + lb);
            next.SetC((C + shift) * range + lb);
            next.SetW((W + shift) * range + lb);

            int category = 0;
            return (TrendSign)GetQuoteSign(next, lb, ub, ref category);
        }

        private bool _getPhase(int index, ref TradingPhase phase)
        {
            float lb = 0f, ub = 0f;
            if (!m_TA.BollingerBand(Bollinger_Size, index, ref lb, ref ub))
                return false;

            int category = 0;
            TrendSign sign = (TrendSign)GetQuoteSign(m_TA.Quotes[index], lb, ub, ref category);

            TrendSign trend = default;
            int numNeutral = 0;
            int trendLen = GetTrendLength(ref trend, m_TA.Quotes.Count - 2 - index, ref numNeutral);
            if (trendLen == 0)
                return false;

            SingleQuote quote = m_TA.Quotes[index];

            if (trend == TrendSign.Negative)
            {
                if (sign == TrendSign.Negative)
                {
                    TrendSign nextSign = ForecastNextSign(quote, lb, ub);
                    phase = nextSign switch
                    {
                        TrendSign.Neutral => TradingPhase.BuyTracking,
                        TrendSign.Positive => TradingPhase.BuyEntering,
                        _ => TradingPhase.Selling
                    };
                }
                else if (sign == TrendSign.Positive)
                    phase = TradingPhase.BuyEntered;
                else
                    phase = TradingPhase.BuyEntering;
            }

            return true;
        }

        public TradingPhase GetSignal(SchemeParameters scheme) => default;

        public int GetAvgBand(ref float avgLb, ref float avgUb, int numBars = 5)
        {
            float ubSum = 0f, lbSum = 0f, ws = 0f;
            float lb = 0f, ub = 0f;
            int bars = 0;

            for (int i = 0; i < numBars; i++)
            {
                int index = m_TA.Quotes.Count - 1 - i;
                if (!m_TA.BollingerBand(Bollinger_Size, index, ref lb, ref ub))
                    break;

                float wt = m_TA.Quotes[index].V / (float)(i + 1);
                ubSum += 100f * wt * (m_TA.Quotes[index].H - lb) / (ub - lb);
                lbSum += 100f * wt * (m_TA.Quotes[index].L - lb) / (ub - lb);
                ws += wt;
                bars++;
            }

            if (bars == 0)
                return 0;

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

            for (int i = 0; i < m_SampleSize; i++)
            {
                if (!m_TA.BollingerBand(Bollinger_Size, m_TA.Quotes.Count - 1 - i, ref lb, ref ub))
                    break;
                bandWidthSum += (ub - lb) / (ub + lb);
                midPointSum += (ub + lb) / 2f;
                bars++;
            }

            if (bars == 0)
            {
                midPoint = 0f;
                return 0f;
            }

            midPoint = midPointSum / bars;
            return bandWidthSum / bars;
        }

        public float GetAvgBarSize()
        {
            float barSizeSum = 0f;
            float lb = 0f, ub = 0f;

            for (int i = 0; i < m_SampleSize; i++)
            {
                int index = m_TA.Quotes.Count - 1 - i;
                if (m_TA.BollingerBand(Bollinger_Size, index, ref lb, ref ub))
                    barSizeSum += m_TA.Quotes[index].Range * 2.0f / (ub + lb);
            }

            return barSizeSum / m_SampleSize;
        }

        public bool GetBandEnvelope(ref float lb, ref float ub, int index = -1)
        {
            index = m_TA.Quotes.Count + index;
            return m_TA.BollingerBand(Bollinger_Size, index, ref lb, ref ub);
        }

        protected struct BandData : IComparable<BandData>
        {
            public int Index;
            public float BandWidth;

            public int CompareTo(BandData other)
            {
                float diff = BandWidth - other.BandWidth;
                if (diff > 0f) return 1;
                if (diff < 0f) return -1;
                return 0;
            }
        }

        public float GetBandAvgRank(ref int lastRank, ref int minRank, int sampleSize, int backLength = 100)
        {
            float lb = 0f, ub = 0f;
            int validLength = 0;
            BandData[] bandRanks = new BandData[backLength];

            Debug.Assert(sampleSize > 0);
            Debug.Assert(backLength > 0);

            for (int i = 0; i < backLength; i++)
            {
                if (!m_TA.BollingerBand(Bollinger_Size, m_TA.Quotes.Count - 1 - i, ref lb, ref ub))
                    break;
                bandRanks[validLength].Index = i;
                bandRanks[validLength].BandWidth = (ub - lb) * 2f / (ub + lb);
                validLength++;
            }

            if (validLength == 0)
            {
                lastRank = -1;
                minRank = -1;
                return -1;
            }

            if (validLength < backLength)
                Array.Resize(ref bandRanks, validLength);

            if (validLength < sampleSize)
                sampleSize = validLength;

            Array.Sort(bandRanks);

            int rankSum = 0;
            minRank = -1;
            lastRank = -1;

            for (int rank = 0; rank < validLength; rank++)
            {
                if (bandRanks[rank].Index < sampleSize)
                {
                    rankSum += rank;
                    if (bandRanks[rank].Index == 0) lastRank = rank;
                    if (minRank < 0) minRank = rank;
                }
            }

            return (float)(rankSum / (double)sampleSize);
        }

        public int FindMomentum(float refBarSize, int backwardLength)
        {
            float threshold = refBarSize * Fibonacci.Level(FibLevel.F07);

            for (int i = m_TA.Quotes.Count - 1; i >= m_TA.Quotes.Count - 1 - backwardLength; i--)
            {
                var quote = m_TA.Quotes[i];
                if ((quote.H - quote.L) / quote.GetW() > threshold)
                {
                    if (quote.C >= quote.GetW() && (quote.C - quote.O) / quote.GetW() > threshold)
                        return 1;
                    if (quote.C < quote.GetW() && (quote.O - quote.C) / quote.GetW() > threshold)
                        return -1;
                    return 0;
                }
            }
            return 0;
        }

        public TradingSystem()
        {
            m_TA.MAMethod = MovingAverage.NaturalVolume;
        }

        public float GetLastEnergyRatio()
        {
            m_TA.UpdateQuotesTAData();

            List<MACDBar> bars = m_TA.GetMACDBars().Bars;

            if (bars.Count < 2)
                return bars.Count == 1 ? 99f * bars[0].Energy / Math.Abs(bars[0].Energy) : 0f;

            float avgTotal = 0f, total = 0f;
            for (int i = 0; i < bars.Count - 1; i++)
            {
                avgTotal += Math.Abs(bars[i].AvgEnergy());
                total += Math.Abs(bars[i].Energy);
            }

            var last = bars[bars.Count - 1];
            return last.Count < 6
                ? last.AvgEnergy() / (avgTotal / (bars.Count - 1))
                : last.Energy / (total / (bars.Count - 1));
        }
    }
}
