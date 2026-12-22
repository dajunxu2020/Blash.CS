using Stock;
using System.Collections.Generic;

namespace Blash
{
    public class PriceData
    {
        public TimeFrameValue Period;
        public FibLevel FibLevel;
        public float Price;
    }

    public class PriceLevel
    {
        public PriceData[] LevelData;
        public float AvgPrice;
        public int Weight;
        public float Accuracy;
    }

    public class DescendingOrder : IComparer<float>
    {
        public int Compare(float x, float y) => y.CompareTo(x);
    }

    public class PriceLevels
    {
        private static readonly FibLevel[] FibMap = new FibLevel[]
        {
            FibLevel.F00, FibLevel.F01, FibLevel.F02, FibLevel.F03, FibLevel.F05,
            FibLevel.F06, FibLevel.F07, FibLevel.F08, FibLevel.F10
        };

        public static Dictionary<TimeFrameValue, int> WeightMap;

        private struct PriceRange
        {
            public TimeFrameValue Period;
            public float[] Levels;
        }

        private int m_NumFrequency = 2;
        private PriceRange[] m_FibRanges;
        private readonly float[] m_FibLevels = Fibonacci.Levels;

        public static void InitWeightMap(bool equalWeights = false)
        {
            if (equalWeights)
            {
                WeightMap = new Dictionary<TimeFrameValue, int>
                {
                    { TimeFrame.Min1,  1 },
                    { TimeFrame.Min2,  1 },
                    { TimeFrame.Min5,  1 },
                    { TimeFrame.Min10, 1 },
                    { TimeFrame.Min15, 1 },
                    { TimeFrame.Min30, 1 },
                    { TimeFrame.Hour,  1 },
                    { TimeFrame.Day,   1 },
                    { TimeFrame.Week,  1 },
                    { TimeFrame.Month, 1 },
                    { 5,               1 },
                    { 20,              1 },
                };
            }
            else
            {
                WeightMap = new Dictionary<TimeFrameValue, int>
                {
                    { TimeFrame.Min1,  1  },
                    { TimeFrame.Min2,  1  },
                    { TimeFrame.Min5,  2  },
                    { TimeFrame.Min10, 2  },
                    { TimeFrame.Min15, 3  },
                    { TimeFrame.Min30, 4  },
                    { TimeFrame.Hour,  4  },
                    { TimeFrame.Day,   8  },
                    { TimeFrame.Week,  16 },
                    { TimeFrame.Month, 32 },
                    { 5,               16 },
                    { 20,              32 },
                };
            }
        }

        public int NumRange
        {
            get => m_NumFrequency;
            set
            {
                m_NumFrequency = value;
                m_FibRanges = new PriceRange[m_NumFrequency];
            }
        }

        public void SetLevel(int index, TimeFrameValue period, float lb, float ub)
        {
            m_FibRanges[index].Period = period;
            m_FibRanges[index].Levels = new float[m_FibLevels.Length];
            for (int i = 0; i < m_FibLevels.Length; i++)
                m_FibRanges[index].Levels[i] = lb + m_FibLevels[i] * (ub - lb);
        }

        public SortedList<float, PriceLevel> GetLevels(float gapPercent, int weightFactor = -1)
        {
            if (weightFactor < 0)
                weightFactor = WeightMap[TimeFrame.Day];

            float gap = m_FibRanges[0].Levels[4] * gapPercent;

            // min gap is between 14.6% and 23.6% fib levels
            float minGap = (m_FibRanges[0].Levels[2] - m_FibRanges[0].Levels[1]) * 0.95f;

            if (gap > minGap) gap = minGap;
            if (gap < 0.01f)  gap = 0.01f;

            var sl = new SortedList<float, PriceLevel>(new DescendingOrder());

            for (int k = 0; k < m_NumFrequency; k++)
            {
                for (int i = 0; i < m_FibLevels.Length; i++)
                {
                    var pd = new PriceData
                    {
                        Price    = m_FibRanges[k].Levels[i],
                        FibLevel = FibMap[i],
                        Period   = m_FibRanges[k].Period
                    };
                    _addLevel(sl, gap, pd);
                }
            }

            foreach (var pl in sl.Values)
            {
                float minPrice = float.MaxValue;
                float maxPrice = 0f;

                for (int i = 0; i < pl.LevelData.Length; i++)
                {
                    float w = (float)WeightMap[pl.LevelData[i].Period] / weightFactor;
                    pl.Weight    = (int)Math.Round(pl.Weight + w);
                    pl.AvgPrice += w * pl.LevelData[i].Price;
                    if (pl.LevelData[i].Price < minPrice) minPrice = pl.LevelData[i].Price;
                    if (pl.LevelData[i].Price > maxPrice) maxPrice = pl.LevelData[i].Price;
                }

                pl.Accuracy = maxPrice - minPrice;
                pl.AvgPrice = pl.AvgPrice / pl.Weight;
            }

            return sl;
        }

