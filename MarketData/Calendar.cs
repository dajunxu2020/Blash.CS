using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Xml;
using Stock;
using WPSNET.Common;

namespace Blash
{
    public struct Holiday
    {
        public int      Key;
        public string   Name;
        public DateTime BegDate;
        public DateTime EndDate;
    }

    public class MarketHoliday
    {
        protected Holiday[] m_Holidays;
        public const int Sunday      = -2;
        public const int Saturday    = -1;
        public const int TradingDay  =  0;
        public const int NewYearsDay =  1;

        public MarketHoliday()
        {
            m_Holidays = new Holiday[3];
            m_Holidays[0] = new Holiday { Key = Sunday,      Name = "Sunday" };
            m_Holidays[1] = new Holiday { Key = Saturday,    Name = "Saturday" };
            m_Holidays[2] = new Holiday { Key = NewYearsDay, Name = "New Years Day" };
        }

        public Holiday FindHoliday(int hk)
        {
            for (int i = 0; i < m_Holidays.Length; i++)
                if (m_Holidays[i].Key == hk) return m_Holidays[i];
            return default;
        }

        public virtual bool InHolidayRange(int hk, DateTime d) => false;
        public virtual void LoadHolidayXML(string xmlFilePath) { }
    }

    public class MarketHolidayUSA : MarketHoliday
    {
        public const int MartinLKingDay  =  2;
        public const int PresidentsDay   =  3;
        public const int GoodFriday      =  4;
        public const int MemorialDay     =  5;
        public const int Juneteenth      =  6;
        public const int IndependenceDay =  7;
        public const int LaborDay        =  8;
        public const int ThanksgivingDay =  9;
        public const int ChristmasDay    = 10;

        public MarketHolidayUSA() : base()
        {
            Array.Resize(ref m_Holidays, 12);
            m_Holidays[3]  = new Holiday { Key = MartinLKingDay,  Name = "Martin Luthur King Day" };
            m_Holidays[4]  = new Holiday { Key = PresidentsDay,   Name = "Presidents' Day" };
            m_Holidays[5]  = new Holiday { Key = GoodFriday,      Name = "Good Friday" };
            m_Holidays[6]  = new Holiday { Key = MemorialDay,     Name = "Memorial Day" };
            m_Holidays[7]  = new Holiday { Key = Juneteenth,      Name = "Juneteenth Day" };
            m_Holidays[8]  = new Holiday { Key = IndependenceDay, Name = "Independence Day" };
            m_Holidays[9]  = new Holiday { Key = LaborDay,        Name = "Labor Day" };
            m_Holidays[10] = new Holiday { Key = ThanksgivingDay, Name = "Thanksgiving Day" };
            m_Holidays[11] = new Holiday { Key = ChristmasDay,    Name = "Christmas Day" };
        }
    }

    public class MarketHolidayPRC : MarketHoliday
    {
        public const int SpringFestival      = 3;
        public const int QingMingDay         = 4;
        public const int InternationLaborDay = 5;
        public const int DuanWuDay           = 6;
        public const int MidAutumDay         = 7;
        public const int NationalDay         = 8;

        public MarketHolidayPRC() : base()
        {
            Array.Resize(ref m_Holidays, 9);
            m_Holidays[InternationLaborDay] = new Holiday { Key = InternationLaborDay, Name = "Int'l Labor Day" };
            m_Holidays[NationalDay]         = new Holiday { Key = NationalDay,         Name = "National Day" };
        }

        public override void LoadHolidayXML(string xmlFilePath)
        {
            if (string.IsNullOrEmpty(xmlFilePath) || !File.Exists(xmlFilePath)) return;

            var xmldoc = new XmlDocument();
            xmldoc.Load(xmlFilePath);
            foreach (XmlNode node in xmldoc.SelectNodes("/HOLIDAYS/set/DAYS"))
            {
                var child = node.SelectSingleNode("NAME");
                if (child is null) continue;
                int index = _literalToKey(child.InnerText);
                if (index < 0) continue;
                m_Holidays[index].Name = child.InnerText;
                m_Holidays[index].Key  = index;
                m_Holidays[index].BegDate = DateTime.Parse(node.SelectSingleNode("FROMDATE").InnerText);
                m_Holidays[index].EndDate = DateTime.Parse(node.SelectSingleNode("TODATE").InnerText);
            }
        }

