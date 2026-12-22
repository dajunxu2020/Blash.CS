namespace Stock
{
    public class DrawBB : ICurveDraw
    {
        private const short NUM_LINES = 3;

        private TechAnalyzer m_TA;
        private int m_Bars;
        private float[] m_Results = new float[3];
        private QuoteSeries m_Quotes;

        public void SetTA(TechAnalyzer TA) => m_TA = TA;

        public int Bars { set => m_Bars = value; }

        short ICurveDraw.NumLines => NUM_LINES;

        bool ICurveDraw.CalcY(int Index)
        {
            var xdata = m_Quotes[Index].A;
            if (xdata is null) return false;
            m_Results[0] = xdata.BbLB;
            m_Results[1] = xdata.BBMean;
            m_Results[2] = xdata.BbUB;
            return true;
        }

        float ICurveDraw.GetY(int Index) => m_Results[Index];

        void ICurveDraw.SetQuotes(ref QuoteSeries Quotes) => m_Quotes = Quotes;

        public DrawBB()
        {
            m_Bars = 20;
        }
    }
}
