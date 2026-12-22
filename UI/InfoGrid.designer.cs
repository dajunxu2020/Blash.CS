using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class InfoGrid : UserControl
    {

        // UserControl overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            grpInfoTable = new GroupBox();
            layoutTable = new TableLayoutPanel();
            grpInfoTable.SuspendLayout();
            SuspendLayout();
            // 
            // grpInfoTable
            // 
            grpInfoTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            grpInfoTable.Controls.Add(layoutTable);
            grpInfoTable.Location = new Point(3, 3);
            grpInfoTable.Name = "grpInfoTable";
            grpInfoTable.Size = new Size(316, 233);
            grpInfoTable.TabIndex = 1;
            grpInfoTable.TabStop = false;
            grpInfoTable.Text = "Info Grid";
            // 
            // layoutTable
            // 
            layoutTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            layoutTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
            layoutTable.ColumnCount = 1;
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.875f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.375f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.75f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110.0f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20.0f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20.0f));
            layoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 23.0f));
            layoutTable.Location = new Point(3, 19);
            layoutTable.Name = "layoutTable";
            layoutTable.RowCount = 1;
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Percent, 42.85714f));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Percent, 57.14286f));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 20.0f));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 21.0f));
            layoutTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 118.0f));
            layoutTable.Size = new Size(310, 211);
            layoutTable.TabIndex = 0;
            // 
            // InfoGrid
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpInfoTable);
            Name = "InfoGrid";
            Size = new Size(322, 239);
            grpInfoTable.ResumeLayout(false);
            ResumeLayout(false);

        }
        internal GroupBox grpInfoTable;
        internal TableLayoutPanel layoutTable;

    }
}