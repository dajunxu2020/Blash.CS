using System;
using DBExt;
using Microsoft.VisualBasic.CompilerServices;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    public partial class AdjustableTimer
    {

        public event TickEventHandler Tick;

        public delegate void TickEventHandler(object sender, EventArgs e);

        private const int BORDER_OFFSET = 2;

        private void _resize()
        {
            Width = chkAuto.Width + 3 * BORDER_OFFSET + cboIntervals.Width;
            Height = cboIntervals.Height + 2 * BORDER_OFFSET;
            chkAuto.Top = (int)Math.Round((Height - chkAuto.Height) / 2d);
            cboIntervals.Top = BORDER_OFFSET;
            cboIntervals.Left = chkAuto.Width + 2 * BORDER_OFFSET;
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public new bool Enabled
        {
            get
            {
                return chkAuto.Checked;
            }
            set
            {
                chkAuto.Checked = value;
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public string Caption
        {
            get
            {
                return chkAuto.Text;
            }
            set
            {
                chkAuto.Text = value;
                _resize();
            }
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public int Interval
        {
            get
            {
                return tmrAdjust.Interval;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("Invalid interval value");
                }
                int index = MTools.FindListIndex(cboIntervals, value);
                if (index < 0)
                {
                    cboIntervals.Text = value.ToString();
                }
                else
                {
                    cboIntervals.SelectedIndex = index;
                }
            }
        }

        public void SetupIntervals()
        {
            cboIntervals.Items.Clear();
            var argCbo = cboIntervals;
            MTools.AddListItem(argCbo, "1s", 1);
            cboIntervals = argCbo;
            var argCbo1 = cboIntervals;
            MTools.AddListItem(argCbo1, "5s", 5);
            cboIntervals = argCbo1;
            var argCbo2 = cboIntervals;
            MTools.AddListItem(argCbo2, "10s", 10);
            cboIntervals = argCbo2;
            var argCbo3 = cboIntervals;
            MTools.AddListItem(argCbo3, "15s", 15);
            cboIntervals = argCbo3;
            var argCbo4 = cboIntervals;
            MTools.AddListItem(argCbo4, "30s", 30);
            cboIntervals = argCbo4;
            var argCbo5 = cboIntervals;
            MTools.AddListItem(argCbo5, "1m", 60);
            cboIntervals = argCbo5;
            var argCbo6 = cboIntervals;
            MTools.AddListItem(argCbo6, "2m", 120);
            cboIntervals = argCbo6;
            var argCbo7 = cboIntervals;
            MTools.AddListItem(argCbo7, "5m", 300);
            cboIntervals = argCbo7;
            var argCbo8 = cboIntervals;
            MTools.AddListItem(argCbo8, "10m", 600);
            cboIntervals = argCbo8;
            MTools.SetComboBox(cboIntervals);
        }

        public AdjustableTimer()
        {

            // This call is required by the Windows Form Designer.
            InitializeComponent();

            // Add any initialization after the InitializeComponent() call.
            chkAuto.AutoSize = true;
            chkAuto.Checked = false;
            cboIntervals.Enabled = true;

            SetupIntervals();
            chkAuto = _chkAuto;
            _chkAuto.Name = "chkAuto";

        }

        private void chkAuto_CheckStateChanged(object sender, EventArgs e)
        {
            tmrAdjust.Enabled = chkAuto.Checked;
            cboIntervals.Enabled = !chkAuto.Checked;
        }

        private void tmrAdjust_Tick(object sender, EventArgs e)
        {
            Tick?.Invoke(sender, e);
        }

        private void AdjustableTimer_Resize(object sender, EventArgs e)
        {
            _resize();
        }

        private void cboIntervals_SelectedIndexChanged(object sender, EventArgs e)
        {
            tmrAdjust.Interval = 1000 * MTools.GetItemData(cboIntervals, cboIntervals.SelectedIndex);
        }

        private void cboIntervals_TextChanged(object sender, EventArgs e)
        {

            try
            {
                tmrAdjust.Interval = Conversions.ToInteger(cboIntervals.Text) * 1000;
            }
            catch
            {
            }

        }

    }
}