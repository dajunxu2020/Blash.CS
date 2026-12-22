using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Stock;
using UI;

namespace Blash
{
    internal partial class FDownload
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FDownload() : base()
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
        public Label Label4;
        public Label Label1;
        public GroupBox Frame3;
        public ComboBox cboDestinations;
        public ComboBox cboSources;
        public Label Label3;
        public Label Label2;
        public GroupBox Frame2;
        public RadioButton _optQuoteType_1;
        public RadioButton _optQuoteType_0;
        public GroupBox Frame1;
        public Button cmdCancel;
        public Button cmdOK;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FDownload));
            Frame3 = new GroupBox();
            dtpEndDate = new DateTimePicker();
            dtpBegDate = new DateTimePicker();
            Label4 = new Label();
            Label1 = new Label();
            Frame2 = new GroupBox();
            cboDestinations = new ComboBox();
            cboSources = new ComboBox();
            cboSources.SelectedIndexChanged += new EventHandler(cboSources_SelectedIndexChanged);
            Label3 = new Label();
            Label2 = new Label();
            Frame1 = new GroupBox();
            _optQuoteType_1 = new RadioButton();
            _optQuoteType_1.CheckedChanged += new EventHandler(_optQuoteType_1_CheckedChanged);
            _optQuoteType_0 = new RadioButton();
            _optQuoteType_0.CheckedChanged += new EventHandler(_optQuoteType_1_CheckedChanged);
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            cmdOK = new Button();
            cmdOK.Click += new EventHandler(cmdOK_Click);
            GroupBox1 = new GroupBox();
            chkFrom = new CheckBox();
            dtpCheckDate = new DateTimePicker();
            optMissingDate3 = new RadioButton();
            optMissingDate3.CheckedChanged += new EventHandler(optMissingDate3_CheckedChanged);
            optMissingDate1 = new RadioButton();
            optMissingDate1.CheckedChanged += new EventHandler(optMissingDate1_CheckedChanged);
            chkDate = new CheckBox();
            optMissingDate2 = new RadioButton();
            optMissingDate2.CheckedChanged += new EventHandler(optMissingDate2_CheckedChanged);
            Frame3.SuspendLayout();
            Frame2.SuspendLayout();
            Frame1.SuspendLayout();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Frame3
            // 
            Frame3.BackColor = SystemColors.Control;
            Frame3.Controls.Add(dtpEndDate);
            Frame3.Controls.Add(dtpBegDate);
            Frame3.Controls.Add(Label4);
            Frame3.Controls.Add(Label1);
            Frame3.ForeColor = SystemColors.ControlText;
            Frame3.Location = new Point(37, 279);
            Frame3.Name = "Frame3";
            Frame3.RightToLeft = RightToLeft.No;
            Frame3.Size = new Size(265, 97);
            Frame3.TabIndex = 10;
            Frame3.TabStop = false;
            Frame3.Text = "Date Range";
            // 
            // dtpEndDate
            // 
            dtpEndDate.CustomFormat = "MMM d/yyyy dddd";
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(96, 60);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(145, 20);
            dtpEndDate.TabIndex = 16;
            // 
            // dtpBegDate
            // 
            dtpBegDate.CustomFormat = "MMM d/yyyy dddd";
            dtpBegDate.Format = DateTimePickerFormat.Custom;
            dtpBegDate.Location = new Point(96, 28);
            dtpBegDate.Name = "dtpBegDate";
            dtpBegDate.Size = new Size(145, 20);
            dtpBegDate.TabIndex = 15;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.BackColor = SystemColors.Control;
            Label4.Cursor = Cursors.Default;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Location = new Point(36, 60);
            Label4.Name = "Label4";
            Label4.RightToLeft = RightToLeft.No;
            Label4.Size = new Size(55, 13);
            Label4.TabIndex = 14;
            Label4.Text = "End Date:";
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(32, 32);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(58, 13);
            Label1.TabIndex = 12;
            Label1.Text = "Start Date:";
            // 
            // Frame2
            // 
            Frame2.BackColor = SystemColors.Control;
            Frame2.Controls.Add(cboDestinations);
            Frame2.Controls.Add(cboSources);
            Frame2.Controls.Add(Label3);
            Frame2.Controls.Add(Label2);
            Frame2.ForeColor = SystemColors.ControlText;
            Frame2.Location = new Point(37, 192);
            Frame2.Name = "Frame2";
            Frame2.RightToLeft = RightToLeft.No;
            Frame2.Size = new Size(265, 81);
            Frame2.TabIndex = 5;
            Frame2.TabStop = false;
            Frame2.Text = "Data Sites";
            // 
            // cboDestinations
            // 
            cboDestinations.BackColor = SystemColors.Window;
            cboDestinations.Cursor = Cursors.Default;
            cboDestinations.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDestinations.ForeColor = SystemColors.WindowText;
            cboDestinations.Location = new Point(96, 52);
            cboDestinations.Name = "cboDestinations";
            cboDestinations.RightToLeft = RightToLeft.No;
            cboDestinations.Size = new Size(145, 21);
            cboDestinations.TabIndex = 8;
            // 
            // cboSources
            // 
            cboSources.BackColor = SystemColors.Window;
            cboSources.Cursor = Cursors.Default;
            cboSources.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSources.ForeColor = SystemColors.WindowText;
            cboSources.Location = new Point(96, 20);
            cboSources.Name = "cboSources";
            cboSources.RightToLeft = RightToLeft.No;
            cboSources.Size = new Size(145, 21);
            cboSources.TabIndex = 6;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.BackColor = SystemColors.Control;
            Label3.Cursor = Cursors.Default;
            Label3.ForeColor = SystemColors.ControlText;
            Label3.Location = new Point(28, 52);
            Label3.Name = "Label3";
            Label3.RightToLeft = RightToLeft.No;
            Label3.Size = new Size(63, 13);
            Label3.TabIndex = 9;
            Label3.Text = "Destination:";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.BackColor = SystemColors.Control;
            Label2.Cursor = Cursors.Default;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Location = new Point(46, 24);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size(44, 13);
            Label2.TabIndex = 7;
            Label2.Text = "Source:";
            // 
            // Frame1
            // 
            Frame1.BackColor = SystemColors.Control;
            Frame1.Controls.Add(_optQuoteType_1);
            Frame1.Controls.Add(_optQuoteType_0);
            Frame1.ForeColor = SystemColors.ControlText;
            Frame1.Location = new Point(37, 133);
            Frame1.Name = "Frame1";
            Frame1.RightToLeft = RightToLeft.No;
            Frame1.Size = new Size(265, 53);
            Frame1.TabIndex = 2;
            Frame1.TabStop = false;
            Frame1.Text = "Data Types";
            // 
            // _optQuoteType_1
            // 
            _optQuoteType_1.BackColor = SystemColors.Control;
            _optQuoteType_1.Cursor = Cursors.Default;
            _optQuoteType_1.ForeColor = SystemColors.ControlText;
            _optQuoteType_1.Location = new Point(148, 24);
            _optQuoteType_1.Name = "_optQuoteType_1";
            _optQuoteType_1.RightToLeft = RightToLeft.No;
            _optQuoteType_1.Size = new Size(53, 17);
            _optQuoteType_1.TabIndex = 4;
            _optQuoteType_1.Text = "Daily";
            _optQuoteType_1.UseVisualStyleBackColor = false;
            // 
            // _optQuoteType_0
            // 
            _optQuoteType_0.BackColor = SystemColors.Control;
            _optQuoteType_0.Checked = true;
            _optQuoteType_0.Cursor = Cursors.Default;
            _optQuoteType_0.ForeColor = SystemColors.ControlText;
            _optQuoteType_0.Location = new Point(68, 24);
            _optQuoteType_0.Name = "_optQuoteType_0";
            _optQuoteType_0.RightToLeft = RightToLeft.No;
            _optQuoteType_0.Size = new Size(69, 17);
            _optQuoteType_0.TabIndex = 3;
            _optQuoteType_0.TabStop = true;
            _optQuoteType_0.Text = "Intraday";
            _optQuoteType_0.UseVisualStyleBackColor = false;
            // 
            // cmdCancel
            // 
            cmdCancel.BackColor = SystemColors.Control;
            cmdCancel.Cursor = Cursors.Default;
            cmdCancel.ForeColor = SystemColors.ControlText;
            cmdCancel.Location = new Point(180, 405);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.RightToLeft = RightToLeft.No;
            cmdCancel.Size = new Size(81, 25);
            cmdCancel.TabIndex = 1;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = false;
            // 
            // cmdOK
            // 
            cmdOK.BackColor = SystemColors.Control;
            cmdOK.Cursor = Cursors.Default;
            cmdOK.ForeColor = SystemColors.ControlText;
            cmdOK.Location = new Point(92, 405);
            cmdOK.Name = "cmdOK";
            cmdOK.RightToLeft = RightToLeft.No;
            cmdOK.Size = new Size(81, 25);
            cmdOK.TabIndex = 0;
            cmdOK.Text = "OK";
            cmdOK.UseVisualStyleBackColor = false;
            // 
            // GroupBox1
            // 
            GroupBox1.BackColor = SystemColors.Control;
            GroupBox1.Controls.Add(optMissingDate2);
            GroupBox1.Controls.Add(chkFrom);
            GroupBox1.Controls.Add(dtpCheckDate);
            GroupBox1.Controls.Add(optMissingDate3);
            GroupBox1.Controls.Add(optMissingDate1);
            GroupBox1.ForeColor = SystemColors.ControlText;
            GroupBox1.Location = new Point(37, 12);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.RightToLeft = RightToLeft.No;
            GroupBox1.Size = new Size(269, 115);
            GroupBox1.TabIndex = 11;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Data Options";
            // 
            // chkFrom
            // 
            chkFrom.AutoSize = true;
            chkFrom.Checked = true;
            chkFrom.CheckState = CheckState.Checked;
            chkFrom.Location = new Point(99, 72);
            chkFrom.Name = "chkFrom";
            chkFrom.Size = new Size(49, 17);
            chkFrom.TabIndex = 17;
            chkFrom.Text = "From";
            chkFrom.UseVisualStyleBackColor = true;
            // 
            // dtpCheckDate
            // 
            dtpCheckDate.CustomFormat = "MMM d/yyyy";
            dtpCheckDate.Format = DateTimePickerFormat.Custom;
            dtpCheckDate.Location = new Point(154, 72);
            dtpCheckDate.Name = "dtpCheckDate";
            dtpCheckDate.Size = new Size(93, 20);
            dtpCheckDate.TabIndex = 16;
            // 
            // optMissingDate3
            // 
            optMissingDate3.BackColor = SystemColors.Control;
            optMissingDate3.Cursor = Cursors.Default;
            optMissingDate3.ForeColor = SystemColors.ControlText;
            optMissingDate3.Location = new Point(5, 66);
            optMissingDate3.Name = "optMissingDate3";
            optMissingDate3.RightToLeft = RightToLeft.No;
            optMissingDate3.Size = new Size(88, 23);
            optMissingDate3.TabIndex = 4;
            optMissingDate3.Text = "Missing";
            optMissingDate3.UseVisualStyleBackColor = false;
            // 
            // optMissingDate1
            // 
            optMissingDate1.BackColor = SystemColors.Control;
            optMissingDate1.Checked = true;
            optMissingDate1.Cursor = Cursors.Default;
            optMissingDate1.ForeColor = SystemColors.ControlText;
            optMissingDate1.Location = new Point(5, 20);
            optMissingDate1.Name = "optMissingDate1";
            optMissingDate1.RightToLeft = RightToLeft.No;
            optMissingDate1.Size = new Size(69, 17);
            optMissingDate1.TabIndex = 3;
            optMissingDate1.Text = "Regular";
            optMissingDate1.UseVisualStyleBackColor = false;
            // 
            // chkDate
            // 
            chkDate.AutoSize = true;
            chkDate.Checked = true;
            chkDate.CheckState = CheckState.Checked;
            chkDate.Location = new Point(37, 382);
            chkDate.Name = "chkDate";
            chkDate.Size = new Size(83, 17);
            chkDate.TabIndex = 12;
            chkDate.Text = "Check Date";
            chkDate.UseVisualStyleBackColor = true;
            // 
            // optMissingDate2
            // 
            optMissingDate2.BackColor = SystemColors.Control;
            optMissingDate2.Cursor = Cursors.Default;
            optMissingDate2.ForeColor = SystemColors.ControlText;
            optMissingDate2.Location = new Point(6, 43);
            optMissingDate2.Name = "optMissingDate2";
            optMissingDate2.RightToLeft = RightToLeft.No;
            optMissingDate2.Size = new Size(89, 17);
            optMissingDate2.TabIndex = 18;
            optMissingDate2.Text = "Redownload";
            optMissingDate2.UseVisualStyleBackColor = false;
            // 
            // FDownload
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(319, 442);
            Controls.Add(chkDate);
            Controls.Add(GroupBox1);
            Controls.Add(Frame3);
            Controls.Add(Frame2);
            Controls.Add(Frame1);
            Controls.Add(cmdCancel);
            Controls.Add(cmdOK);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 30);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FDownload";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Download Data";
            Frame3.ResumeLayout(false);
            Frame3.PerformLayout();
            Frame2.ResumeLayout(false);
            Frame2.PerformLayout();
            Frame1.ResumeLayout(false);
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            Load += new EventHandler(FDownload_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal DateTimePicker dtpBegDate;
        internal DateTimePicker dtpEndDate;
        public GroupBox GroupBox1;
        public RadioButton optMissingDate3;
        public RadioButton optMissingDate1;
        internal CheckBox chkDate;
        internal DateTimePicker dtpCheckDate;
        internal CheckBox chkFrom;
        public RadioButton optMissingDate2;
        #endregion
    }
}