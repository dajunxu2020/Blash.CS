using System.ComponentModel;

namespace WPSNET.UI
{
    public enum ProgressBarDisplayMode
    {
        NoText,
        PercentageOnly,
        ProgressOnly,
        TextOnly,
        TextAndPercentage,
        TextAndProgress
    }

    public class InfoProgressBar : ProgressBar
    {
        [Description("Font of the text on ProgressBar"), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Font TextFont { get; set; } = new Font(FontFamily.GenericSerif, 11, FontStyle.Bold | FontStyle.Italic);

        private SolidBrush _textColourBrush = (SolidBrush)Brushes.Black;
        [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TextColor
        {
            get
            {
                return _textColourBrush.Color;
            }
            set
            {
                _textColourBrush.Dispose();
                _textColourBrush = new SolidBrush(value);
            }
        }

        private SolidBrush _progressColourBrush = (SolidBrush)Brushes.LightGreen;
        [Category("Appearance"), Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ProgressColor
        {
            get
            {
                return _progressColourBrush.Color;
            }
            set
            {
                _progressColourBrush.Dispose();
                _progressColourBrush = new SolidBrush(value);
            }
        }

        private ProgressBarDisplayMode _visualMode = ProgressBarDisplayMode.ProgressOnly;
        [Category("Appearance"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ProgressBarDisplayMode DisplayMode
        {
            get
            {
                return _visualMode;
            }
            set
            {
                _visualMode = value;
                Invalidate();//redraw component after change value from VS Properties section
            }
        }

        [Description("location of the text, custom text is on the opposite location"), Category("Appearance"), Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HorizontalAlignment TextAlign { get; set; }

        private string _text = string.Empty;

        [Category("Appearance"), Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public override string Text { get => _text; set => _text = value; }

        private string _textToDraw
        {
            get
            {
                string text = string.Empty;

                string customtext = string.IsNullOrEmpty(this.Text) ? string.Empty : $" : {this.Text}";

                switch (this.DisplayMode)
                {
                    case (ProgressBarDisplayMode.PercentageOnly):
                        text = _percentageStr;
                        break;
                    case (ProgressBarDisplayMode.ProgressOnly):
                        text = _currProgressStr;
                        break;
                    case (ProgressBarDisplayMode.TextAndProgress):
                        text = $"{_currProgressStr}{customtext}";
                        break;
                    case (ProgressBarDisplayMode.TextAndPercentage):
                        text = $"{_percentageStr}{customtext}";
                        break;
                }

                return text;
            }
            set { }
        }

        private string _progressTextToDraw
        {
            get
            {
                string text = this.Text;

                switch (this.DisplayMode)
                {
                    case (ProgressBarDisplayMode.PercentageOnly):
                    case (ProgressBarDisplayMode.TextAndPercentage):
                        text = _percentageStr;
                        break;
                    case (ProgressBarDisplayMode.ProgressOnly):
                    case (ProgressBarDisplayMode.TextAndProgress):
                        text = _currProgressStr;
                        break;
                }
                return text;
            }
            set { }
        }

        private string _customTextToDraw
        {
            get
            {
                string text = string.Empty;

                switch (this.DisplayMode)
                {
                    case (ProgressBarDisplayMode.ProgressOnly):
                    case (ProgressBarDisplayMode.PercentageOnly):
                        text = string.Empty;
                        break;
                    case (ProgressBarDisplayMode.TextAndProgress):
                    case (ProgressBarDisplayMode.TextAndPercentage):
                        text = _text;
                        break;
                }
                return text;
            }
            set { }
        }

        private string _percentageStr { get { return Maximum <= Minimum ? string.Empty : $"{(int)(((float)Value - Minimum) / (Maximum - Minimum) * 100)}%"; } }

        private string _currProgressStr
        {
            get
            {
                return $"{Value}/{Maximum}";
            }
        }

        public InfoProgressBar()
        {
            this.Value = this.Minimum;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            DrawProgressBar(g);

            DrawStringIfNeeded(g);
        }

        private void DrawProgressBar(Graphics g)
        {
            Rectangle rect = ClientRectangle;

            ProgressBarRenderer.DrawHorizontalBar(g, rect);

            rect.Inflate(-3, -3);

            if (Value > 0)
            {
                Rectangle clip = new Rectangle(rect.X, rect.Y, (int)Math.Round(((float)Value / Maximum) * rect.Width), rect.Height);

                g.FillRectangle(_progressColourBrush, clip);
            }
        }

        private void _drawText(Graphics g, HorizontalAlignment align, string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            const int Text_Gap = 5;
            SizeF len = g.MeasureString(text, TextFont);
            Point location;
            if (align == HorizontalAlignment.Left)
            {
                location = new Point(Text_Gap, ((this.ClientSize.Height / 2) - (int)len.Height / 2));
            }
            else if (align == HorizontalAlignment.Right)
            {
                location = new Point(this.ClientSize.Width - Text_Gap - (int)len.Width, ((this.ClientSize.Height / 2) - (int)len.Height / 2));
            }
            else if (align == HorizontalAlignment.Center)
            {
                location = new Point(((Width / 2) - (int)len.Width / 2), ((Height / 2) - (int)len.Height / 2));
            }
            else
                throw new ArgumentException("Invalid alignment property");

            g.DrawString(text, TextFont, (Brush)_textColourBrush, location);
        }

        private void DrawStringIfNeeded(Graphics g)
        {
            if (this.DisplayMode != ProgressBarDisplayMode.NoText)
            {

                if (this.TextAlign == HorizontalAlignment.Left)
                {
                    _drawText(g, HorizontalAlignment.Left, _progressTextToDraw);
                    _drawText(g, HorizontalAlignment.Right, _customTextToDraw);
                }
                else if (this.TextAlign == HorizontalAlignment.Right)
                {
                    _drawText(g, HorizontalAlignment.Right, _progressTextToDraw);
                    _drawText(g, HorizontalAlignment.Left, _customTextToDraw);
                }
                else if (this.TextAlign == HorizontalAlignment.Center)
                {
                    _drawText(g, HorizontalAlignment.Center, _textToDraw);
                }

            }
        }

        public new void Dispose()
        {
            _textColourBrush.Dispose();
            _progressColourBrush.Dispose();
            base.Dispose();
        }
    }
}

