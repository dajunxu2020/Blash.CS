using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using UI;

namespace Blash
{
    internal partial class FNew
    {
        #region Windows Form Designer generated code 
        [DebuggerNonUserCode()]
        public FNew() : base()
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
        public Button cmdRetrieve;
        public CheckBox chkClose;
        public Button cmdProfile;
        public ComboBox cboIndustries;
        public ComboBox cboSectors;
        public XDateRange xdrDownload;
        public Button cmdAdd;
        public TextBox txtName;
        public Label Label3;
        public Label Label2;
        public Label Label1;
        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FNew));
            cmdRetrieve = new Button();
            cmdRetrieve.Click += new EventHandler(cmdRetrieve_Click);
            chkClose = new CheckBox();
            cmdProfile = new Button();
            cmdProfile.Click += new EventHandler(cmdProfile_Click);
            cboIndustries = new ComboBox();
            cboSectors = new ComboBox();
            cboSectors.SelectedIndexChanged += new EventHandler(cboSectors_SelectedIndexChanged);
            xdrDownload = new UI.XDateRange();
            cmdAdd = new Button();
            cmdAdd.Click += new EventHandler(cmdAdd_Click);
            txtName = new TextBox();
            txtName.KeyPress += new KeyPressEventHandler(txtName_KeyPress);
            txtName.TextChanged += new EventHandler(txtName_TextChanged);
            Label3 = new Label();
            Label2 = new Label();
            Label1 = new Label();
            txtID = new TextBox();
            Label4 = new Label();
            cboIntraSource = new ComboBox();
            cboDailySource = new ComboBox();
            Label5 = new Label();
            Label6 = new Label();
            GroupBox1 = new GroupBox();
            GroupBox2 = new GroupBox();
            GroupBox1.SuspendLayout();
            GroupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // cmdRetrieve
            // 
            cmdRetrieve.BackColor = SystemColors.Control;
            cmdRetrieve.Cursor = Cursors.Default;
            cmdRetrieve.ForeColor = SystemColors.ControlText;
            cmdRetrieve.Location = new Point(131, 30);
            cmdRetrieve.Name = "cmdRetrieve";
            cmdRetrieve.RightToLeft = RightToLeft.No;
            cmdRetrieve.Size = new Size(55, 21);
            cmdRetrieve.TabIndex = 11;
            cmdRetrieve.Text = "Check";
            cmdRetrieve.UseVisualStyleBackColor = false;
            // 
            // chkClose
            // 
            chkClose.BackColor = SystemColors.Control;
            chkClose.Checked = true;
            chkClose.CheckState = CheckState.Checked;
            chkClose.Cursor = Cursors.Default;
            chkClose.ForeColor = SystemColors.ControlText;
            chkClose.Location = new Point(82, 399);
            chkClose.Name = "chkClose";
            chkClose.RightToLeft = RightToLeft.No;
            chkClose.Size = new Size(82, 21);
            chkClose.TabIndex = 10;
            chkClose.Text = "Close";
            chkClose.UseVisualStyleBackColor = false;
            // 
            // cmdProfile
            // 
            cmdProfile.BackColor = SystemColors.Control;
            cmdProfile.Cursor = Cursors.Default;
            cmdProfile.ForeColor = SystemColors.ControlText;
            cmdProfile.Location = new Point(192, 30);
            cmdProfile.Name = "cmdProfile";
            cmdProfile.RightToLeft = RightToLeft.No;
            cmdProfile.Size = new Size(55, 21);
            cmdProfile.TabIndex = 8;
            cmdProfile.Text = "Profile";
            cmdProfile.UseVisualStyleBackColor = false;
            // 
            // cboIndustries
            // 
            cboIndustries.BackColor = SystemColors.Window;
            cboIndustries.Cursor = Cursors.Default;
            cboIndustries.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIndustries.ForeColor = SystemColors.WindowText;
            cboIndustries.Location = new Point(78, 121);
            cboIndustries.Name = "cboIndustries";
            cboIndustries.RightToLeft = RightToLeft.No;
            cboIndustries.Size = new Size(169, 21);
            cboIndustries.TabIndex = 2;
            // 
            // cboSectors
            // 
            cboSectors.BackColor = SystemColors.Window;
            cboSectors.Cursor = Cursors.Default;
            cboSectors.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSectors.ForeColor = SystemColors.WindowText;
            cboSectors.Location = new Point(78, 89);
            cboSectors.Name = "cboSectors";
            cboSectors.RightToLeft = RightToLeft.No;
            cboSectors.Size = new Size(169, 21);
            cboSectors.TabIndex = 1;
            // 
            // xdrDownload
            // 
            xdrDownload.BegDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrDownload.Caption = "Select Date";
            xdrDownload.EndDate = new DateTime(2007, 6, 3, 0, 0, 0, 0);
            xdrDownload.Location = new Point(74, 311);
            xdrDownload.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            xdrDownload.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            xdrDownload.Name = "xdrDownload";
            xdrDownload.Size = new Size(189, 69);
            xdrDownload.TabIndex = 3;
            // 
            // cmdAdd
            // 
            cmdAdd.BackColor = SystemColors.Control;
            cmdAdd.Cursor = Cursors.Default;
            cmdAdd.ForeColor = SystemColors.ControlText;
            cmdAdd.Location = new Point(170, 399);
            cmdAdd.Name = "cmdAdd";
            cmdAdd.RightToLeft = RightToLeft.No;
            cmdAdd.Size = new Size(73, 25);
            cmdAdd.TabIndex = 4;
            cmdAdd.Text = "Add";
            cmdAdd.UseVisualStyleBackColor = false;
            // 
            // txtName
            // 
            txtName.AcceptsReturn = true;
            txtName.BackColor = SystemColors.Window;
            txtName.Cursor = Cursors.IBeam;
            txtName.ForeColor = SystemColors.WindowText;
            txtName.Location = new Point(78, 30);
            txtName.MaxLength = 8;
            txtName.Name = "txtName";
            txtName.RightToLeft = RightToLeft.No;
            txtName.Size = new Size(45, 20);
            txtName.TabIndex = 0;
            txtName.TextAlign = HorizontalAlignment.Center;
            txtName.WordWrap = false;
            // 
            // Label3
            // 
            Label3.AutoSize = true;
            Label3.BackColor = SystemColors.Control;
            Label3.Cursor = Cursors.Default;
            Label3.ForeColor = SystemColors.ControlText;
            Label3.Location = new Point(25, 124);
            Label3.Name = "Label3";
            Label3.RightToLeft = RightToLeft.No;
            Label3.Size = new Size(47, 13);
            Label3.TabIndex = 7;
            Label3.Text = "Industry:";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.BackColor = SystemColors.Control;
            Label2.Cursor = Cursors.Default;
            Label2.ForeColor = SystemColors.ControlText;
            Label2.Location = new Point(30, 93);
            Label2.Name = "Label2";
            Label2.RightToLeft = RightToLeft.No;
            Label2.Size = new Size(41, 13);
            Label2.TabIndex = 6;
            Label2.Text = "Sector:";
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.BackColor = SystemColors.Control;
            Label1.Cursor = Cursors.Default;
            Label1.ForeColor = SystemColors.ControlText;
            Label1.Location = new Point(34, 34);
            Label1.Name = "Label1";
            Label1.RightToLeft = RightToLeft.No;
            Label1.Size = new Size(38, 13);
            Label1.TabIndex = 5;
            Label1.Text = "Name:";
            // 
            // txtID
            // 
            txtID.AcceptsReturn = true;
            txtID.BackColor = SystemColors.Window;
            txtID.Cursor = Cursors.IBeam;
            txtID.ForeColor = SystemColors.WindowText;
            txtID.Location = new Point(78, 63);
            txtID.MaxLength = 0;
            txtID.Name = "txtID";
            txtID.RightToLeft = RightToLeft.No;
            txtID.Size = new Size(45, 20);
            txtID.TabIndex = 12;
            txtID.TextAlign = HorizontalAlignment.Center;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.BackColor = SystemColors.Control;
            Label4.Cursor = Cursors.Default;
            Label4.ForeColor = SystemColors.ControlText;
            Label4.Location = new Point(47, 66);
            Label4.Name = "Label4";
            Label4.RightToLeft = RightToLeft.No;
            Label4.Size = new Size(21, 13);
            Label4.TabIndex = 13;
            Label4.Text = "ID:";
            // 
            // cboIntraSource
            // 
            cboIntraSource.BackColor = SystemColors.Window;
            cboIntraSource.Cursor = Cursors.Default;
            cboIntraSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cboIntraSource.ForeColor = SystemColors.WindowText;
            cboIntraSource.Location = new Point(72, 64);
            cboIntraSource.Name = "cboIntraSource";
            cboIntraSource.RightToLeft = RightToLeft.No;
            cboIntraSource.Size = new Size(175, 21);
            cboIntraSource.TabIndex = 15;
            // 
            // cboDailySource
            // 
            cboDailySource.BackColor = SystemColors.Window;
            cboDailySource.Cursor = Cursors.Default;
            cboDailySource.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDailySource.ForeColor = SystemColors.WindowText;
            cboDailySource.Location = new Point(72, 32);
            cboDailySource.Name = "cboDailySource";
            cboDailySource.RightToLeft = RightToLeft.No;
            cboDailySource.Size = new Size(175, 21);
            cboDailySource.TabIndex = 14;
            // 
            // Label5
            // 
            Label5.AutoSize = true;
            Label5.BackColor = SystemColors.Control;
            Label5.Cursor = Cursors.Default;
            Label5.ForeColor = SystemColors.ControlText;
            Label5.Location = new Point(19, 67);
            Label5.Name = "Label5";
            Label5.RightToLeft = RightToLeft.No;
            Label5.Size = new Size(48, 13);
            Label5.TabIndex = 17;
            Label5.Text = "Intraday:";
            // 
            // Label6
            // 
            Label6.AutoSize = true;
            Label6.BackColor = SystemColors.Control;
            Label6.Cursor = Cursors.Default;
            Label6.ForeColor = SystemColors.ControlText;
            Label6.Location = new Point(24, 36);
            Label6.Name = "Label6";
            Label6.RightToLeft = RightToLeft.No;
            Label6.Size = new Size(33, 13);
            Label6.TabIndex = 16;
            Label6.Text = "Daily:";
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(cboDailySource);
            GroupBox1.Controls.Add(cboIntraSource);
            GroupBox1.Controls.Add(Label6);
            GroupBox1.Controls.Add(Label5);
            GroupBox1.Location = new Point(24, 186);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(270, 106);
            GroupBox1.TabIndex = 18;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Data Sources";
            // 
            // GroupBox2
            // 
            GroupBox2.Controls.Add(txtID);
            GroupBox2.Controls.Add(Label1);
            GroupBox2.Controls.Add(Label2);
            GroupBox2.Controls.Add(Label4);
            GroupBox2.Controls.Add(Label3);
            GroupBox2.Controls.Add(cmdRetrieve);
            GroupBox2.Controls.Add(txtName);
            GroupBox2.Controls.Add(cboSectors);
            GroupBox2.Controls.Add(cmdProfile);
            GroupBox2.Controls.Add(cboIndustries);
            GroupBox2.Location = new Point(24, 12);
            GroupBox2.Name = "GroupBox2";
            GroupBox2.Size = new Size(270, 168);
            GroupBox2.TabIndex = 19;
            GroupBox2.TabStop = false;
            GroupBox2.Text = "Security";
            // 
            // FNew
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(312, 463);
            Controls.Add(GroupBox2);
            Controls.Add(GroupBox1);
            Controls.Add(chkClose);
            Controls.Add(xdrDownload);
            Controls.Add(cmdAdd);
            Cursor = Cursors.Default;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Location = new Point(3, 22);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FNew";
            RightToLeft = RightToLeft.No;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add New...";
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            GroupBox2.ResumeLayout(false);
            GroupBox2.PerformLayout();
            Load += new EventHandler(FNew_Load);
            FormClosed += new FormClosedEventHandler(FNew_FormClosed);
            ResumeLayout(false);

        }
        public TextBox txtID;
        public Label Label4;
        public ComboBox cboIntraSource;
        public ComboBox cboDailySource;
        public Label Label5;
        public Label Label6;
        internal GroupBox GroupBox1;
        internal GroupBox GroupBox2;
        #endregion
    }
}