        private static int _literalToKey(string text) => text switch
        {
            "Spring Festival" => SpringFestival,
            "QingMing Day"    => QingMingDay,
            "Int'l Labor Day" => InternationLaborDay,
            "DuanWu Day"      => DuanWuDay,
            "MidAutum Day"    => MidAutumDay,
            "National Day"    => NationalDay,
            _                 => -1
        };

        public override bool InHolidayRange(int hk, DateTime d) =>
            d >= m_Holidays[hk].BegDate && d <= m_Holidays[hk].EndDate;
    }

    public class MarketDate
    {
        protected MarketHoliday m_MarketHoliday;

        public MarketDate() => m_MarketHoliday = new MarketHoliday();

        protected virtual DateTime AdjustForWeekend(DateTime d) =>
            d.DayOfWeek == DayOfWeek.Saturday ? d.AddDays(-1) :
            d.DayOfWeek == DayOfWeek.Sunday   ? d.AddDays(1)  : d;

        public bool IsTradingDay(DateTime d) => DateToHoliday(d) == MarketHoliday.TradingDay;

        public virtual DateTime HolidayToDate(int dk, int y, int m = 0, int NthWeek = 0) => dk switch
        {
            MarketHoliday.NewYearsDay => AdjustForWeekend(new DateTime(y, 1, 1)),
            MarketHoliday.Saturday    => GetNthWeekdayOfMonth(y, m, NthWeek, DayOfWeek.Saturday),
            MarketHoliday.Sunday      => GetNthWeekdayOfMonth(y, m, NthWeek, DayOfWeek.Sunday),
            _                         => throw new Exception("Invalid query")
        };

        public virtual int DateToHoliday(DateTime d)
        {
            d = d.Date;
            if (d.DayOfWeek == DayOfWeek.Saturday) return MarketHoliday.Saturday;
            if (d.DayOfWeek == DayOfWeek.Sunday)   return MarketHoliday.Sunday;
            if (HolidayToDate(MarketHoliday.NewYearsDay, d.Year) == d) return MarketHoliday.NewYearsDay;
            return MarketHoliday.TradingDay;
        }

        public void LoadHolidays(string xmlFilePath) => m_MarketHoliday.LoadHolidayXML(xmlFilePath);

        public SortedList<DateTime, Holiday> GetHolidays(DateTime begDate, DateTime endDate)
        {
            var sl = new SortedList<DateTime, Holiday>();
            for (var d = begDate; d <= endDate; d = d.AddDays(1))
            {
                int dk = DateToHoliday(d);
                if (dk != MarketHoliday.TradingDay && dk != MarketHoliday.Saturday && dk != MarketHoliday.Sunday)
                    sl.Add(d, m_MarketHoliday.FindHoliday(dk));
            }
            return sl;
        }

        public static DateTime GetNthWeekdayOfMonth(int year, int month, int nth, DayOfWeek weekday)
        {
            var lastDate = new DateTime(year, month, 1).AddMonths(1).AddDays(-1);
            int increment, indexBeg, indexEnd;

            if (nth < 0)
            {
                increment = -1;
                indexBeg  = lastDate.Day;
                indexEnd  = 1;
                nth       = -nth;
            }
            else
            {
                increment = 1;
                indexBeg  = 1;
                indexEnd  = lastDate.Day;
            }
            nth--;

            int n = 0;
            for (int i = indexBeg; increment > 0 ? i <= indexEnd : i >= indexEnd; i += increment)
            {
                var qDate = new DateTime(year, month, i);
                if (qDate.DayOfWeek == weekday)
                {
                    if (n == nth) return qDate;
                    n++;
                }
            }
            throw new Exception("Invalid query");
        }
    }

    public class MarketDateUSA : MarketDate
    {
        public MarketDateUSA() => m_MarketHoliday = new MarketHolidayUSA();