        private void _addLevel(SortedList<float, PriceLevel> sl, float gap, PriceData pd)
        {
            if (pd.Price < 0f)
                return;

            const float MaxDiff = 1E+07f;

            float minDiff = MaxDiff;
            float bestKey = -1f;

            foreach (float key in sl.Keys)
            {
                float diff = Math.Abs(pd.Price - key);
                if (diff < gap && diff < minDiff)
                {
                    minDiff = diff;
                    bestKey = key;
                }
            }

            if (bestKey > 0f)
            {
                var pl = sl[bestKey];
                int periodIndex = _findSamePeriod(pl, pd.Price, pd.Period, minDiff);

                if (periodIndex < 0)
                {
                    // same period already closer — add as separate entry below
                }
                else if (periodIndex == pl.LevelData.Length)
                {
                    Array.Resize(ref pl.LevelData, periodIndex + 1);
                    pl.LevelData[periodIndex] = pd;
                    return;
                }
                else
                {
                    PriceData swapPd = pl.LevelData[periodIndex];
                    pl.LevelData[periodIndex] = pd;
                    _addLevel(sl, gap, swapPd);
                    return;
                }
            }

            var newPl = new PriceLevel
            {
                LevelData = new PriceData[] { pd }
            };
            try
            {
                sl.Add(pd.Price, newPl);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private int _findSamePeriod(PriceLevel pl, float price, TimeFrameValue period, float diff)
        {
            for (int i = 1; i < pl.LevelData.Length; i++)
            {
                if (pl.LevelData[i].Period == period)
                {
                    return Math.Abs(pl.LevelData[i].Price - pl.LevelData[0].Price) > diff
                        ? i    // this entry must be swapped out
                        : -1;  // same period must be added as a different entry
                }
            }
            return pl.LevelData.Length; // this entry must be merged
        }

        public static bool GetBoundIndex(SortedList<float, PriceLevel> sl, SingleQuote quote,
            ref int hiIndex, ref int loIndex, ref int hhIndex, ref int llIndex)
        {
            // sl is in descending order
            hhIndex = 0;
            llIndex = sl.Count - 1;
            hiIndex = 0;
            loIndex = sl.Count - 1;

            var keys   = sl.Keys;
            var values = sl.Values;

            for (int index = 0; index < sl.Count; index++)
            {
                var pl1 = values[index];

                if (index < sl.Count - 1)
                {
                    for (int i = 0; i < pl1.LevelData.Length; i++)
                    {
                        if (quote.C <= pl1.LevelData[i].Price)
                        {
                            hiIndex = index;
                            var pl2 = values[index + 1];
                            for (int j = 0; j < pl2.LevelData.Length; j++)
                            {
                                if (quote.C >= pl2.LevelData[j].Price)
                                {
                                    loIndex = index + 1;
                                    break;
                                }
                            }
                            break;
                        }
                    }
                }

                for (int i = 0; i < pl1.LevelData.Length; i++)
                {
                    if (quote.H <= pl1.LevelData[i].Price)
                    {
                        hhIndex = index;
                        break;
                    }
                }

                for (int i = 0; i < pl1.LevelData.Length; i++)
                {
                    if (quote.L >= pl1.LevelData[i].Price)
                    {
                        llIndex = index;
                        break;
                    }
                }

                if (llIndex < sl.Count - 1)
                    break;
            }

            return false;
        }

        public static int GetBoundLevels(SortedList<float, int> levels, SingleQuote quote,
            ref int index, ref float lastLowerLevel, ref float lastUpperLevel, float precision = 0.005f)
        {
            int loIndex = -1;
            int hiIndex = levels.Count;

            for (index = 0; index < levels.Count; index++)
            {
                float p   = levels.Keys[index];
                float gap = precision * p;

                if (quote.C >= p - gap && quote.C <= p + gap)
                    break;

                if (hiIndex == levels.Count && quote.C <= p)
                    hiIndex = index;

                if (quote.C >= p)
                    loIndex = index;
            }

            int retval;
            if (index == levels.Count)
            {
                retval = 3;
            }
            else
            {
                loIndex = index - 1;
                hiIndex = index + 1;
                retval  = 0;
            }

            if (loIndex > -1)
            {
                lastLowerLevel = levels.Keys[loIndex];
            }
            else
            {
                lastLowerLevel = 0f;
                retval = 1;
            }

            if (hiIndex < levels.Count)
            {
                lastUpperLevel = levels.Keys[hiIndex];
            }
            else
            {
                lastUpperLevel = 0f;
                retval = 2;
            }

            return retval;
        }

        public static SortedList<float, int> GetSimpleList(SortedList<float, PriceLevel> sl)
        {
            var newSl = new SortedList<float, int>(new DescendingOrder());
            if (sl != null)
                foreach (var pl in sl.Values)
                    newSl.Add(pl.AvgPrice, pl.Weight);
            return newSl;
        }

        public static System.Collections.SortedList GetChartList(SortedList<float, PriceLevel> sl)
        {
            var newSl = new System.Collections.SortedList();
            if (sl != null)
                foreach (var pl in sl.Values)
                    newSl[pl.AvgPrice] = pl.Weight;
            return newSl;
        }

        public static void Dump(SortedList<float, PriceLevel> sl)
        {
            foreach (var pl in sl.Values)
            {
                var line = $"{pl.AvgPrice:0.00}   {pl.Weight}   {pl.Accuracy:0.00}   ";
                for (int i = pl.LevelData.Length - 1; i >= 0; i--)
                    line += $"{pl.LevelData[i].Price:0.00}:{pl.LevelData[i].FibLevel}:{pl.LevelData[i].Period}  ";
                Console.WriteLine(line);
            }
        }
    }
}
