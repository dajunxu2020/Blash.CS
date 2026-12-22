using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using Stock;

namespace Blash
{
    internal partial class FMarketDates
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FMarketDates() : base()
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
        }
        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool Disposing)
        {
            if (Disposing)
            {
                if (components is not null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(Disposing);
        }
        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;
        public Button cmdSave;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var ListViewItem1 = new ListViewItem("");
            var ListViewItem2 = new ListViewItem("");
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FMarketDates));
            cmdSave = new Button();
            cmdSave.Click += new EventHandler(cmdSave_Click);
            mcMarketDates = new MonthCalendar();
            mcMarketDates.DateChanged += new DateRangeEventHandler(mvMarketDates_DateChanged);
            lvwHolidays = new ListView();
            ColumnHeader1 = new ColumnHeader();
            ColumnHeader2 = new ColumnHeader();
            ColumnHeader3 = new ColumnHeader();
            chkShowYear = new CheckBox();
            chkShowYear.CheckedChanged += new EventHandler(chkShowYear_CheckedChanged);
            chkSaveHolidays = new CheckBox();
            cboCountries = new ComboBox();
            cboCountries.SelectedIndexChanged += new EventHandler(cboCountries_SelectedIndexChanged);
            cmdDownload = new Button();
            cmdDownload.Click += new EventHandler(cmdDownload_Click);
            Label1 = new Label();
            cmdSkip = new Button();
            cmdSkip.Click += new EventHandler(cmdSkip_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            SuspendLayout();
            // 
            // cmdSave
            // 
            cmdSave.BackColor = SystemColors.Control;
            cmdSave.Cursor = Cursors.Default;
            cmdSave.ForeColor = SystemColors.ControlText;
            cmdSave.Location = new Point(458, 307);
            cmdSave.Margin = new Padding(4, 4, 4, 4);
            cmdSave.Name = "cmdSave";
            cmdSave.RightToLeft = RightToLeft.No;
            cmdSave.Size = new Size(85, 31);
            cmdSave.TabIndex = 1;
            cmdSave.Text = "Save";
            cmdSave.UseVisualStyleBackColor = false;
            // 
            // mcMarketDates
            // 
            mcMarketDates.BackColor = Color.Ivory;
            mcMarketDates.Location = new Point(365, 60);
            mcMarketDates.Margin = new Padding(12, 11, 12, 11);
            mcMarketDates.MaxSelectionCount = 5;
            mcMarketDates.Name = "mcMarketDates";
            mcMarketDates.ShowTodayCircle = false;
            mcMarketDates.ShowWeekNumbers = true;
            mcMarketDates.TabIndex = 2;
            // 
            // lvwHolidays
            // 
            lvwHolidays.Columns.AddRange(new ColumnHeader[] { ColumnHeader1, ColumnHeader2, ColumnHeader3 });
            lvwHolidays.Items.AddRange(new ListViewItem[] { ListViewItem1, ListViewItem2 });
            lvwHolidays.Location = new Point(16, 60);
            lvwHolidays.Margin = new Padding(4, 4, 4, 4);
            lvwHolidays.Name = "lvwHolidays";
            lvwHolidays.Size = new Size(332, 207);
            lvwHolidays.TabIndex = 3;
            lvwHolidays.UseCompatibleStateImageBehavior = false;
            lvwHolidays.View = View.Details;
            // 
            // ColumnHeader1
            // 
            ColumnHeader1.Text = "Name";
            ColumnHeader1.Width = 132;
            // 
            // ColumnHeader2
            // 
            ColumnHeader2.Text = "Day";
            ColumnHeader2.Width = 37;
            // 
            // ColumnHeader3
            // 
            ColumnHeader3.Text = "Date";
            ColumnHeader3.Width = 72;
            // 
            // chkShowYear
            // 
            chkShowYear.AutoSize = true;
            chkShowYear.Location = new Point(22, 313);
            chkShowYear.Margin = new Padding(4, 4, 4, 4);
            chkShowYear.Name = "chkShowYear";
            chkShowYear.Size = new Size(98, 21);
            chkShowYear.TabIndex = 4;
            chkShowYear.Text = "Show Year";
            chkShowYear.UseVisualStyleBackColor = true;
            // 
            // chkSaveHolidays
            // 
            chkSaveHolidays.AutoSize = true;
            chkSaveHolidays.Location = new Point(228, 313);
            chkSaveHolidays.Margin = new Padding(4, 4, 4, 4);
            chkSaveHolidays.Name = "chkSaveHolidays";
            chkSaveHolidays.Size = new Size(120, 21);
            chkSaveHolidays.TabIndex = 5;
            chkSaveHolidays.Text = "Save Holidays";
            chkSaveHolidays.UseVisualStyleBackColor = true;
            // 
            // cboCountries
            // 
            cboCountries.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCountries.FormattingEnabled = true;
            cboCountries.Location = new Point(88, 14);
            cboCountries.Margin = new Padding(4, 4, 4, 4);
            cboCountries.Name = "cboCountries";
            cboCountries.Size = new Size(87, 24);
            cboCountries.TabIndex = 6;
            // 
            // cmdDownload
            // 
            cmdDownload.BackColor = SystemColors.Control;
            cmdDownload.Cursor = Cursors.Default;
            cmdDownload.ForeColor = SystemColors.ControlText;
            cmdDownload.Location = new Point(184, 12);
            cmdDownload.Margin = new Padding(4, 4, 4, 4);
            cmdDownload.Name = "cmdDownload";
            cmdDownload.RightToLeft = RightToLeft.No;
            cmdDownload.Size = new Size(165, 26);
            cmdDownload.TabIndex = 7;
            cmdDownload.Text = "Download History Date";
            cmdDownload.UseVisualStyleBackColor = false;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(19, 17);
            Label1.Margin = new Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new Size(61, 17);
            Label1.TabIndex = 8;
            Label1.Text = "Country:";
            // 
            // cmdSkip
            // 
            cmdSkip.BackColor = SystemColors.Control;
            cmdSkip.Cursor = Cursors.Default;
            cmdSkip.ForeColor = SystemColors.ControlText;
            cmdSkip.Location = new Point(365, 307);
            cmdSkip.Margin = new Padding(4, 4, 4, 4);
            cmdSkip.Name = "cmdSkip";
            cmdSkip.RightToLeft = RightToLeft.No;
            cmdSkip.Size = new Size(85, 31);
            cmdSkip.TabIndex = 9;
            cmdSkip.Text = "Skip";
            cmdSkip.UseVisualStyleBackColor = false;
            // 
            // cmdClose
            // 
            cmdClose.BackColor = SystemColors.Control;
            cmdClose.Cursor = Cursors.Default;
            cmdClose.ForeColor = SystemColors.ControlText;
            cmdClose.Location = new Point(562, 307);
            cmdClose.Margin = new Padding(4, 4, 4, 4);
            cmdClose.Name = "cmdClose";
            cmdClose.RightToLeft = RightToLeft.No;
            cmdClose.Size = new Size(88, 31);
            cmdClose.TabIndex = 10;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = false;
            // 
            // FMarketDates
            // 
            AutoScaleDimensions = new SizeF(8.0f, 16.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(707, 380);
            ControlBox = false;
            Controls.Add(cmdClose);
            Controls.Add(cmdSkip);
            Controls.Add(Label1);
            Controls.Add(cmdDownload);
            Controls.Add(cboCountries);
            Controls.Add(chkSaveHolidays);
            Controls.Add(chkShowYear);
            Controls.Add(lvwHolidays);
            Controls.Add(mcMarketDates);
            Controls.Add(cmdSave);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 25);
            Margin = new Padding(4, 4, 4, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FMarketDates";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Market Dates";
            Load += new EventHandler(FMarketDates_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal MonthCalendar mcMarketDates;
        internal ListView lvwHolidays;
        internal ColumnHeader ColumnHeader1;
        internal ColumnHeader ColumnHeader2;
        internal ColumnHeader ColumnHeader3;
        internal CheckBox chkShowYear;
        internal CheckBox chkSaveHolidays;
        internal ComboBox cboCountries;
        public Button cmdDownload;
        internal Label Label1;
        public Button cmdSkip;
        public Button cmdClose;
        #endregion
    }
}