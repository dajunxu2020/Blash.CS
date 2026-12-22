using System.Collections;

namespace Stock
{
    public struct TimeSale
    {
        public DateTime time;
        public float price;
        public int volume;
    }

    public class TimeSales : IComparer
    {

        private int m_AllocSize;
        private int m_Count;
        private TimeSale[] m_TimeSales;

        private const int Allocation = 50;

        public TimeSales(int Capacity)
        {
            m_TimeSales = new TimeSale[Capacity];
            m_AllocSize = Capacity;
        }

        public int Length
        {
            get
            {
                return m_Count;
            }
        }

        public TimeSale this[int index]
        {
            get
            {
                return m_TimeSales[index];
            }
        }

        public void Add(DateTime t, float p, int v)
        {
            if (m_Count == m_AllocSize)
            {
                m_AllocSize += Allocation;
                Array.Resize(ref m_TimeSales, m_AllocSize);
            }
            m_TimeSales[m_Count].time = t;
            m_TimeSales[m_Count].price = p;
            m_TimeSales[m_Count].volume = v;
            m_Count += 1;
        }

        public void Sort()
        {
            Compact();
            Array.Sort(m_TimeSales, this);
        }

        protected void Compact()
        {
            if (m_Count > 0)
            {
                Array.Resize(ref m_TimeSales, m_Count);
                m_AllocSize = m_Count;
            }
        }

        protected int Compare(object x, object y)
        {
            var ts = ((TimeSale)x).time - ((TimeSale)y).time;
            return (int)Math.Round(ts.TotalSeconds);
        }

        int IComparer.Compare(object x, object y) => Compare(x, y);

    }
}