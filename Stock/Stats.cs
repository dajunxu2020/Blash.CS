 
namespace Stock
{
    public class Stats
    {

        public const short STAT_ALL = 0;
        public const short STAT_EXP = 1;
        public const short STAT_STD = 2;

        private const short MAX_VAR = 32;

        private float[,] m_Data;
        private short m_NumVars;
        private int m_Count;
        private int m_AllocRows;

        public short NumVars
        {
            get
            {
                short NumVarsRet = default;
                NumVarsRet = m_NumVars;
                return NumVarsRet;
            }
            set
            {
                if (value > MAX_VAR)
                {
                    throw new Exception("Can only support " + MAX_VAR + " variables");
                }
                m_NumVars = value;
                m_Data = new float[(m_NumVars + 1), 1];
            }
        }

        public int Count
        {
            get
            {
                int CountRet = default;
                CountRet = m_Count;
                return CountRet;
            }
        }

        public float get_Mean(short Index)
        {
            float MeanRet = default;
            _testData();
            MeanRet = get_Sum(Index) / m_Count;
            return MeanRet;
        }

        public float get_StdDev(short Index)
        {
            float StdDevRet = default;
            _testData();
            float SquaredSum = default, MeanX;
            int N;
            if (m_Count == 1)
            {
                StdDevRet = 0f;
            }
            else
            {
                var loopTo = m_Count - 1;
                for (N = 0; N <= loopTo; N++)
                    SquaredSum = SquaredSum + m_Data[Index, N] * m_Data[Index, N];
                MeanX = get_Mean(Index);
                StdDevRet = (SquaredSum - m_Count * MeanX * MeanX) / (m_Count - 1);
                StdDevRet = (float)Math.Sqrt((double)StdDevRet);
            }

            return StdDevRet;
        }

        public float get_Sum(short Index)
        {
            float SumRet = default;
            _testData();
            int N;
            var loopTo = m_Count - 1;
            for (N = 0; N <= loopTo; N++)
                SumRet = SumRet + m_Data[Index, N];
            return SumRet;
        }

        public float get_Max(short Index)
        {
            float MaxRet = default;
            _testData();
            int N;
            MaxRet = float.MinValue;
            var loopTo = m_Count - 1;
            for (N = 0; N <= loopTo; N++)
            {
                if (m_Data[Index, N] > MaxRet)
                {
                    MaxRet = m_Data[Index, N];
                }
            }

            return MaxRet;
        }

        public float get_Min(short Index)
        {
            float MinRet = default;
            _testData();
            int N;
            MinRet = float.MaxValue;
            var loopTo = m_Count - 1;
            for (N = 0; N <= loopTo; N++)
            {
                if (m_Data[Index, N] < MinRet)
                {
                    MinRet = m_Data[Index, N];
                }
            }

            return MinRet;
        }

        private void _allocateRows()
        {
            const short ALLOC_SIZE = 256;
            if (m_Count >= m_AllocRows)
            {
                m_AllocRows = m_AllocRows + ALLOC_SIZE;
                var oldM_Data = m_Data;
                m_Data = new float[(m_NumVars + 1), m_AllocRows + 1];
                if (oldM_Data is not null)
                    for (var i = 0; i <= oldM_Data.Length / oldM_Data.GetLength(1) - 1; ++i)
                        Array.Copy(oldM_Data, i * oldM_Data.GetLength(1), m_Data, i * m_Data.GetLength(1), Math.Min(oldM_Data.GetLength(1), m_Data.GetLength(1)));
            }
        }

        public void AddData(params object[] Data)
        {

            int Ub = Data.Length;
            if (Ub > m_NumVars)
            {
                Ub = m_NumVars;
            }
            _allocateRows();
            for (int V = 0; V < Ub; V++)
                m_Data[V, m_Count] = (float) Data[V];
            m_Count = m_Count + 1;
        }

        private void _testData()
        {
            if (m_Count == 0)
            {
                throw new Exception("Stats: No data");
            }
        }

        public void Normalize()
        {
            float VarStdDev, VarMean;
            short V;
            int N;
            var loopTo = (short)(m_NumVars - 1);
            for (V = 0; V <= loopTo; V++)
            {
                VarStdDev = get_StdDev(V);
                VarMean = get_Mean(V);
                var loopTo1 = m_Count - 1;
                for (N = 0; N <= loopTo1; N++)
                    m_Data[V, N] = (m_Data[V, N] - VarMean) / VarStdDev;
            }
        }

        public float GetData(short V, int N)
        {
            float GetDataRet = default;
            if (V > m_NumVars - 1 | V < 0 | N < 0 | N > m_Count - 1)
            {
                throw new Exception("Invalid data request");
            }
            GetDataRet = m_Data[V, N];
            return GetDataRet;
        }
    }
}