using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class CalculatorControl : UserControl
    {

        // UserControl overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            grpTarget = new GroupBox();
            nudTargetPrice = new NumericUpDown();
            nudTargetPrice.ValueChanged += new EventHandler(nudTargetPrice_ValueChanged);
            grpCalc = new GroupBox();
            Label4 = new Label();
            txtShareCost = new TextBox();
            txtPriceCost = new TextBox();
            Label5 = new Label();
            Label3 = new Label();
            txtShares = new TextBox();
            txtPrice = new TextBox();
            Label7 = new Label();
            nudPrice = new NumericUpDown();
            nudPrice.ValueChanged += new EventHandler(nudPrice_ValueChanged);
            Label2 = new Label();
            nudShares = new NumericUpDown();
            nudShares.ValueChanged += new EventHandler(updShares_ValueChanged);
            grpBase = new GroupBox();
            Label6 = new Label();
            nudBasePrice = new NumericUpDown();
            nudBasePrice.ValueChanged += new EventHandler(nudBasePrice_ValueChanged);
            Label1 = new Label();
            nudBaseShares = new NumericUpDown();
            nudBaseShares.ValueChanged += new EventHandler(nupBaseShares_ValueChanged);
            grpFrame = new GroupBox();
            grpTarget.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTargetPrice).BeginInit();
            grpCalc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudShares).BeginInit();
            grpBase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBasePrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudBaseShares).BeginInit();
            grpFrame.SuspendLayout();
            SuspendLayout();
            // 
            // grpTarget
            // 
            grpTarget.Controls.Add(nudTargetPrice);
            grpTarget.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpTarget.ForeColor = Color.Black;
            grpTarget.Location = new Point(168, 10);
            grpTarget.Name = "grpTarget";
            grpTarget.Size = new Size(92, 85);
            grpTarget.TabIndex = 5;
            grpTarget.TabStop = false;
            grpTarget.Text = "Target $";
            // 
            // nudTargetPrice
            // 
            nudTargetPrice.DecimalPlaces = 2;
            nudTargetPrice.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudTargetPrice.Location = new Point(16, 39);
            nudTargetPrice.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudTargetPrice.Name = "nudTargetPrice";
            nudTargetPrice.Size = new Size(70, 22);
            nudTargetPrice.TabIndex = 10;
            nudTargetPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // grpCalc
            // 
            grpCalc.Controls.Add(Label4);
            grpCalc.Controls.Add(txtShareCost);
            grpCalc.Controls.Add(txtPriceCost);
            grpCalc.Controls.Add(Label5);
            grpCalc.Controls.Add(Label3);
            grpCalc.Controls.Add(txtShares);
            grpCalc.Controls.Add(txtPrice);
            grpCalc.Controls.Add(Label7);
            grpCalc.Controls.Add(nudPrice);
            grpCalc.Controls.Add(Label2);
            grpCalc.Controls.Add(nudShares);
            grpCalc.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpCalc.ForeColor = SystemColors.ControlText;
            grpCalc.Location = new Point(266, 11);
            grpCalc.Name = "grpCalc";
            grpCalc.Size = new Size(353, 85);
            grpCalc.TabIndex = 4;
            grpCalc.TabStop = false;
            grpCalc.Text = "Avg Down";
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label4.Location = new Point(290, 8);
            Label4.Name = "Label4";
            Label4.Size = new Size(45, 16);
            Label4.TabIndex = 25;
            Label4.Text = "$ Cost";
            // 
            // txtShareCost
            // 
            txtShareCost.BorderStyle = BorderStyle.FixedSingle;
            txtShareCost.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtShareCost.ForeColor = Color.FromArgb(0, 0, 192);
            txtShareCost.Location = new Point(282, 50);
            txtShareCost.Name = "txtShareCost";
            txtShareCost.ReadOnly = true;
            txtShareCost.Size = new Size(57, 20);
            txtShareCost.TabIndex = 24;
            txtShareCost.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPriceCost
            // 
            txtPriceCost.BorderStyle = BorderStyle.FixedSingle;
            txtPriceCost.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPriceCost.ForeColor = Color.FromArgb(0, 0, 192);
            txtPriceCost.Location = new Point(282, 22);
            txtPriceCost.Name = "txtPriceCost";
            txtPriceCost.ReadOnly = true;
            txtPriceCost.Size = new Size(57, 20);
            txtPriceCost.TabIndex = 23;
            txtPriceCost.TextAlign = HorizontalAlignment.Right;
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label5.Location = new Point(152, 54);
            Label5.Name = "Label5";
            Label5.Size = new Size(61, 16);
            Label5.TabIndex = 22;
            Label5.Text = "# Shares";
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label3.Location = new Point(164, 26);
            Label3.Name = "Label3";
            Label3.Size = new Size(49, 16);
            Label3.TabIndex = 21;
            Label3.Text = "$ Price";
            // 
            // txtShares
            // 
            txtShares.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtShares.ForeColor = Color.FromArgb(0, 0, 192);
            txtShares.Location = new Point(219, 48);
            txtShares.Name = "txtShares";
            txtShares.ReadOnly = true;
            txtShares.Size = new Size(57, 22);
            txtShares.TabIndex = 20;
            txtShares.TextAlign = HorizontalAlignment.Right;
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrice.ForeColor = Color.FromArgb(0, 0, 192);
            txtPrice.Location = new Point(219, 20);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(57, 22);
            txtPrice.TabIndex = 19;
            txtPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // Label7
            // 
            Label7.AutoSize = true;
            Label7.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label7.Location = new Point(22, 54);
            Label7.Name = "Label7";
            Label7.Size = new Size(49, 16);
            Label7.TabIndex = 18;
            Label7.Text = "$ Price";
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudPrice.Location = new Point(77, 48);
            nudPrice.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(70, 22);
            nudPrice.TabIndex = 17;
            nudPrice.TextAlign = HorizontalAlignment.Right;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label2.Location = new Point(10, 26);
            Label2.Name = "Label2";
            Label2.Size = new Size(61, 16);
            Label2.TabIndex = 15;
            Label2.Text = "# Shares";
            // 
            // nudShares
            // 
            nudShares.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudShares.Location = new Point(77, 20);
            nudShares.Name = "nudShares";
            nudShares.Size = new Size(70, 22);
            nudShares.TabIndex = 14;
            nudShares.TextAlign = HorizontalAlignment.Right;
            // 
            // grpBase
            // 
            grpBase.Controls.Add(Label6);
            grpBase.Controls.Add(nudBasePrice);
            grpBase.Controls.Add(Label1);
            grpBase.Controls.Add(nudBaseShares);
            grpBase.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            grpBase.ForeColor = Color.Black;
            grpBase.Location = new Point(6, 9);
            grpBase.Name = "grpBase";
            grpBase.Size = new Size(156, 85);
            grpBase.TabIndex = 3;
            grpBase.TabStop = false;
            grpBase.Text = "Base";
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label6.Location = new Point(26, 28);
            Label6.Name = "Label6";
            Label6.Size = new Size(49, 16);
            Label6.TabIndex = 9;
            Label6.Text = "$ Price";
            // 
            // nudBasePrice
            // 
            nudBasePrice.DecimalPlaces = 2;
            nudBasePrice.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudBasePrice.Location = new Point(81, 22);
            nudBasePrice.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudBasePrice.Name = "nudBasePrice";
            nudBasePrice.Size = new Size(70, 22);
            nudBasePrice.TabIndex = 4;
            nudBasePrice.TextAlign = HorizontalAlignment.Right;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label1.Location = new Point(14, 56);
            Label1.Name = "Label1";
            Label1.Size = new Size(61, 16);
            Label1.TabIndex = 2;
            Label1.Text = "# Shares";
            // 
            // nudBaseShares
            // 
            nudBaseShares.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Bold, GraphicsUnit.Point, 0);
            nudBaseShares.Location = new Point(81, 50);
            nudBaseShares.Name = "nudBaseShares";
            nudBaseShares.Size = new Size(70, 22);
            nudBaseShares.TabIndex = 0;
            nudBaseShares.TextAlign = HorizontalAlignment.Right;
            // 
            // grpFrame
            // 
            grpFrame.Controls.Add(grpBase);
            grpFrame.Controls.Add(grpCalc);
            grpFrame.Controls.Add(grpTarget);
            grpFrame.Location = new Point(3, 3);
            grpFrame.Name = "grpFrame";
            grpFrame.Size = new Size(627, 102);
            grpFrame.TabIndex = 6;
            grpFrame.TabStop = false;
            // 
            // CalculatorControl
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpFrame);
            Name = "CalculatorControl";
            Size = new Size(639, 112);
            grpTarget.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudTargetPrice).EndInit();
            grpCalc.ResumeLayout(false);
            grpCalc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudShares).EndInit();
            grpBase.ResumeLayout(false);
            grpBase.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBasePrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudBaseShares).EndInit();
            grpFrame.ResumeLayout(false);
            Resize += new EventHandler(CalculatorControl_Resize);
            ResumeLayout(false);

        }
        internal GroupBox grpTarget;
        internal NumericUpDown nudTargetPrice;
        internal GroupBox grpCalc;
        internal Label Label5;
        internal Label Label3;
        internal TextBox txtShares;
        internal TextBox txtPrice;
        internal Label Label7;
        internal NumericUpDown nudPrice;
        internal Label Label2;
        internal NumericUpDown nudShares;
        internal GroupBox grpBase;
        internal Label Label6;
        internal NumericUpDown nudBasePrice;
        internal Label Label1;
        internal NumericUpDown nudBaseShares;
        internal GroupBox grpFrame;
        internal TextBox txtShareCost;
        internal TextBox txtPriceCost;
        internal Label Label4;

    }
}