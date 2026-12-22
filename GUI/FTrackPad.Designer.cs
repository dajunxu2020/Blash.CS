using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    public partial class FTrackPad : FormExt
    {
        [DebuggerNonUserCode()]
        public FTrackPad()
        {
            InitializeComponent();
        }

        // Form overrides dispose to clean up the component list.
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
            lvxWatchList = new UI.ListViewEx();
            lvxWatchList.ItemDoubleClick += lvxWatchList_ItemDoubleClick;
            lvxWatchList.ItemLeftClick += lvxWatchList_ItemLeftClick;
            lvxWatchList.ItemRightClick += lvxWatchList_ItemRightClick;
            _lvxWatchList_Name = new ColumnHeader();
            _lvxWatchList_EarnDate = new ColumnHeader();
            _lvwWatchList_Day = new ColumnHeader();
            _lvwWatchList_Hour = new ColumnHeader();
            _lvwWatchList_AO = new ColumnHeader();
            _lvwWatchList_TgtChg = new ColumnHeader();
            _lvwWatchList_Price = new ColumnHeader();
            _lvwWatchList_Change = new ColumnHeader();
            _lvwWatchList_MSN = new ColumnHeader();
            _lvwWatchList_Scouter = new ColumnHeader();
            _lvwWatchList_TS = new ColumnHeader();
            _lvwWatchList_ExDate = new ColumnHeader();
            _lvxWatchList_Action = new ColumnHeader();
            _lvxWatchList_Strike = new ColumnHeader();
            _lvwWatchList_Date = new ColumnHeader();
            Label1 = new Label();
            cboWatchStart = new ComboBox();
            cboWatchStart.SelectedIndexChanged += new EventHandler(cboWatchStart_SelectedIndexChanged);
            Label2 = new Label();
            Target = new GroupBox();
            txtStrikePrice = new TextBox();
            cboPriceLevels = new ComboBox();
            cboPriceLevels.SelectedIndexChanged += new EventHandler(cboPriceLevels_SelectedIndexChanged);
            txtSymbol = new TextBox();
            Label4 = new Label();
            cmdDelete = new Button();
            cmdDelete.Click += new EventHandler(cmdDelete_Click);
            cmdSave = new Button();
            cmdSave.Click += new EventHandler(cmdSave_Click);
            optSell = new RadioButton();
            optBuy = new RadioButton();
            Label3 = new Label();
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdDeleteHistory = new Button();
            cmdDeleteHistory.Click += new EventHandler(cmdDeleteHistory_Click);
            GroupBox1 = new GroupBox();
            optStartAfter = new RadioButton();
            optStartAfter.CheckedChanged += new EventHandler(optStart_CheckedChanged);
            optStartBefore = new RadioButton();
            optStartBefore.CheckedChanged += new EventHandler(optStart_CheckedChanged);
            Target.SuspendLayout();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lvxWatchList
            // 
            lvxWatchList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            lvxWatchList.BackColor = SystemColors.Window;
            lvxWatchList.Columns.AddRange(new ColumnHeader[] { _lvxWatchList_Name, _lvxWatchList_EarnDate, _lvwWatchList_Day, _lvwWatchList_Hour, _lvwWatchList_AO, _lvwWatchList_TgtChg, _lvwWatchList_Price, _lvwWatchList_Change, _lvwWatchList_MSN, _lvwWatchList_Scouter, _lvwWatchList_TS, _lvwWatchList_ExDate, _lvxWatchList_Action, _lvxWatchList_Strike, _lvwWatchList_Date });
            lvxWatchList.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxWatchList.ForeColor = SystemColors.WindowText;
            lvxWatchList.FullRowSelect = true;
            lvxWatchList.GridLines = true;
            lvxWatchList.Location = new Point(12, 38);
            lvxWatchList.Name = "lvxWatchList";
            lvxWatchList.Size = new Size(660, 283);
            lvxWatchList.TabIndex = 7;
            lvxWatchList.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxWatchList.UseCompatibleStateImageBehavior = false;
            lvxWatchList.View = View.Details;
            // 
            // _lvxWatchList_Name
            // 
            _lvxWatchList_Name.Text = "Name";
            // 
            // _lvxWatchList_EarnDate
            // 
            _lvxWatchList_EarnDate.Text = "Earn Date";
            _lvxWatchList_EarnDate.TextAlign = HorizontalAlignment.Center;
            _lvxWatchList_EarnDate.Width = 66;
            // 
            // _lvwWatchList_Day
            // 
            _lvwWatchList_Day.Text = "D";
            _lvwWatchList_Day.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Day.Width = 27;
            // 
            // _lvwWatchList_Hour
            // 
            _lvwWatchList_Hour.Text = "H";
            _lvwWatchList_Hour.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Hour.Width = 26;
            // 
            // _lvwWatchList_AO
            // 
            _lvwWatchList_AO.Text = "AO";
            _lvwWatchList_AO.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_AO.Width = 28;
            // 
            // _lvwWatchList_TgtChg
            // 
            _lvwWatchList_TgtChg.Text = "Tgt%";
            _lvwWatchList_TgtChg.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_TgtChg.Width = 36;
            // 
            // _lvwWatchList_Price
            // 
            _lvwWatchList_Price.Text = "Price";
            _lvwWatchList_Price.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Price.Width = 48;
            // 
            // _lvwWatchList_Change
            // 
            _lvwWatchList_Change.Text = "Chg%";
            _lvwWatchList_Change.TextAlign = HorizontalAlignment.Right;
            _lvwWatchList_Change.Width = 40;
            // 
            // _lvwWatchList_MSN
            // 
            _lvwWatchList_MSN.Text = "MSN";
            _lvwWatchList_MSN.TextAlign = HorizontalAlignment.Center;
            _lvwWatchList_MSN.Width = 37;
            // 
            // _lvwWatchList_Scouter
            // 
            _lvwWatchList_Scouter.Text = "Sct";
            _lvwWatchList_Scouter.Width = 30;
            // 
            // _lvwWatchList_TS
            // 
            _lvwWatchList_TS.Text = "TS";
            _lvwWatchList_TS.Width = 26;
            // 
            // _lvwWatchList_ExDate
            // 
            _lvwWatchList_ExDate.Text = "ExDate";
            _lvwWatchList_ExDate.TextAlign = HorizontalAlignment.Center;
            _lvwWatchList_ExDate.Width = 59;
            // 
            // _lvxWatchList_Action
            // 
            _lvxWatchList_Action.Text = "Action";
            _lvxWatchList_Action.Width = 45;
            // 
            // _lvxWatchList_Strike
            // 
            _lvxWatchList_Strike.Text = "Strike";
            _lvxWatchList_Strike.TextAlign = HorizontalAlignment.Right;
            _lvxWatchList_Strike.Width = 49;
            // 
            // _lvwWatchList_Date
            // 
            _lvwWatchList_Date.Text = "Date";
            _lvwWatchList_Date.TextAlign = HorizontalAlignment.Center;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label1.Location = new Point(12, 14);
            Label1.Name = "Label1";
            Label1.Size = new Size(72, 13);
            Label1.TabIndex = 8;
            Label1.Text = "Watch List:";
            // 
            // cboWatchStart
            // 
            cboWatchStart.DropDownStyle = ComboBoxStyle.DropDownList;
            cboWatchStart.FormattingEnabled = true;
            cboWatchStart.Location = new Point(197, 10);
            cboWatchStart.Name = "cboWatchStart";
            cboWatchStart.Size = new Size(128, 21);
            cboWatchStart.TabIndex = 9;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(15, 13);
            Label2.Name = "Label2";
            Label2.Size = new Size(37, 13);
            Label2.TabIndex = 10;
            Label2.Text = "Show:";
            // 
            // Target
            // 
            Target.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Target.Controls.Add(txtStrikePrice);
            Target.Controls.Add(cboPriceLevels);
            Target.Controls.Add(txtSymbol);
            Target.Controls.Add(Label4);
            Target.Controls.Add(cmdDelete);
            Target.Controls.Add(cmdSave);
            Target.Controls.Add(optSell);
            Target.Controls.Add(optBuy);
            Target.Controls.Add(Label3);
            Target.Location = new Point(15, 343);
            Target.Name = "Target";
            Target.Size = new Size(657, 68);
            Target.TabIndex = 13;
            Target.TabStop = false;
            Target.Text = "Target";
            // 
            // txtStrikePrice
            // 
            txtStrikePrice.Location = new Point(491, 29);
            txtStrikePrice.Name = "txtStrikePrice";
            txtStrikePrice.Size = new Size(45, 20);
            txtStrikePrice.TabIndex = 22;
            txtStrikePrice.TextAlign = HorizontalAlignment.Right;
            // 
            // cboPriceLevels
            // 
            cboPriceLevels.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPriceLevels.FormattingEnabled = true;
            cboPriceLevels.Location = new Point(288, 28);
            cboPriceLevels.Name = "cboPriceLevels";
            cboPriceLevels.Size = new Size(196, 21);
            cboPriceLevels.TabIndex = 21;
            // 
            // txtSymbol
            // 
            txtSymbol.Location = new Point(67, 28);
            txtSymbol.Name = "txtSymbol";
            txtSymbol.Size = new Size(46, 20);
            txtSymbol.TabIndex = 20;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label4.Location = new Point(17, 31);
            Label4.Name = "Label4";
            Label4.Size = new Size(51, 13);
            Label4.TabIndex = 19;
            Label4.Text = "Symbol:";
            // 
            // cmdDelete
            // 
            cmdDelete.Location = new Point(597, 25);
            cmdDelete.Name = "cmdDelete";
            cmdDelete.Size = new Size(49, 23);
            cmdDelete.TabIndex = 18;
            cmdDelete.Text = "Delete";
            cmdDelete.UseVisualStyleBackColor = true;
            // 
            // cmdSave
            // 
            cmdSave.Location = new Point(542, 26);
            cmdSave.Name = "cmdSave";
            cmdSave.Size = new Size(49, 23);
            cmdSave.TabIndex = 17;
            cmdSave.Text = "Save";
            cmdSave.UseVisualStyleBackColor = true;
            // 
            // optSell
            // 
            optSell.AutoSize = true;
            optSell.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            optSell.Location = new Point(181, 31);
            optSell.Name = "optSell";
            optSell.Size = new Size(46, 17);
            optSell.TabIndex = 16;
            optSell.TabStop = true;
            optSell.Text = "Sell";
            optSell.UseVisualStyleBackColor = true;
            // 
            // optBuy
            // 
            optBuy.AutoSize = true;
            optBuy.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            optBuy.Location = new Point(132, 30);
            optBuy.Name = "optBuy";
            optBuy.Size = new Size(46, 17);
            optBuy.TabIndex = 15;
            optBuy.TabStop = true;
            optBuy.Text = "Buy";
            optBuy.UseVisualStyleBackColor = true;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Label3.Location = new Point(245, 32);
            Label3.Name = "Label3";
            Label3.Size = new Size(40, 13);
            Label3.TabIndex = 13;
            Label3.Text = "Price:";
            // 
            // cmdClose
            // 
            cmdClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cmdClose.Location = new Point(567, 425);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(105, 32);
            cmdClose.TabIndex = 18;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // cmdDeleteHistory
            // 
            cmdDeleteHistory.Enabled = false;
            cmdDeleteHistory.Location = new Point(341, 8);
            cmdDeleteHistory.Name = "cmdDeleteHistory";
            cmdDeleteHistory.Size = new Size(94, 23);
            cmdDeleteHistory.TabIndex = 19;
            cmdDeleteHistory.Text = "Delete History";
            cmdDeleteHistory.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(optStartAfter);
            GroupBox1.Controls.Add(optStartBefore);
            GroupBox1.Controls.Add(Label2);
            GroupBox1.Controls.Add(cmdDeleteHistory);
            GroupBox1.Controls.Add(cboWatchStart);
            GroupBox1.Location = new Point(226, -2);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(446, 34);
            GroupBox1.TabIndex = 20;
            GroupBox1.TabStop = false;
            // 
            // optStartAfter
            // 
            optStartAfter.AutoSize = true;
            optStartAfter.Checked = true;
            optStartAfter.Location = new Point(67, 14);
            optStartAfter.Name = "optStartAfter";
            optStartAfter.Size = new Size(46, 17);
            optStartAfter.TabIndex = 22;
            optStartAfter.TabStop = true;
            optStartAfter.Text = "after";
            optStartAfter.UseVisualStyleBackColor = true;
            // 
            // optStartBefore
            // 
            optStartBefore.AutoSize = true;
            optStartBefore.Location = new Point(119, 13);
            optStartBefore.Name = "optStartBefore";
            optStartBefore.Size = new Size(72, 17);
            optStartBefore.TabIndex = 20;
            optStartBefore.Text = "before/on";
            optStartBefore.UseVisualStyleBackColor = true;
            // 
            // FTrackPad
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 468);
            Controls.Add(GroupBox1);
            Controls.Add(cmdClose);
            Controls.Add(Target);
            Controls.Add(Label1);
            Controls.Add(lvxWatchList);
            MaximizeBox = false;
            Name = "FTrackPad";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Watch Pad";
            Target.ResumeLayout(false);
            Target.PerformLayout();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            Load += new EventHandler(FWatchPad_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        public UI.ListViewEx lvxWatchList;
        public ColumnHeader _lvxWatchList_Name;
        public ColumnHeader _lvxWatchList_EarnDate;
        public ColumnHeader _lvwWatchList_Day;
        public ColumnHeader _lvwWatchList_Hour;
        public ColumnHeader _lvwWatchList_AO;
        public ColumnHeader _lvwWatchList_TgtChg;
        public ColumnHeader _lvwWatchList_Price;
        public ColumnHeader _lvwWatchList_Change;
        public ColumnHeader _lvwWatchList_MSN;
        public ColumnHeader _lvwWatchList_Scouter;
        public ColumnHeader _lvwWatchList_TS;
        internal ColumnHeader _lvwWatchList_ExDate;
        internal ColumnHeader _lvxWatchList_Strike;
        internal Label Label1;
        internal ComboBox cboWatchStart;
        internal Label Label2;
        internal ColumnHeader _lvxWatchList_Action;
        internal GroupBox Target;
        internal Label Label3;
        internal RadioButton optSell;
        internal RadioButton optBuy;
        internal Button cmdSave;
        internal Button cmdClose;
        internal Button cmdDelete;
        internal TextBox txtSymbol;
        internal Label Label4;
        internal Button cmdDeleteHistory;
        internal ColumnHeader _lvwWatchList_Date;
        internal GroupBox GroupBox1;
        internal RadioButton optStartAfter;
        internal RadioButton optStartBefore;
        internal ComboBox cboPriceLevels;
        internal TextBox txtStrikePrice;
    }
}