        // Good Friday is two days before Easter Sunday
        private static readonly DateTime[] _easterDays =
        {
            DateTime.Parse("2000-04-23"), DateTime.Parse("2001-04-15"), DateTime.Parse("2002-03-31"),
            DateTime.Parse("2003-04-20"), DateTime.Parse("2004-04-11"), DateTime.Parse("2005-03-27"),
            DateTime.Parse("2006-04-16"), DateTime.Parse("2007-04-08"), DateTime.Parse("2008-03-23"),
            DateTime.Parse("2009-04-12"), DateTime.Parse("2010-04-04"), DateTime.Parse("2011-04-24"),
            DateTime.Parse("2012-04-08"), DateTime.Parse("2013-03-31"), DateTime.Parse("2014-04-20"),
            DateTime.Parse("2015-04-05"), DateTime.Parse("2016-03-27"), DateTime.Parse("2017-04-16"),
            DateTime.Parse("2018-04-01"), DateTime.Parse("2019-04-21"), DateTime.Parse("2020-04-12"),
            DateTime.Parse("2021-04-04"), DateTime.Parse("2022-04-17"), DateTime.Parse("2023-04-09"),
            DateTime.Parse("2024-03-31"), DateTime.Parse("2025-04-20"), DateTime.Parse("2026-04-05"),
            DateTime.Parse("2027-03-28"), DateTime.Parse("2028-04-16"), DateTime.Parse("2029-04-01"),
            DateTime.Parse("2030-04-21")
        };

        private static DateTime _getGoodFriday(int year)
        {
            int idx = year - 2000;
            if (idx < 0 || idx >= _easterDays.Length) throw new Exception("Invalid year");
            return _easterDays[idx].AddDays(-2);
        }

        public override DateTime HolidayToDate(int dk, int y, int m = 0, int NthWeek = 0) => dk switch
        {
            MarketHolidayUSA.MartinLKingDay  => GetNthWeekdayOfMonth(y, 1,  3, DayOfWeek.Monday),
            MarketHolidayUSA.PresidentsDay   => GetNthWeekdayOfMonth(y, 2,  3, DayOfWeek.Monday),
            MarketHolidayUSA.GoodFriday      => _getGoodFriday(y),
            MarketHolidayUSA.MemorialDay     => GetNthWeekdayOfMonth(y, 5, -1, DayOfWeek.Monday),
            MarketHolidayUSA.Juneteenth      => AdjustForWeekend(new DateTime(y, 6, 19)),
            MarketHolidayUSA.IndependenceDay => AdjustForWeekend(new DateTime(y, 7,  4)),
            MarketHolidayUSA.LaborDay        => GetNthWeekdayOfMonth(y, 9,  1, DayOfWeek.Monday),
            MarketHolidayUSA.ThanksgivingDay => GetNthWeekdayOfMonth(y, 11, 4, DayOfWeek.Thursday),
            MarketHolidayUSA.ChristmasDay    => AdjustForWeekend(new DateTime(y, 12, 25)),
            _                                => base.HolidayToDate(dk, y, m, NthWeek)
        };

        public override int DateToHoliday(DateTime d)
        {
            d = d.Date;
            int dk = base.DateToHoliday(d);
            if (dk != MarketHoliday.TradingDay) return dk;
            int y = d.Year;
            if      (HolidayToDate(MarketHolidayUSA.MartinLKingDay,  y) == d) return MarketHolidayUSA.MartinLKingDay;
            else if (HolidayToDate(MarketHolidayUSA.PresidentsDay,   y) == d) return MarketHolidayUSA.PresidentsDay;
            else if (_getGoodFriday(y)                                 == d) return MarketHolidayUSA.GoodFriday;
            else if (HolidayToDate(MarketHolidayUSA.MemorialDay,     y) == d) return MarketHolidayUSA.MemorialDay;
            else if (HolidayToDate(MarketHolidayUSA.Juneteenth,      y) == d) return MarketHolidayUSA.Juneteenth;
            else if (HolidayToDate(MarketHolidayUSA.IndependenceDay, y) == d) return MarketHolidayUSA.IndependenceDay;
            else if (HolidayToDate(MarketHolidayUSA.LaborDay,        y) == d) return MarketHolidayUSA.LaborDay;
            else if (HolidayToDate(MarketHolidayUSA.ThanksgivingDay, y) == d) return MarketHolidayUSA.ThanksgivingDay;
            else if (HolidayToDate(MarketHolidayUSA.ChristmasDay,    y) == d) return MarketHolidayUSA.ChristmasDay;
            return MarketHoliday.TradingDay;
        }
    }

