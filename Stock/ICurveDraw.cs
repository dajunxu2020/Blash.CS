
namespace Stock
{
    interface ICurveDraw
    {
        bool CalcY(int Index);
        float GetY(int Index);
        short NumLines { get; }
        void SetQuotes(ref QuoteSeries Quotes);
    }
}