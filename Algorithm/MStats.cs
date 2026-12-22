using Stock;

namespace Blash
{
    static class MStats
    {
        public static int GetAvgVol(QuoteSeries quotes, int numDays)
        {
            float vol = 0f;
            numDays = Math.Min(numDays, quotes.Count);

            for (int i = quotes.Count - numDays; i < quotes.Count; i++)
                vol += quotes[i].V;

            return (int)Math.Round(vol / numDays);
        }

        public static float GetPerform(QuoteSeries quotes, int numDays, int lastIndex)
        {
            const float InvestAmt = 100f;
            float totalShares = 0f;
            float totalAmount = 0f;

            for (int i = lastIndex - numDays + 1; i <= lastIndex; i++)
            {
                var quote = quotes[i];
                totalAmount += InvestAmt;
                totalShares += InvestAmt / quote.GetW();
            }

            return totalShares * quotes[lastIndex].GetW() / totalAmount;
        }

        public static float GetAvgPerform(QuoteSeries quotes, short numDays, int avgDays)
        {
            float totalPerform = 0f;
            try
            {
                int lastDayIndex = numDays + avgDays > quotes.Count
                    ? quotes.Count - numDays
                    : avgDays;

                for (int i = quotes.Count - lastDayIndex; i < quotes.Count; i++)
                    totalPerform += GetPerform(quotes, numDays, i);

                return 100f * totalPerform / avgDays - 100f;
            }
            catch
            {
                return 0f;
            }
        }

        public static float GetAvgAcc(QuoteSeries quotes, int longSize, int shortSize, int avgSize)
        {
            if (quotes.Count < longSize + shortSize + avgSize)
                return 0f;

            float perfShort = 0f;
            float perfLong = 0f;

            for (int i = 0; i < avgSize; i++)
            {
                perfShort += GetPerform(quotes, shortSize, quotes.Count - 1 - i);
                perfLong  += GetPerform(quotes, longSize,  quotes.Count - 1 - shortSize - i);
            }

            perfShort = perfShort / avgSize - 1f;
            perfLong  = perfLong  / avgSize - 1f;

            float acc = (1f + perfShort) / (1f + perfLong * shortSize / longSize);
            return (acc - 1f) * 100f;
        }

        public static float GetAvgBarsize(QuoteSeries quotes, int begIndex, int size)
        {
            float unused = 0f;
            return GetAvgBarsize(quotes, begIndex, size, out unused);
        }

        public static float GetAvgBarsize(QuoteSeries quotes, int begIndex, int size, out float avgPrice)
        {
            avgPrice = 0f;
            float avgSize = 0f;

            int endIndex = begIndex + size - 1;

            if (endIndex < 0)
                return 0f;

            if (begIndex < 0)
                begIndex = 0;

            for (int i = begIndex; i <= endIndex; i++)
            {
                var q = quotes[i];
                avgSize  += (q.H - q.L) / (q.H + q.L);
                avgPrice += q.H + q.L;
            }

            avgPrice = 0.5f * avgPrice / (endIndex - begIndex + 1);
            return avgSize * 2f / (endIndex - begIndex + 1);
        }

        public static float GetPriceActiveness(QuoteSeries quotes)
        {
            if (quotes is null || quotes.Count < 2)
                return 0f;

            int lastIndex = quotes.Count - 1;

            float p1  = GetAvgBarsize(quotes, lastIndex,      1, out float avg1);
            float p4  = GetAvgBarsize(quotes, lastIndex - 5,  4, out float avg2);
            float p16 = GetAvgBarsize(quotes, lastIndex - 21, 16);

            int sign = avg1 > avg2 ? 1 : -1;

            return p16 == 0f
                ? sign * p1 / p4
                : sign * p1 / Fibonacci.GoldenCombine(p4, p16);
        }

        public static float GetAvgVolume(QuoteSeries quotes, int begIndex, int size)
        {
            float avgVol = 0f;

            int endIndex = begIndex + size - 1;

            if (endIndex < 0)
                return 0f;

            if (begIndex < 0)
                begIndex = 0;

            for (int i = begIndex; i <= endIndex; i++)
                avgVol += quotes[i].V;

            return avgVol * 2f / (endIndex - begIndex + 1);
        }

        public static float GetVolumeActiveness(QuoteSeries quotes)
        {
            if (quotes is null || quotes.Count < 2)
                return 0f;

            int lastIndex = quotes.Count - 1;

            float v1  = GetAvgVolume(quotes, lastIndex,      1);
            float v4  = GetAvgVolume(quotes, lastIndex - 5,  4);
            float v16 = GetAvgVolume(quotes, lastIndex - 21, 16);

            return v16 == 0f
                ? v1 / v4
                : v1 / Fibonacci.GoldenCombine(v4, v16);
        }
    }
}