    public class MarketDatePRC : MarketDate
    {
        public MarketDatePRC() => m_MarketHoliday = new MarketHolidayPRC();

        public override DateTime HolidayToDate(int dk, int y, int m = 0, int NthWeek = 0) => dk switch
        {
            MarketHolidayPRC.InternationLaborDay => new DateTime(y, 5,  1),
            MarketHolidayPRC.NationalDay         => new DateTime(y, 10, 1),
            _                                    => base.HolidayToDate(dk, y, m, NthWeek)
        };

        public override int DateToHoliday(DateTime d)
        {
            d = d.Date;
            int dk = base.DateToHoliday(d);
            if (dk != MarketHoliday.TradingDay) return dk;
            int y = d.Year;
            if      (HolidayToDate(MarketHolidayPRC.InternationLaborDay, y) == d)          return MarketHolidayPRC.InternationLaborDay;
            else if (HolidayToDate(MarketHolidayPRC.NationalDay,         y) == d)          return MarketHolidayPRC.NationalDay;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.SpringFestival,      d)) return MarketHolidayPRC.SpringFestival;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.QingMingDay,         d)) return MarketHolidayPRC.QingMingDay;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.InternationLaborDay, d)) return MarketHolidayPRC.InternationLaborDay;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.DuanWuDay,           d)) return MarketHolidayPRC.DuanWuDay;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.MidAutumDay,         d)) return MarketHolidayPRC.MidAutumDay;
            else if (m_MarketHoliday.InHolidayRange(MarketHolidayPRC.NationalDay,         d)) return MarketHolidayPRC.NationalDay;
            return MarketHoliday.TradingDay;
        }
    }

    public class MarketTimeBase
    {
        public TimeSpan PreMarketOpen;
        public TimeSpan MarketOpen;
        public TimeSpan MarketClose;
        public TimeSpan AfterMarketClose;
        public TimeSpan EndOfDay;
        public TimeSpan MarketTimeDiff;
        public TimeSpan HistoryCutoffTime;
    }

    public class MarketTimeUSA : MarketTimeBase
    {
        public MarketTimeUSA()
        {
            PreMarketOpen     = new TimeSpan(8,  0, 0);
            MarketOpen        = new TimeSpan(9, 30, 0);
            MarketClose       = new TimeSpan(16, 0, 0);
            AfterMarketClose  = new TimeSpan(20, 0, 0);
            EndOfDay          = new TimeSpan(23, 59, 59);
            MarketTimeDiff    = new TimeSpan(3,  0, 0);
            HistoryCutoffTime = new TimeSpan(18, 5, 0);
        }
    }

    public class MarketTimePRC : MarketTimeBase
    {
        public MarketTimePRC()
        {
            PreMarketOpen     = new TimeSpan(9, 30, 0);
            MarketOpen        = new TimeSpan(9, 30, 0);
            MarketClose       = new TimeSpan(15, 0, 0);
            AfterMarketClose  = new TimeSpan(15, 0, 0);
            EndOfDay          = new TimeSpan(23, 59, 59);
            MarketTimeDiff    = new TimeSpan(16, 0, 0);
            HistoryCutoffTime = new TimeSpan(16, 5, 0);
        }
    }

    public class MarketCalendar
    {
        protected static readonly DateTime Base_Date = DateTime.Parse("1984-01-01");
        protected const int Base_Num = 10000;

        public TimeSpan PreMarketOpen;
        public TimeSpan MarketOpen;
        public TimeSpan MarketClose;
        public TimeSpan AfterMarketClose;
        public TimeSpan EndOfDay;
        public TimeSpan MarketTimeDiff;
        public TimeSpan HistoryCutoffTime;

        protected TimeSpan   m_DelayedQuoteStart;
        protected MarketDate m_Holiday;
        protected DateTime[] m_Date;
        protected int        m_Count;
        protected string     m_CountryCode;

        public MarketCalendar(string countryCode, MarketTimeBase mdt)
        {
            m_CountryCode    = countryCode;
            PreMarketOpen    = mdt.PreMarketOpen;
            MarketOpen       = mdt.MarketOpen;
            MarketClose      = mdt.MarketClose;
            AfterMarketClose = mdt.AfterMarketClose;
            EndOfDay         = mdt.EndOfDay;
            MarketTimeDiff   = mdt.MarketTimeDiff;
            HistoryCutoffTime = mdt.HistoryCutoffTime;
            m_DelayedQuoteStart = new TimeSpan(9, 50, 0);
        }

        public TimeSpan DelayedQuoteStartTime => m_DelayedQuoteStart;
        public DateTime MinDate               => m_Date[0];
        public DateTime MaxDate               => m_Date[m_Count - 1];

        public static short    DateToInt(DateTime d)   => (short)(d - Base_Date).Days;
        public static short    TimeToInt(DateTime t)   => (short)(t.Hour * 60 + t.Minute);
        public static DateTime IntToDate(int dateInt)  => Base_Date.Date + new TimeSpan(dateInt, 0, 0, 0);
        public static TimeSpan IntToTime(int timeInt)  => new TimeSpan(timeInt / 60, timeInt % 60, 0);

        private static string _getCountryTableName(string country) =>
            country.ToUpper() == "USA" ? "tblMarketDates" : $"tblMarketDates_{country}";

        public void LoadData()
        {
            string table = _getCountryTableName(m_CountryCode);
            var dt = MasterDB.GetDataTable($"SELECT * FROM {table} ORDER BY [date] ASC;");
            m_Count = 0;
            m_Date  = new DateTime[dt.Rows.Count];
            foreach (DataRow dr in dt.Rows)
                m_Date[m_Count++] = dr.Field<DateTime>("date");
            dt.Dispose();
        }

        public void AddDate(DateTime lastDate)
        {
            if (lastDate <= m_Date[m_Count - 1])
                throw new ArgumentException("Invalid date to add", lastDate.ToString("MM/dd/yyyy"));

            string table = _getCountryTableName(m_CountryCode);
            var cmd = (OleDbCommand)MasterDB.CreateCmd(
                $"INSERT INTO {table}([dateint],[date],[number]) VALUES(?,?,?);",
                OleDbType.SmallInt, OleDbType.Date, OleDbType.Integer);
            cmd.Parameters[0].Value = DateToInt(lastDate);
            cmd.Parameters[1].Value = lastDate;
            cmd.Parameters[2].Value = m_Count + Base_Num + 1;
            if (cmd.ExecuteNonQuery() > 0)
            {
                Array.Resize(ref m_Date, m_Count + 1);
                m_Date[m_Count++] = (DateTime)cmd.Parameters[1].Value;
            }
        }

        private short _findIndex(DateTime d)
        {
            if (d >= m_Date[m_Count - 1]) return (short)(m_Count - 1);
            if (d <= m_Date[0])           return 0;

            int l = 0, u = m_Count - 1, num = m_Count;
            int mid = (int)Math.Round(m_Count / 2d);
            while (true)
            {
                if      (d == m_Date[l])   num = l;
                else if (d == m_Date[mid]) num = mid;
                else if (d == m_Date[u])   num = u;
                else
                {
                    if      (d > m_Date[mid]) l = mid + 1;
                    else if (d < m_Date[mid]) u = mid - 1;
                    mid = (int)Math.Round((l + u) / 2d);
                    if (l >= mid && mid >= u)
                        num = u > (l > mid ? l : mid) ? u : (l > mid ? l : mid);
                }
                if (num != m_Count) return (short)num;
            }
        }

        public DateTime NumToDate(int num)
        {
            int idx = num - Base_Num - 1;
            return idx < 0            ? m_Date[0] :
                   idx > m_Count - 1  ? m_Date[m_Count - 1] :
                                        m_Date[idx];
        }

        public int GetDateNum(DateTime d, bool exactMatch = true)
        {
            short index = _findIndex(d);
            if (exactMatch && m_Date[index] != d)
                throw new Exception($"Can't find date number for {d:MM/dd/yyyy}");
            return index + Base_Num + 1;
        }

        public DateTime GetDate(DateTime refDate, short offset, bool exactMatch = true)
        {
            short index = _findIndex(refDate);
            if (exactMatch && m_Date[index] != refDate) return default;
            return m_Date[index + offset];
        }

        public DateTime[] GetDateArray(DateTime begDate, DateTime endDate)
        {
            short begIndex = _findIndex(begDate);
            short endIndex = _findIndex(endDate);
            if (begIndex < 0 || endIndex < 0 || begIndex > endIndex) return null;
            short ub = (short)(endIndex - begIndex);
            var dates = new DateTime[ub + 1];
            Array.Copy(m_Date, begIndex, dates, 0, ub + 1);
            return dates;
        }

        public DateTime GetMaxDayBefore(DateTime refDate, uint diff = 0U)
        {
            short index = _findIndex(refDate);
            if (index > 0)
            {
                if (m_Date[index] > refDate) index--;
            }
            else return m_Date[0];

            return index - diff >= 0 ? m_Date[index - diff] : default;
        }

        public DateTime GetMinDayAfter(DateTime refDate, uint diff = 0U)
        {
            short index = _findIndex(refDate);
            if (index < m_Count - 1)
            {
                if (m_Date[index] < refDate) index++;
            }
            else return m_Date[m_Count - 1];

            return index + diff <= m_Count - 1 ? m_Date[index + diff] : default;
        }

        public int GetDateSpan(DateTime begDate, DateTime endDate) =>
            _findIndex(endDate) - _findIndex(begDate) + 1;

        public bool IsTradingDay(DateTime d)
        {
            if (d < m_Date[0] || d > m_Date[m_Count - 1])
                throw new ArgumentException("Date beyond history range", $"{d:MM/dd/yyyy}");
            return d == m_Date[_findIndex(d)];
        }

        public bool IsRegularTradingHour
        {
            get
            {
                var t = MarketTime(DateTime.Now);
                var day = GetMinDayAfter(t.Date);
                return day + MarketOpen <= t && t <= day + MarketClose;
            }
        }

        public bool IsTradingHour
        {
            get
            {
                var t = MarketTime(DateTime.Now);
                var day = GetMinDayAfter(t.Date);
                return day + PreMarketOpen <= t && t <= day + AfterMarketClose;
            }
        }

        public bool IsPreMarketTime
        {
            get
            {
                var t = MarketTime(DateTime.Now);
                var day = GetMinDayAfter(t.Date);
                return day + PreMarketOpen <= t && t < day + MarketOpen;
            }
        }

        public bool IsAfterMarketTime
        {
            get
            {
                var t = MarketTime(DateTime.Now);
                var day = GetMinDayAfter(t.Date);
                return day + MarketClose < t && t <= day + AfterMarketClose;
            }
        }

        public DateTime MarketTime(DateTime t = default) =>
            (t == default ? DateTime.Now : t) + MarketTimeDiff;

        public DateTime GetOpenTime(bool useRTH)
        {
            var mt  = MarketTime();
            if (!IsTradingDay(mt.Date)) return default;
            var tod = mt.TimeOfDay;
            if (tod < PreMarketOpen)   return default;
            if (tod < MarketOpen)      return useRTH ? default : mt.Date + PreMarketOpen;
            if (tod < MarketClose)     return mt.Date + MarketOpen;
            if (tod < AfterMarketClose) return useRTH ? default : mt.Date + MarketOpen;
            return mt;
        }

        public DateTime MaxHistoryDate()
        {
            var mt = MarketTime();
            return mt < mt.Date + HistoryCutoffTime
                ? GetMaxDayBefore(mt.AddDays(-1))
                : GetMaxDayBefore(mt);
        }
    }
}
