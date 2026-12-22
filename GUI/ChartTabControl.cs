using System;
using System.Drawing;
using System.Windows.Forms;
using WPSNET.Common;
using Stock;

namespace Blash
{
    public class PageState
    {
        public BlinkWnd BlinkPage;
        public Color ForeColor;
        public Color BackColor;
        public ChartTabControl ChartTab;

        public PageState(int period = 500)
        {
            BlinkPage = new BlinkWnd(_setPageColorDelegate, period);
        }

        ~PageState()
        {
            BlinkPage.Stop();
        }

        private void _setPageColorDelegate(Color fColor, Color bColor)
        {
            ForeColor = fColor;
            BackColor = bColor;
            ChartTab?.RefreshTab();
        }

        public void Flash(int count = 30)
        {
            BlinkPage.FlashCount = count;
            BlinkPage.Start();
        }
    }

    public class ChartClosingEventArgs : EventArgs
    {
        public string Symbol { get; }

        public ChartClosingEventArgs(string symbol)
        {
            Symbol = symbol;
        }
    }

    public class ChartTabControl : TabControl
    {
        public delegate void ChartClosingEventHandler(object sender, ChartClosingEventArgs e);
        public event ChartClosingEventHandler ChartClosing;

        public ChartTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
            DrawItem += _drawTabControl;
            MouseDown += _pageMouseDown;
        }

        public void RefreshTab()
        {
            if (InvokeRequired)
                BeginInvoke(new Action(Refresh));
            else
                Refresh();
        }

        public void Flash(string symbol, Color hilightColor, int count = 30)
        {
            if (!TabPages.ContainsKey(symbol)) return;

            var ps = (PageState)TabPages[symbol].Tag;
            ps.BlinkPage.FlashCount = count;
            ps.BlinkPage.SetHilightBackColor(hilightColor);
            ps.BlinkPage.Start();
        }

        public void AddChart(string symbol, ChartControl chart)
        {
            if (TabPages.ContainsKey(symbol)) return;

            TabPages.Add(symbol, symbol);
            var tp = TabPages[symbol];
            tp.Tag = new PageState { ChartTab = this };
            tp.Controls.Add(chart);
        }

        public void ClosingHandler(object sender, EventArgs e)
        {
            if (TabPages.ContainsKey(MBlash.g_ContextSymbol))
                ChartClosing?.Invoke(this, new ChartClosingEventArgs(MBlash.g_ContextSymbol));
        }

        private void _drawTabControl(object sender, DrawItemEventArgs e)
        {
            var tp = TabPages[e.Index];
            var ps = tp.Tag as PageState;

            Color back = (ps == null || ps.BackColor == default) ? BackColor : ps.BackColor;
            Color fore = (ps == null || ps.BackColor == default) ? ForeColor : ps.ForeColor;

            using var backBrush = new SolidBrush(back);
            using var foreBrush = new SolidBrush(fore);
            using var sf = new StringFormat { Alignment = StringAlignment.Center };

            e.Graphics.FillRectangle(backBrush, e.Bounds);
            var r = new RectangleF(e.Bounds.X, e.Bounds.Y + 4, e.Bounds.Width, e.Bounds.Height - 4);
            e.Graphics.DrawString(tp.Text, e.Font, foreBrush, r, sf);
        }

        private void _pageMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right) return;

            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                    MBlash.g_ContextSymbol = TabPages[i].Text;
            }
        }
    }
}
