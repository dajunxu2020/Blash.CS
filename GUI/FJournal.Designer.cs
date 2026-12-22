using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DBExt;
using Stock;
using UI;
using Winsock;

namespace Blash
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class FJournal : Form
    {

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
            _lvwData = new UI.ListViewEx();
            _lvwData.ItemLeftClick += lvwData_ItemLeftClick;
            __lvxJournal_Date = new ColumnHeader();
            __lvxJournal_Note = new ColumnHeader();
            rtbNote = new RichTextBox();
            txtTitle = new TextBox();
            Label1 = new Label();
            cmdSave = new Button();
            cmdSave.Click += new EventHandler(cmdSave_Click);
            cmdClose = new Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            cmdDelete = new Button();
            GroupBox1 = new GroupBox();
            cboFontColor = new ComboBox();
            cmdItalic = new Button();
            cmdUnderline = new Button();
            cmdBold = new Button();
            cmdBold.Click += new EventHandler(cmdBold_Click);
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lvwData
            // 
            _lvwData.Activation = ItemActivation.OneClick;
            _lvwData.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            _lvwData.BackColor = SystemColors.Window;
            _lvwData.Columns.AddRange(new ColumnHeader[] { __lvxJournal_Date, __lvxJournal_Note });
            _lvwData.DefaultSortType = UI.ListViewExSortType.Automatic;
            _lvwData.ForeColor = SystemColors.WindowText;
            _lvwData.FullRowSelect = true;
            _lvwData.GridLines = true;
            _lvwData.HideSelection = false;
            _lvwData.LabelEdit = true;
            _lvwData.LabelWrap = false;
            _lvwData.Location = new Point(12, 12);
            _lvwData.MultiSelect = false;
            _lvwData.Name = "_lvwData";
            _lvwData.Size = new Size(248, 396);
            _lvwData.TabIndex = 1;
            _lvwData.TooltipStyle = UI.ListViewExTooltipStyle.None;
            _lvwData.UseCompatibleStateImageBehavior = false;
            _lvwData.View = View.Details;
            // 
            // _lvxJournal_Date
            // 
            __lvxJournal_Date.Text = "Date";
            __lvxJournal_Date.Width = 61;
            // 
            // _lvxJournal_Note
            // 
            __lvxJournal_Note.Text = "Highlight";
            __lvxJournal_Note.Width = 160;
            // 
            // rtbNote
            // 
            rtbNote.Font = new Font("Courier New", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbNote.Location = new Point(6, 40);
            rtbNote.Name = "rtbNote";
            rtbNote.Size = new Size(299, 289);
            rtbNote.TabIndex = 2;
            rtbNote.Text = "";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(335, 14);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(241, 20);
            txtTitle.TabIndex = 3;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(278, 14);
            Label1.Name = "Label1";
            Label1.Size = new Size(51, 13);
            Label1.TabIndex = 4;
            Label1.Text = "Highlight:";
            // 
            // cmdSave
            // 
            cmdSave.Location = new Point(283, 393);
            cmdSave.Name = "cmdSave";
            cmdSave.Size = new Size(77, 22);
            cmdSave.TabIndex = 6;
            cmdSave.Text = "Save";
            cmdSave.UseVisualStyleBackColor = true;
            // 
            // cmdClose
            // 
            cmdClose.Location = new Point(501, 393);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new Size(85, 22);
            cmdClose.TabIndex = 7;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // cmdDelete
            // 
            cmdDelete.Enabled = false;
            cmdDelete.Location = new Point(372, 393);
            cmdDelete.Name = "cmdDelete";
            cmdDelete.Size = new Size(77, 22);
            cmdDelete.TabIndex = 8;
            cmdDelete.Text = "Delete";
            cmdDelete.UseVisualStyleBackColor = true;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(cboFontColor);
            GroupBox1.Controls.Add(cmdItalic);
            GroupBox1.Controls.Add(cmdUnderline);
            GroupBox1.Controls.Add(cmdBold);
            GroupBox1.Controls.Add(rtbNote);
            GroupBox1.Location = new Point(281, 52);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(311, 335);
            GroupBox1.TabIndex = 9;
            GroupBox1.TabStop = false;
            // 
            // cboFontColor
            // 
            cboFontColor.FormattingEnabled = true;
            cboFontColor.Location = new Point(118, 13);
            cboFontColor.Name = "cboFontColor";
            cboFontColor.Size = new Size(91, 21);
            cboFontColor.TabIndex = 6;
            // 
            // cmdItalic
            // 
            cmdItalic.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
            cmdItalic.Location = new Point(75, 11);
            cmdItalic.Name = "cmdItalic";
            cmdItalic.Size = new Size(24, 23);
            cmdItalic.TabIndex = 5;
            cmdItalic.Text = "I";
            cmdItalic.UseVisualStyleBackColor = true;
            // 
            // cmdUnderline
            // 
            cmdUnderline.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Underline, GraphicsUnit.Point, 0);
            cmdUnderline.Location = new Point(45, 11);
            cmdUnderline.Name = "cmdUnderline";
            cmdUnderline.Size = new Size(24, 23);
            cmdUnderline.TabIndex = 4;
            cmdUnderline.Text = "U";
            cmdUnderline.UseVisualStyleBackColor = true;
            // 
            // cmdBold
            // 
            cmdBold.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmdBold.Location = new Point(15, 11);
            cmdBold.Name = "cmdBold";
            cmdBold.Size = new Size(24, 23);
            cmdBold.TabIndex = 3;
            cmdBold.Text = "B";
            cmdBold.UseVisualStyleBackColor = true;
            // 
            // FJournal
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(603, 420);
            ControlBox = false;
            Controls.Add(GroupBox1);
            Controls.Add(cmdDelete);
            Controls.Add(cmdClose);
            Controls.Add(cmdSave);
            Controls.Add(Label1);
            Controls.Add(txtTitle);
            Controls.Add(_lvwData);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FJournal";
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Journal";
            GroupBox1.ResumeLayout(false);
            Load += new EventHandler(FJournal_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        private UI.ListViewEx _lvwData;

        public virtual UI.ListViewEx lvwData
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _lvwData;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_lvwData != null)
                {
                    _lvwData.ItemLeftClick -= lvwData_ItemLeftClick;
                }

                _lvwData = value;
                if (_lvwData != null)
                {
                    _lvwData.ItemLeftClick += lvwData_ItemLeftClick;
                }
            }
        }
        private ColumnHeader __lvxJournal_Date;

        public virtual ColumnHeader _lvxJournal_Date
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return __lvxJournal_Date;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                __lvxJournal_Date = value;
            }
        }
        private ColumnHeader __lvxJournal_Note;

        public virtual ColumnHeader _lvxJournal_Note
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return __lvxJournal_Note;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                __lvxJournal_Note = value;
            }
        }
        internal RichTextBox rtbNote;
        internal TextBox txtTitle;
        internal Label Label1;
        internal Button cmdSave;
        internal Button cmdClose;
        internal Button cmdDelete;
        internal GroupBox GroupBox1;
        internal Button cmdItalic;
        internal Button cmdUnderline;
        internal Button cmdBold;
        internal ComboBox cboFontColor;
    }
}