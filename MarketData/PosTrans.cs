using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public class PosTrans
    {
        private class TransItem
        {
            public float Price;
            public float Shares;
            public float SharesRunTotal;
            public float SharesHeld;
        }

        private static readonly TimeSpan EndOfDay = new TimeSpan(23, 59, 59);

        private SortedList<DateTime, TransItem> m_Items = new SortedList<DateTime, TransItem>();

        public void LoadPrices(QuoteSeries qs)
        {
            foreach (SingleQuote q in qs)
            {
                m_Items.Add(q.T.Date.Add(EndOfDay), new TransItem
                {
                    Price  = q.W,
                    Shares = 0f,
                    SharesRunTotal = 0f
                });
            }
        }

        public void AddTrans(DateTime dt, float price, float shares)
        {
            while (m_Items.ContainsKey(dt))
                dt = dt.AddSeconds(1d);

            m_Items.Add(dt, new TransItem { Price = price, Shares = shares });

            float currentTotal = 0f;
            foreach (var kvp in m_Items)
            {
                if (kvp.Key > dt)
                    kvp.Value.SharesRunTotal += shares;
                else if (kvp.Key == dt)
                    kvp.Value.SharesRunTotal = currentTotal;
                else
                    currentTotal += kvp.Value.Shares;
            }
        }

        public void DumpList()
        {
            foreach (var kvp in m_Items)
                Console.WriteLine($"{kvp.Key.ISO8601Ext()} {kvp.Value.Price:0.00} {kvp.Value.Shares:0.0000} {kvp.Value.SharesRunTotal:0} {kvp.Value.SharesHeld:0.0000}");
        }

        public float CalcUsage(DateTime begDate, DateTime endDate)
        {
            begDate = begDate.Date;
            endDate = endDate.Date.Add(EndOfDay);

            if (!m_Items.ContainsKey(begDate))
            {
                var refItem = m_Items.Values[m_Items.IndexOfKey(m_Items.Keys.First(k => k > begDate))];
                m_Items.Add(begDate, new TransItem
                {
                    Shares         = 0f,
                    Price          = refItem.Price,
                    SharesRunTotal = refItem.SharesRunTotal
                });
            }

            if (!m_Items.ContainsKey(endDate))
            {
                var refItem = m_Items.Values[m_Items.IndexOfKey(m_Items.Keys.Last(k => k < endDate))];
                m_Items.Add(endDate, new TransItem
                {
                    Shares         = 0f,
                    Price          = refItem.Price,
                    SharesRunTotal = refItem.SharesRunTotal
                });
            }

            float sum     = 0f;
            var lastDate  = begDate;
            foreach (var kvp in m_Items)
            {
                if (kvp.Key.Date < begDate || kvp.Key.Date > endDate) continue;
                sum      = (float)(sum + (kvp.Key - lastDate).TotalMinutes * kvp.Value.SharesRunTotal * kvp.Value.Price);
                lastDate = kvp.Key;
            }
            return (float)(sum / ((endDate - begDate).TotalMinutes + 24d));
        }

        private DateTime _validateHeldShares(float shares)
        {
            foreach (var kvp in m_Items)
            {
                var item = kvp.Value;
                if (item.SharesHeld <= 0f) continue;

                float numShares = item.SharesHeld + shares;
                if (numShares > 0f)
                {
                    item.SharesHeld = numShares;
                    return kvp.Key;
                }
                item.SharesHeld = 0f;
                return _validateHeldShares(numShares);
            }
            return default;
        }

        public float GetHeldShares(ref DateTime firstHeldDate)
        {
            float shares  = 0f;
            firstHeldDate = DateTime.MinValue;

            foreach (var kvp in m_Items)
            {
                var item = kvp.Value;
                if (item.Shares < 0f)
                {
                    firstHeldDate = _validateHeldShares(item.Shares);
                }
                else
                {
                    if (firstHeldDate == DateTime.MinValue)
                        firstHeldDate = kvp.Key;
                    item.SharesHeld = item.Shares;
                }
                shares += item.Shares;
            }

            return shares >= 0.01f ? m_Items[firstHeldDate].SharesHeld : 0f;
        }

        private DateTime _matchShares(ref int shares, ref int matchedShares)
        {
            if (shares >= 0) throw new Exception("_matchShares: shares must be negative");

            foreach (var kvp in m_Items)
            {
                var item = kvp.Value;
                if (item.SharesHeld <= 0f) continue;

                matchedShares = -shares;
                shares        = (int)Math.Round(item.SharesHeld + shares);
                if (shares > 0)
                    item.SharesHeld = shares;
                else
                {
                    matchedShares   = (int)Math.Round(item.SharesHeld);
                    item.SharesHeld = 0f;
                }
                return kvp.Key;
            }
            return DateTime.MinValue;
        }

        public string GetTXF(string symbol, string company)
        {
            company = company.ToUpper()
                             .Replace("*", "")
                             .Replace(".", "")
                             .Replace(",", "")
                             .Replace("/", "");

            foreach (var kvp in m_Items)
                kvp.Value.SharesHeld = kvp.Value.Shares > 0f ? kvp.Value.Shares : 0f;

            var sb            = new StringBuilder();
            int matchedShares = 0;

            foreach (var kvp in m_Items)
            {
                var item   = kvp.Value;
                var currDt = kvp.Key;
                int shares = (int)Math.Round(item.Shares);
                bool done  = false;

                while (shares < 0)
                {
                    var matchDate = _matchShares(ref shares, ref matchedShares);
                    if (matchDate == DateTime.MinValue) { done = true; break; }

                    bool longTerm = Math.Abs((matchDate - currDt).TotalDays) > 365d;
                    sb.AppendLine("TD");
                    sb.AppendLine(longTerm ? "N323" : "N321");
                    sb.AppendLine("C1");
                    sb.AppendLine("L1");
                    sb.AppendLine($"P{matchedShares} {company} ({symbol})");

                    DateTime buyDt  = currDt < matchDate ? currDt    : matchDate;
                    DateTime sellDt = currDt < matchDate ? matchDate  : currDt;
                    sb.AppendLine($"D{buyDt:MM/dd/yyyy}");
                    sb.AppendLine($"D{sellDt:MM/dd/yyyy}");

                    var buyItem  = m_Items[buyDt];
                    var sellItem = m_Items[sellDt];
                    sb.AppendLine($"${MTools.FmtQuote((decimal)(buyItem.Price  * matchedShares))}");
                    sb.AppendLine($"${MTools.FmtQuote((decimal)(sellItem.Price * matchedShares))}");
                    sb.AppendLine("^");
                }

                if (done) break;
            }

            return sb.ToString();
        }
    }
}
