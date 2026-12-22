using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Blash
{
    internal partial class FAlert
    {
        [DebuggerNonUserCode]
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.ComponentModel.IContainer components;
        public ToolTip ToolTip1;
        public Button cmdInfo;
        public Button cmdChart;
        public NumericUpDown xnsMins;
        public Button cmdSuppress;
        public TextBox txtPrice;
        public Label Label2;
        public Label lblProfit;
        public Label lblTime;
        public Label lblAction;
        public Label lblName;

        [DebuggerStepThrough]
        private void InitializeComponent()
        {
            var resources = new System.Resources.ResourceManager(typeof(FAlert));
            components = new System.ComponentModel.Container();
            ToolTip1 = new ToolTip(components);
            cmdInfo = new Button();
            cmdInfo.Click += new EventHandler(cmdInfo_Click);
            cmdChart = new Button();
            cmdChart.Click += new EventHandler(cmdChart_Click);
            xnsMins = new NumericUpDown();
            cmdSuppress = new Button();
            cmdSuppress.Click += new EventHandler(cmdSuppress_Click);
            txtPrice = new TextBox();
            Label2 = new Label();
            lblProfit = new Label();
            lblTime = new Label();
            lblAction = new Label();
            lblName = new Label();
            SuspendLayout();
            ToolTip1.Active = true;
            BackColor = Color.FromArgb(192, 192, 255);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Text = "Alert";
            ClientSize = new Size(296, 200);
            Location = new Point(3, 25);
            ControlBox = false;
            Icon = (Icon)resources.GetObject("FAlert.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.WindowsDefaultLocation;
            AutoScaleMode = AutoScaleMode.Font;
            KeyPreview = false;
            HelpButton = false;
            Name = "FAlert";
            cmdInfo.TextAlign = ContentAlignment.MiddleCenter;
            cmdInfo.Text = "Info";
            cmdInfo.Size = new Size(77, 25);
            cmdInfo.Location = new Point(8, 140);
            cmdInfo.TabIndex = 9;
            cmdInfo.Name = "cmdInfo";
            cmdChart.TextAlign = ContentAlignment.MiddleCenter;
            cmdChart.Text = "Chart";
            cmdChart.Size = new Size(77, 25);
            cmdChart.Location = new Point(104, 140);
            cmdChart.TabIndex = 8;
            cmdChart.Name = "cmdChart";
            xnsMins.Size = new Size(45, 19);
            xnsMins.Location = new Point(204, 172);
            xnsMins.TabIndex = 6;
            xnsMins.Name = "xnsMins";
            cmdSuppress.TextAlign = ContentAlignment.MiddleCenter;
            cmdSuppress.Text = "Suppress";
            cmdSuppress.Size = new Size(77, 25);
            cmdSuppress.Location = new Point(204, 140);
            cmdSuppress.TabIndex = 4;
            cmdSuppress.Name = "cmdSuppress";
            txtPrice.AutoSize = false;
            txtPrice.TextAlign = HorizontalAlignment.Center;
            txtPrice.Font = new Font("Arial", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.Size = new Size(105, 29);
            txtPrice.Location = new Point(80, 68);
            txtPrice.ReadOnly = true;
            txtPrice.TabIndex = 2;
            txtPrice.Text = "##.##";
            txtPrice.Name = "txtPrice";
            Label2.Text = "mins";
            Label2.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label2.Size = new Size(41, 19);
            Label2.Location = new Point(252, 172);
            Label2.TabIndex = 7;
            Label2.AutoSize = true;
            Label2.Name = "Label2";
            lblProfit.TextAlign = ContentAlignment.TopCenter;
            lblProfit.BackColor = Color.Transparent;
            lblProfit.Text = "0.0%";
            lblProfit.Font = new Font("Arial", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProfit.ForeColor = Color.Red;
            lblProfit.Size = new Size(45, 22);
            lblProfit.Location = new Point(120, 112);
            lblProfit.TabIndex = 5;
            lblProfit.AutoSize = true;
            lblProfit.Name = "lblProfit";
            lblTime.Text = "15M";
            lblTime.Font = new Font("Arial", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.Size = new Size(41, 24);
            lblTime.Location = new Point(24, 72);
            lblTime.TabIndex = 3;
            lblTime.AutoSize = true;
            lblTime.Name = "lblTime";
            lblAction.Text = "BUY BUY";
            lblAction.Font = new Font("Arial", 15.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAction.Size = new Size(90, 24);
            lblAction.Location = new Point(196, 72);
            lblAction.TabIndex = 1;
            lblAction.AutoSize = true;
            lblAction.Name = "lblAction";
            lblName.TextAlign = ContentAlignment.TopCenter;
            lblName.BackColor = Color.Transparent;
            lblName.Text = "#name#";
            lblName.Font = new Font("Arial", 20.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.Red;
            lblName.Size = new Size(105, 32);
            lblName.Location = new Point(88, 16);
            lblName.TabIndex = 0;
            lblName.AutoSize = true;
            lblName.Name = "lblName";
            Controls.Add(cmdInfo);
            Controls.Add(cmdChart);
            Controls.Add(xnsMins);
            Controls.Add(cmdSuppress);
            Controls.Add(txtPrice);
            Controls.Add(Label2);
            Controls.Add(lblProfit);
            Controls.Add(lblTime);
            Controls.Add(lblAction);
            Controls.Add(lblName);
            Load += new EventHandler(FAlert_Load);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
