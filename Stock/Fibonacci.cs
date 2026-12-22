namespace Stock
{
    public enum FibLevel
    {
        F10 = 10,
        F08 = 8,
        F07 = 7,
        F06 = 6,
        F05 = 5,
        F03 = 3,
        F02 = 2,
        F01 = 1,
        F00 = 0,
        NULL = -1
    }

    public class Fibonacci
    {
        private static readonly int[]      LEVEL_MAP   = [0, 1, 2, 3, -1, 4, 5, 6, 7, -1, 8];
        public  static readonly float[]    Levels      = [0.0f, 0.146f, 0.236f, 0.382f, 0.5f, 0.618f, 0.764f, 0.854f, 1f];
        public  static readonly FibLevel[] LevelEnums  = [FibLevel.F00, FibLevel.F01, FibLevel.F02, FibLevel.F03,
                                                          FibLevel.F05, FibLevel.F06, FibLevel.F07, FibLevel.F08, FibLevel.F10];

        public static float[] GetLevels() =>
            [Level(FibLevel.F00), Level(FibLevel.F02), Level(FibLevel.F03),
             Level(FibLevel.F05), Level(FibLevel.F06), Level(FibLevel.F07), Level(FibLevel.F10)];

        public static float[] GetSimpleLevels() =>
            [Level(FibLevel.F00), Level(FibLevel.F03), Level(FibLevel.F05), Level(FibLevel.F06), Level(FibLevel.F10)];

        public static float Level(FibLevel f) => Levels[LEVEL_MAP[(int)f]];

        public static int BandWidth(FibLevel Level1, FibLevel Level2) =>
            Math.Abs((int)Level1 - (int)Level2);

        public static FibLevel FloorLevel(float level) => level switch
        {
            >= 1f     => FibLevel.F10,
            >= 0.854f => FibLevel.F08,
            >= 0.764f => FibLevel.F07,
            >= 0.618f => FibLevel.F06,
            >= 0.5f   => FibLevel.F05,
            >= 0.382f => FibLevel.F03,
            >= 0.236f => FibLevel.F02,
            >= 0.146f => FibLevel.F01,
            _         => FibLevel.F00
        };

        public static FibLevel CellLevel(float level) => level switch
        {
            <= 0f     => FibLevel.F00,
            <= 0.146f => FibLevel.F01,
            <= 0.236f => FibLevel.F02,
            <= 0.382f => FibLevel.F03,
            <= 0.5f   => FibLevel.F05,
            <= 0.618f => FibLevel.F06,
            <= 0.764f => FibLevel.F07,
            <= 0.854f => FibLevel.F08,
            _         => FibLevel.F10
        };

        public static FibLevel HitLevel(float level, float accuracy = 0.02f)
        {
            var hl = FloorLevel(level + accuracy);
            var cl = CellLevel(level - accuracy);
            return hl == cl ? hl : FibLevel.NULL;
        }

        public static float GetValueAtLevel(FibLevel fib, float Lb, float Ub) =>
            Lb + Level(fib) * (Ub - Lb);

        public static float GetPercentile(float Value, float Lb, float Ub) =>
            (Value - Lb) / (Ub - Lb);

        public static float[] GetValues(float Lb, float Ub)
        {
            var vals = new float[9];
            for (int i = 0; i < vals.Length; i++)
                vals[i] = Lb + Levels[i] * (Ub - Lb);
            return vals;
        }

        public static float GoldenCombine(float MajorValue, float MinorValue) =>
            MajorValue * 0.618f + MinorValue * 0.382f;
    }

    public class FibonacciLines
    {
        private Point m_point1;
        private Point m_point2;

        private float m_value1;
        private float m_value2;

        private int m_index1;
        private int m_index2;

        private float[] m_Levels = Fibonacci.GetLevels();

        private bool m_visible;

        private Rectangle m_Rectangle;

        private string m_LabelFormat = "{0:0.0%}: {1:$0.00}";

        public bool Visible
        {
            get => m_visible;
            set { _clearPoints(); m_visible = value; }
        }

        public string LabelFormat
        {
            get => m_LabelFormat;
            set => m_LabelFormat = value;
        }

        public void SetRectangle(Rectangle rect)
        {
            _clearPoints();
            m_Rectangle = rect;
        }

        public void SetLevels(FibLevel lb, FibLevel ub) => m_Levels = Fibonacci.GetLevels();

        public void SetBegPoint(float X, float Y, float value, int index)
        {
            var pt = new Point((int)Math.Round(X), (int)Math.Round(Y));
            if (m_point1 == default || m_point2 == default)
            {
                SetBegPoint(pt, value, index);
            }
            else
            {
                float dt1 = (m_point1.X - X) * (m_point1.X - X) + (m_point1.Y - Y) * (m_point1.Y - Y);
                float dt2 = (m_point2.X - X) * (m_point2.X - X) + (m_point2.Y - Y) * (m_point2.Y - Y);
                if (dt1 < dt2)
                {
                    SwapPoints();
                    SetEndPoint(X, Y, value, index);
                }
                else
                {
                    SetBegPoint(pt, value, index);
                }
            }
        }

        public void SetBegPoint(Point pt, float value, int index)
        {
            m_point1 = pt;
            m_value1 = value;
            m_index1 = index;
        }

        public void SetEndPoint(float X, float Y, float value, int index) =>
            SetEndPoint(new Point((int)Math.Round(X), (int)Math.Round(Y)), value, index);

        public void SetEndPoint(Point pt, float value, int index)
        {
            m_point2 = pt;
            m_value2 = value;
            m_index2 = index;
        }

        private void _clearPoints()
        {
            m_point1 = default;
            m_point2 = default;
        }

        public void SwapPoints()
        {
            (m_point1, m_point2) = (m_point2, m_point1);
            (m_value1, m_value2) = (m_value2, m_value1);
        }

        public bool GetPoints(ref Point Pt1, ref Point Pt2)
        {
            if (m_point2 == default) return false;
            Pt1 = m_point1;
            Pt2 = m_point2;
            return true;
        }

        public void Draw(Graphics g)
        {
            if (!m_visible || m_point1 == default || m_point2 == default)
                return;

            Point loPoint, hiPoint;
            float loValue, hiValue;

            if (m_value1 < m_value2)
            {
                loValue = m_value1; loPoint = m_point1;
                hiValue = m_value2; hiPoint = m_point2;
            }
            else
            {
                loValue = m_value2; loPoint = m_point2;
                hiValue = m_value1; hiPoint = m_point1;
            }

            const string FontName = "Arial";
            const float  FontSize = 8f;
            const int    PointSize = 2;

            using var fnt = new Font(FontName, FontSize, FontStyle.Regular);

            for (int i = 0; i < m_Levels.Length; i++)
            {
                float level = m_Levels[i];
                float val   = loValue + level * (hiValue - loValue);
                int   lineY = (int)Math.Round(loPoint.Y + level * (hiPoint.Y - loPoint.Y));

                var pt1 = new Point(m_Rectangle.X, lineY);
                var pt2 = new Point(m_Rectangle.X + m_Rectangle.Width, lineY);
                g.DrawLine(Pens.Gold, pt1, pt2);

                string labelText = string.Format(m_LabelFormat, level, val);
                Size   labelSize = TextRenderer.MeasureText(labelText, fnt);
                float  labelX    = m_Rectangle.X + m_Rectangle.Width / 2f - labelSize.Width / 2f;
                float  labelY    = lineY - labelSize.Height / 2f;
                g.DrawString(labelText, fnt, Brushes.Red, labelX, labelY);

                if (i == 0)
                {
                    string barsText = $"Bars: {Math.Abs(m_index1 - m_index2) + 1}";
                    Size   barsSize = TextRenderer.MeasureText(barsText, fnt);
                    g.DrawString(barsText, fnt, Brushes.DarkBlue,
                        m_Rectangle.X + m_Rectangle.Width / 2f - barsSize.Width / 2f,
                        lineY + barsSize.Height);
                }
            }

            g.DrawLine(Pens.Crimson, loPoint, hiPoint);
            g.DrawRectangle(Pens.DarkViolet, new Rectangle(loPoint, new Size(PointSize, PointSize)));
            g.DrawRectangle(Pens.DarkViolet, new Rectangle(hiPoint, new Size(PointSize, PointSize)));
        }
    }
}
