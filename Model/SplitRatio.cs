using System;
using System.Data;
using System.Diagnostics;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public class SplitRatio : IDisposable
    {
        private struct RatioEntry
        {
            public DateTime BegDate;
            public DateTime EndDate;
            public float    Ratio;
        }

        private string     m_Name;
        private RatioEntry[] m_Ratios;   // ordered by BegDate ascending
        private int        m_RatioCount;
        private int        m_BegIndex;
        private int        m_EndIndex;
        private float      m_FixedRatio;

        public SplitRatio() => m_FixedRatio = -1f;

        // Returns 0 on success; m_FixedRatio==1 means no splits exist
        public int Init(string symbol)
        {
            m_Name = symbol;
            var sql = $"SELECT tblSplits.*, [tblMarketDates.date], number FROM tblSplits " +
                      $"INNER JOIN tblMarketDates ON tblSplits.dateint=tblMarketDates.dateint " +
                      $"WHERE stock={symbol.Quote1()} ORDER BY tblSplits.dateint DESC;";
            var dt = MasterDB.GetDataTable(sql);

            m_RatioCount = dt.Rows.Count;
            if (m_RatioCount == 0)
            {
                m_FixedRatio = 1f;
                return 0;
            }

            m_RatioCount++;
            m_Ratios = new RatioEntry[m_RatioCount];

            long topInt = 1L;
            long botInt = 1L;

            m_Ratios[m_RatioCount - 1].EndDate = DateTime.MaxValue;
            m_Ratios[m_RatioCount - 1].Ratio   = 1f;
            m_Ratios[0].BegDate                = MBlash.Calendar.MinDate;

            int r = 0;
            for (int i = m_RatioCount - 1; i >= 1; i--)
            {
                var dr = dt.Rows[r];
                topInt *= dr.Value<long>("oldint", 1L);
                botInt *= dr.Value<long>("newint", 1L);
                m_Ratios[i].BegDate     = dr.Value<DateTime>("date", default);
                m_Ratios[i - 1].EndDate = MBlash.Calendar.NumToDate(dr.GetInt("number") - 1);
                m_Ratios[i - 1].Ratio   = (float)(topInt / (double)botInt);
                r++;
            }

            m_FixedRatio = 0f;
            return 0;
        }

        // Must call after Init(). Returns true when the entire range is in the latest (no-split) bucket.
        public bool SetDateRange(DateTime begDate, DateTime endDate)
        {
            _checkInit();

            m_BegIndex   = -1;
            m_EndIndex   = -1;
            m_FixedRatio = 0f;

            if (m_RatioCount == 0)
            {
                m_FixedRatio = 1f;
                return true;
            }

            for (int i = 0; i < m_RatioCount; i++)
            {
                if (begDate >= m_Ratios[i].BegDate && begDate <= m_Ratios[i].EndDate) m_BegIndex = i;
                if (endDate >= m_Ratios[i].BegDate && endDate <= m_Ratios[i].EndDate) m_EndIndex = i;
            }

            if (m_BegIndex < 0 || m_EndIndex < 0)
                throw new Exception("CSplitRatio: Quote is beyond split table");

            if (m_BegIndex == m_EndIndex)
                m_FixedRatio = m_Ratios[m_BegIndex].Ratio;

            return m_BegIndex == m_RatioCount - 1;
        }

        public float FixedRatio()
        {
            _checkInit();
            return m_FixedRatio;
        }

        public float Ratio(DateTime t)
        {
            Debug.Assert(m_RatioCount > 0);
            for (int i = m_BegIndex; i <= m_EndIndex; i++)
            {
                if (t >= m_Ratios[i].BegDate && t <= m_Ratios[i].EndDate)
                    return m_Ratios[i].Ratio;
            }
            throw new Exception("CSplitRatio: Quote is beyond split table");
        }

        private void _checkInit()
        {
            if (m_FixedRatio < 0f)
                throw new Exception("CSplitRatio: Split table is not initialized yet");
        }

        public void Dispose() => GC.SuppressFinalize(this);
    }
}
