using System.Diagnostics;

namespace Stock
{
    internal class DeltaRuler
    {
        private Point m_point1;
        private Point m_point2;

        private float m_value1;
        private float m_value2;

        private const float TargetPercent = 0.15f;
        private float m_Leverage = 1f;

        private bool m_visible = true;

        private Rectangle m_Rectangle;
        private float m_MaxPrice;
        private float m_MinPrice;
        private float m_Coeff;

        private const string FontName = "Arial";
        private const float FontSize = 8f;

        private MarkPoint[] m_MarkPoints;

        private class MarkPoint
        {
            public string Label;
            public float Percent;

            private static string _formatLabel(int percent, int order) =>
                $"{(percent > 0 ? "+" : "")}{percent}% *{order}";

            public static MarkPoint[] Create(int order, float leverage)
            {
                if (order == 0)
                    return [new MarkPoint { Percent = 1f, Label = "0%" }];

                var marks = new MarkPoint[4];
                for (int i = 0; i < marks.Length; i++) marks[i] = new MarkPoint();

                float base_ = 1f;

                if (order < 0)
                {
                    order = -order;
                    float factor = 1f - 0.15f * leverage;
                    for (int i = 1; i < order; i++) base_ *= factor;
                    marks[0].Percent = base_ * factor;
                    marks[0].Label   = _formatLabel(-15, order);
                    marks[1].Percent = base_ * (1f - 0.1f * leverage);
                    marks[1].Label   = _formatLabel(-10, order);
                    marks[2].Percent = base_ * (1f - 0.08f * leverage);
                    marks[2].Label   = _formatLabel(-8, order);
                    marks[3].Percent = base_ * (1f - 0.07f * leverage);
                    marks[3].Label   = _formatLabel(-7, order);
                }
                else
                {
                    float factor = 1f + 0.15f * leverage;
                    for (int i = 1; i < order; i++) base_ *= factor;
                    marks[0].Percent = base_ * (1f + 0.07f * leverage);
                    marks[0].Label   = _formatLabel(7, order);
                    marks[1].Percent = base_ * (1f + 0.08f * leverage);
                    marks[1].Label   = _formatLabel(8, order);
                    marks[2].Percent = base_ * (1f + 0.1f * leverage);
                    marks[3].Label   = _formatLabel(10, order);
                    marks[3].Percent = base_ * factor;
                    marks[3].Label   = _formatLabel(15, order);
                }

                return marks;
            }
        }

        private void _clearPoints()
        {
            m_point1 = default;
            m_point2 = default;
        }

        public float Leverage
        {
            get => m_Leverage;
            set => m_Leverage = value;
        }

        public bool Visible
        {
            get => m_visible;
            set { _clearPoints(); m_visible = value; }
        }

        public void SetRectangle(Rectangle rect)
        {
            _clearPoints();
            m_Rectangle = rect;
        }

        public void SetPriceRange(float MinPrice, float MaxPrice)
        {
            Debug.Assert(m_Rectangle.Height > 0);
            m_MinPrice = MinPrice;
            m_MaxPrice = MaxPrice;
            m_Coeff = (MaxPrice - MinPrice) / m_Rectangle.Height;
        }

        public void SetBegPoint(Point Pt, float Val)
        {
            m_point1 = Pt;
            m_value1 = Val;
        }

        public void SetEndPoint(Point Pt, float Val)
        {
            m_point2 = Pt;
            m_value2 = Val;
        }

        public void Draw(Graphics g)
        {
            if (!m_visible || m_point1 == default || m_point2 == default ||
                m_point2.X <= m_point1.X || m_point2.Y == m_point1.Y)
                return;

            if (m_value2 <= 0f)
                return;

            using var fnt = new Font(FontName, FontSize, FontStyle.Regular);

            const float Offset   = 10f;
            const float MarkSize = 5f;

            g.DrawLine(Pens.DarkOrange, m_point2.X, m_Rectangle.Top, m_point2.X, m_Rectangle.Bottom);

            float lastY = m_Rectangle.Bottom;

            foreach (var mark in m_MarkPoints)
            {
                float V = mark.Percent * m_value1;
                float P = mark.Percent;

                float Y = m_value1 == m_value2
                    ? m_point1.Y
                    : (V - m_value1) * (m_point2.Y - m_point1.Y) / (m_value2 - m_value1) + m_point1.Y;

                if (Y > m_Rectangle.Top && Y < m_Rectangle.Bottom && V != m_value2)
                {
                    string labelText = $"{mark.Label}: {V:$0.00}({P - 1f:0.0%})";
                    Size labelSize   = TextRenderer.MeasureText(labelText, fnt);

                    if (lastY - Y < labelSize.Height)
                        Y -= labelSize.Height;

                    float X = m_point2.X - labelSize.Width - Offset;
                    float labelY = Y - labelSize.Height / 2f;

                    g.FillRectangle(Brushes.White, new RectangleF(X, labelY, labelSize.Width, labelSize.Height));
                    g.DrawString(labelText, fnt, Brushes.Red, X, labelY);
                    g.DrawLine(Pens.Tomato, m_point2.X - MarkSize, Y, m_point2.X + MarkSize, Y);
                    lastY = Y;
                }
            }

            _drawLabel(g, m_point1, $"{m_value1:0.00}", Offset, true, fnt);
            _drawLabel(g, m_point2, $"${m_value2:0.00}\n({m_value2 / m_value1 - 1f:0.0%})", Offset, false, fnt);

            g.DrawLine(Pens.DarkViolet, m_point1, m_point2);
            _drawEndPoint(g, m_point1);
            _drawEndPoint(g, m_point2);
        }

        private void _drawLabel(Graphics g, Point Pt, string labelText, float Offset, bool LeftSide, Font fnt)
        {
            Size labelSize = TextRenderer.MeasureText(labelText, fnt);
            float X = LeftSide ? Pt.X - Offset - labelSize.Width : Pt.X + Offset;
            float labelY = Pt.Y - labelSize.Height / 2f;
            g.FillRectangle(Brushes.White, new RectangleF(X, labelY, labelSize.Width, labelSize.Height));
            g.DrawString(labelText, fnt, Brushes.Red, X, labelY);
        }

        private void _drawEndPoint(Graphics g, Point Pt)
        {
            const float R = 3f;
            var rect = new Rectangle((int)Math.Round(Pt.X - R), (int)Math.Round(Pt.Y - R),
                                     (int)Math.Round(2f * R), (int)Math.Round(2f * R));
            g.DrawEllipse(Pens.DarkViolet, rect);
            g.FillEllipse(Brushes.Yellow, rect);
        }

        private void _InitializeMarks()
        {
            var list = new List<MarkPoint>();
            for (int order = -5; order <= 5; order++)
                list.AddRange(MarkPoint.Create(order, m_Leverage));
            m_MarkPoints = [.. list];
        }

        public DeltaRuler()
        {
            _InitializeMarks();
        }
    }
}
