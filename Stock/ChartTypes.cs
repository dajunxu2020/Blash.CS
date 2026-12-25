using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  Stock
{
    #region Chart Constants

    public enum TimeMode
    {
        Tick = 0,
        Intraday = 1,
        Day = 2
    }

    public enum TimeFrame
    {
        Tick = 0,
        Min1 = -1,
        Min2 = -2,
        Min5 = -5,
        Min10 = -10,
        Min15 = -15,
        Min20 = -20,
        Min30 = -30,
        Hour = -60,
        Hour2 = -61,
        Hour4 = -62,
        Day = -64,
        Week = -128,
        Month = -132,
        Quarter = -136,
        Minutes = -150,
        Days = -152,
        Nil = -255
    }

    public readonly struct TimeFrameValue
    {
        private readonly int _value;
        private TimeFrameValue(int v) => _value = v;

        public static implicit operator TimeFrameValue(int v) => new(v);
        public static implicit operator TimeFrameValue(TimeFrame v) => new((int)v);
        public static implicit operator int(TimeFrameValue v) => v._value;
        public static implicit operator TimeFrame(TimeFrameValue v) => (TimeFrame)v._value;

        public override string ToString() => _value.ToString();
    }

    public enum LevelLabel
    {
        Bands = -8,
        Level4 = -4,
        Level2 = -2,
        Level1 = -1,
        PriceGrid = 0,
        PriceLevels = 1
    }

    public enum QuoteStyle
    {
        Cross = 0,
        Line = 1,
        Bar = 2,
        CandleStick = 3
    }

    public enum ShadingMethod
    {
        None = 0,
        Increasing = 1,
        Decreasing = 2
    }

    #endregion

    #region Event Arguments

    public class BackfillEventArgs : EventArgs { }

    public class HitLevelEventArgs : EventArgs
    {
        internal HitLevelEventArgs(int price, int index, QuoteSeries quotes, System.Collections.SortedList sl)
        {
            Index = index;
            Quotes = quotes;
            PriceLevel = sl;
        }

        public int Index { get; }
        public float Price { get; }
        public QuoteSeries Quotes { get; }
        public System.Collections.SortedList PriceLevel { get; }
    }

    #endregion

    public static class TimeFrameValueExtensions
    {
        public static bool IsIntraday(this TimeFrameValue tfv) =>
            ((TimeFrame)tfv) switch
            {
                TimeFrame.Day or TimeFrame.Week or TimeFrame.Month or TimeFrame.Quarter => false,
                TimeFrame.Nil => throw new Exception("Invalid TimeFrame"),
                _ when (int)tfv > 0 => false,
                _ => true
            };
    }

}
