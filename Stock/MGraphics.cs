using System.Drawing.Drawing2D;

namespace Stock
{
    static class MGraphics
    {
        public static Font PanelTFont = new Font("Arial", 10.5f, FontStyle.Bold,  GraphicsUnit.Point, 0);
        public static Font PanelLFont = new Font("Arial",  8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
        public static Font PanelRFont = new Font("Arial",  8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
        public static Font PanelMFont = new Font("Arial",  8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
        public static Font MACDFont   = new Font("Arial",  7.0f,  FontStyle.Regular, GraphicsUnit.Point, 0);

        public static Font VolumeFont;
        public static Font QuoteFont;

        // point in pixel
        public static void DrawText(Graphics g, string Text, float Angle, float X, float Y, Font Fnt, Color Color)
        {
            g.ResetTransform();
            g.TranslateTransform(X, Y, MatrixOrder.Prepend);
            g.RotateTransform(Angle, MatrixOrder.Prepend);
            using var brush = new SolidBrush(Color);
            g.DrawString(Text, Fnt, brush, 0f, -g.MeasureString(Text, Fnt).Height / 2f);
        }

        public static string FmtVolume(long Vol, bool Formating = false)
        {
            string unit, fmt;
            (Vol, unit, fmt) = Vol switch
            {
                < 10L        => (Vol,                                    "",  ""),
                < 10_000L    => ((long)Math.Round(Vol / 10d),            "k", "0.0"),
                < 10_000_000L => ((long)Math.Round(Vol / 10_000d),       "m", "0.00"),
                _            => ((long)Math.Round(Vol / 10_000_000d),    "b", "0.000")
            };
            return (Formating ? Vol.ToString(fmt) : Vol.ToString()) + unit;
        }

        public static string FmtPercent(float num) =>
            (num > 0f ? "+" : "") + $"{num:0.0%}";

        public static string FmtQuote(float Quote)
        {
            if (Quote == 0f) return string.Empty;
            var result = Quote.ToString("0.00");
            return result.Length < 4 ? result.PadLeft(4) : result;
        }

        // Format message with arguments by substituting @0, @1, ... tokens.
        // @t => \t, @n => \r\n
        public static string FormatMsg(string Template, params object[] Args)
        {
            string result = Template;
            for (int i = Args.Length - 1; i >= 0; i--)
                result = result.Replace("@" + i, Args[i]?.ToString() ?? "");
            return result.Replace("@t", "\t").Replace("@n", "\r\n");
        }

        public static void SetRectangle(ref Rectangle Rect, float X, float Y, float Width, float Height)
        {
            Rect.X      = (int)Math.Round(X);
            Rect.Y      = (int)Math.Round(Y);
            Rect.Width  = (int)Math.Round(Width);
            Rect.Height = (int)Math.Round(Height);
        }
    }
}
