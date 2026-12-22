using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;

namespace Blash
{
    internal partial class FSplit : Form
    {
        [DebuggerNonUserCode()]
        public FSplit() : base()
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
        public ToolTip ToolTip1;
        public Button cmdAdd;
        public TextBox txtRatioNew;
        public TextBox txtRatioOld;
        public DateTimePicker dtpSplitDate;
        public Label Label3;
        public Label Label1;
        public Label Label2;
        public GroupBox Frame1;
        public Button cmdWeb;
        public Button cmdRetrieve;
        public Button cmdSplit;
        public ColumnHeader _lvwSplits_ColumnHeader_1;
        public ColumnHeader _lvwSplits_ColumnHeader_2;
        public ColumnHeader _lvwSplits_ColumnHeader_3;
        public ListViewEx lvwSplits;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FSplit));
            ToolTip1 = new ToolTip(components);
            Frame1 = new GroupBox();
            cmdAdd = new Button();
            cmdAdd.Click += new EventHandler(cmdAdd_Click);
            txtRatioNew = new TextBox();
            txtRatioOld = new TextBox();
            dtpSplitDate = new DateTimePicker();
            Label3 = new Label();
            Label1 = new Label();
            Label2 = new Label();
            cmdWeb = new Button();
            cmdWeb.Click += new EventHandler(cmdWeb_Click);
            cmdRetrieve = new Button();
            cmdRetrieve.Click += new EventHandler(cmdRetrieve_Click);
            cmdSplit = new Button();
            cmdSplit.Click += new EventHandler(cmdSplit_Click);
            lvwSplits = new UI.ListViewEx();
            _lvwSplits_ColumnHeader_1 = new ColumnHeader();
            _lvwSplits_ColumnHeader_2 = new ColumnHeader();
            _lvwSplits_ColumnHeader_3 = new ColumnHeader();
            Frame1.SuspendLayout();
            SuspendLayout();
            // 
            // Frame1
            // 
            Frame1.BackColor = SystemColors.Control;
            Frame1.Controls.Add(cmdAdd);
            Frame1.Controls.Add(txtRatioNew);
            Frame1.Controls.Add(txtRatioOld);
            Frame1.Controls.Add(dtpSplitDate);
            Frame1.Controls.Add(Label3);
            Frame1.Controls.Add(Label1);
            Frame1.Controls.Add(Label2);
            Frame1.ForeColor = SystemColors.ControlText;
            Frame1.Location = new Point(12, 216);
            Frame1.Name = "Frame1";
            Frame1.RightToLeft = RightToLeft.No;
            Frame1.Size = new Size(221, 85);
            Frame1.TabIndex = 4;
            Frame1.TabStop = false;
            Frame1.Text = "Split";
            // 
            // cmdAdd
            // 
            cmdAdd.BackColor = SystemColors.Control;
            cmdAdd.Cursor = Cursors.Default;
            cmdAdd.ForeColor = SystemColors.ControlText;
            cmdAdd.Location = new Point(128, 56);
            cmdAdd.Name = "cmdAdd";
            cmdAdd.RightToLeft = RightToLeft.No;
            cmdAdd.Size = new Size(81, 21);
            cmdAdd.TabIndex = 11;
            cmdAdd.Text = "Add to table";
            cmdAdd.UseVisualStyleBackColor = false;
            // 
            // txtRatioNew
            // 
            txtRatioNew.AcceptsReturn = true;
            txtRatioNew.BackColor = SystemColors.Window;
            txtRatioNew.Cursor = Cursors.IBeam;
            txtRatioNew.ForeColor = SystemColors.WindowText;
            txtRatioNew.Location = new Point(160, 28);
            txtRatioNew.MaxLength = 0;
            txtRatioNew.Name = "txtRatioNew";
            txtRatioNew.RightToLeft = RightToLeft.No;
            txtRatioNew.Size = new Size(17, 20);
            txtRatioNew.TabIndex = 7;
            txtRatioNew.Text = "1";
            txtRatioNew.TextAlign = HorizontalAlignment.Center;
            // 
            // txtRatioOld
            // 
            txtRatioOld.AcceptsReturn = true;
            txtRatioOld.BackColor = SystemColors.Window;
            txtRatioOld.Cursor = Cursors.IBeam;
            txtRatioOld.ForeColor = SystemColors.WindowText;
            txtRatioOld.Location = new Point(188, 28);
            txtRatioOld.MaxLength = 0;
            txtRatioOld.Name = "txtRatioOld";
            txtRatioOld.RightToLeft = RightToLeft.No;
            txtRatioOld.Size = new Size(17, 20);
            txtRatioOld.TabIndex = 6;
            txtRatioOld.Text = "1";
            txtRatioOld.TextAlign = HorizontalAlignment.Center;
            // 
            // dtpSplitDate
            // 
            dtpSplitDate.CustomFormat = "MMM d/yyyy dddd";
            dtpSplitDate.Format = DateTimePickerFormat.Custom;
            dtpSplitDate.Location = new Point(8, 28);
            dtpSplitDate.Name = "dtpSplitDate";
            dtpSplitDate.Size = new Size(145, 20);
            dtpSplitDate.TabIndex = 5;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.BackColor = SystemColors.Control;
            Label3.Cursor = Cursors.Default;
            Label3.ForeColor = SystemColors.ControlText;
            Label3.Location = new Point(188, 8);
            Label3.Name = "Label3";
            Label3.RightToLeft = RightToLeft.No;
            Label3.Size = new Size(15, 13);
            Label3.TabIndex = 10;
            Label3.Text = "O";
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(164, 8);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(15, 13);
            Label1.TabIndex = 9;
            Label1.Text = "N";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.BackColor = SystemColors.Control;
            Label2.Cursor = Cursors.Default;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Location = new Point(180, 24);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size(10, 13);
            Label2.TabIndex = 8;
            Label2.Text = ":";
            // 
            // cmdWeb
            // 
            cmdWeb.BackColor = SystemColors.Control;
            cmdWeb.Cursor = Cursors.Default;
            cmdWeb.ForeColor = SystemColors.ControlText;
            cmdWeb.Location = new Point(32, 180);
            cmdWeb.Name = "cmdWeb";
            cmdWeb.RightToLeft = RightToLeft.No;
            cmdWeb.Size = new Size(85, 25);
            cmdWeb.TabIndex = 3;
            cmdWeb.Text = "Web";
            cmdWeb.UseVisualStyleBackColor = false;
            // 
            // cmdRetrieve
            // 
            cmdRetrieve.BackColor = SystemColors.Control;
            cmdRetrieve.Cursor = Cursors.Default;
            cmdRetrieve.ForeColor = SystemColors.ControlText;
            cmdRetrieve.Location = new Point(132, 180);
            cmdRetrieve.Name = "cmdRetrieve";
            cmdRetrieve.RightToLeft = RightToLeft.No;
            cmdRetrieve.Size = new Size(85, 25);
            cmdRetrieve.TabIndex = 2;
            cmdRetrieve.Text = "Retrieve";
            cmdRetrieve.UseVisualStyleBackColor = false;
            // 
            // cmdSplit
            // 
            cmdSplit.BackColor = SystemColors.Control;
            cmdSplit.Cursor = Cursors.Default;
            cmdSplit.ForeColor = SystemColors.ControlText;
            cmdSplit.Location = new Point(68, 308);
            cmdSplit.Name = "cmdSplit";
            cmdSplit.RightToLeft = RightToLeft.No;
            cmdSplit.Size = new Size(113, 29);
            cmdSplit.TabIndex = 0;
            cmdSplit.Text = "Save selected";
            cmdSplit.UseVisualStyleBackColor = false;
            // 
            // lvwSplits
            // 
            lvwSplits.BackColor = SystemColors.Window;
            lvwSplits.CheckBoxes = true;
            lvwSplits.Columns.AddRange(new ColumnHeader[] { _lvwSplits_ColumnHeader_1, _lvwSplits_ColumnHeader_2, _lvwSplits_ColumnHeader_3 });
            lvwSplits.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvwSplits.ForeColor = SystemColors.WindowText;
            lvwSplits.FullRowSelect = true;
            lvwSplits.GridLines = true;
            lvwSplits.HideSelection = false;
            lvwSplits.LabelEdit = true;
            lvwSplits.LabelWrap = false;
            lvwSplits.Location = new Point(12, 0);
            lvwSplits.Name = "lvwSplits";
            lvwSplits.Size = new Size(217, 173);
            lvwSplits.TabIndex = 1;
            lvwSplits.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvwSplits.UseCompatibleStateImageBehavior = false;
            lvwSplits.View = View.Details;
            // 
            // _lvwSplits_ColumnHeader_1
            // 
            _lvwSplits_ColumnHeader_1.Text = "Date";
            _lvwSplits_ColumnHeader_1.Width = 89;
            // 
            // _lvwSplits_ColumnHeader_2
            // 
            _lvwSplits_ColumnHeader_2.Text = "New";
            _lvwSplits_ColumnHeader_2.TextAlign = HorizontalAlignment.Center;
            _lvwSplits_ColumnHeader_2.Width = 48;
            // 
            // _lvwSplits_ColumnHeader_3
            // 
            _lvwSplits_ColumnHeader_3.Text = "Old";
            _lvwSplits_ColumnHeader_3.TextAlign = HorizontalAlignment.Center;
            _lvwSplits_ColumnHeader_3.Width = 46;
            // 
            // FSplit
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(244, 352);
            Controls.Add(Frame1);
            Controls.Add(cmdWeb);
            Controls.Add(cmdRetrieve);
            Controls.Add(cmdSplit);
            Controls.Add(lvwSplits);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 30);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FSplit";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Split";
            Frame1.ResumeLayout(false);
            Frame1.PerformLayout();
            Load += new EventHandler(FSplit_Load);
            ResumeLayout(false);

        }
    }
}