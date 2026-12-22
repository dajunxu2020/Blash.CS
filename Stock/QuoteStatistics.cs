using Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stock
{
    public class QuoteStatistics
    {
        private float m_MinQuote = float.MaxValue;
        private float m_MaxQuote = 0f;
        private long m_MinVolume = long.MaxValue;
        private long m_MaxVolume = 0L;
        private DateTime m_MinTime = DateTime.MaxValue;
        private DateTime m_MaxTime = DateTime.MinValue;
        private DateTime m_EndTime;
        private float m_MaxMACD = float.NegativeInfinity;
        private float m_MinMACD = float.PositiveInfinity;
        private float m_MaxHistogramSize = 0f;

        public float MaxQuote { get => m_MaxQuote; internal set => m_MaxQuote = value; }
        public float MinQuote { get => m_MinQuote; internal set => m_MinQuote = value; }
        public float MaxMACD { get => m_MaxMACD; internal set => m_MaxMACD = value; }
        public float MinMACD { get => m_MinMACD; internal set => m_MinMACD = value; }
        public float MaxHistogramSize { get => m_MaxHistogramSize; internal set => m_MaxHistogramSize = value; }
        public long MaxVolume { get => m_MaxVolume; internal set => m_MaxVolume = value; }
        public long MinVolume { get => m_MinVolume; internal set => m_MinVolume = value; }
        public DateTime MaxTime { get => m_MaxTime; internal set => m_MaxTime = value; }
        public DateTime MinTime { get => m_MinTime; internal set => m_MinTime = value; }

        public DateTime EndTime
        {
            get => m_EndTime > m_MaxTime ? m_EndTime : m_MaxTime;
            internal set => m_EndTime = value;
        }

        internal void UpdateMACD(TAData A)
        {
            if (A is null) return;
            m_MinMACD = Math.Min(m_MinMACD, A.MACD);
            m_MaxMACD = Math.Max(m_MaxMACD, A.MACD);
            m_MaxHistogramSize = Math.Max(m_MaxHistogramSize, Math.Abs(A.MACDHistogram));
        }

        internal void UpdateStats(DateTime T, float L, float H, long V, TAData A)
        {
            if (T > m_EndTime) m_EndTime = T;
            if (T < m_MinTime) m_MinTime = T;
            if (T > m_MaxTime) m_MaxTime = T;
            if (L > 0f && L < m_MinQuote) m_MinQuote = L;
            if (H > 0f && H > m_MaxQuote) m_MaxQuote = H;
            m_MinVolume = Math.Min(m_MinVolume, V);
            m_MaxVolume = Math.Max(m_MaxVolume, V);
            UpdateMACD(A);
        }
    }

}
