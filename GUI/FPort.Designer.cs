using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DBExt;
using UI;

namespace Blash
{
    public partial class FPort : FormExt
    {

        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                    components.Dispose();
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        private System.ComponentModel.IContainer components;

        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            cmdCancel = new Button();
            cmdCancel.Click += new EventHandler(cmdCancel_Click);
            fraSaved = new GroupBox();
            lvxTrackList = new UI.ListViewEx();
            lvxTrackList.ItemRightClick += lvxTrackList_ItemRightClick;
            _lvwTrackList_Name = new ColumnHeader();
            _lvwTrackList_TD = new ColumnHeader();
            _lvwTrackList_FD = new ColumnHeader();
            _lvwTrackList_TH = new ColumnHeader();
            _lvwTrackList_Bar = new ColumnHeader();
            _lvwTrackList_HiT = new ColumnHeader();
            _lvwTrackList_SPlus = new ColumnHeader();
            _lvwTrackList_PR = new ColumnHeader();
            _lvwTrackList_SigV = new ColumnHeader();
            _lvwTrackList_SigRank = new ColumnHeader();
            _lvwTrackList_SigDiff = new ColumnHeader();
            lblSelCount = new Label();
            tvwTrackLists = new TreeView();
            tvwTrackLists.AfterCheck += new TreeViewEventHandler(tvwTrackLists_AfterCheck);
            tvwTrackLists.ItemDrag += new ItemDragEventHandler(tvwTrackLists_ItemDrag);
            tvwTrackLists.DragEnter += new DragEventHandler(tvwTrackLists_DragEnter);
            tvwTrackLists.DragDrop += new DragEventHandler(tvwTrackLists_DragDrop);
            tvwTrackLists.DragOver += new DragEventHandler(tvwTrackLists_DragOver);
            cmdUpdae = new Button();
            cmdUpdae.Click += new EventHandler(cmdUpdate_Click);
            cboQTPorts = new ComboBox();
            fraSaved.SuspendLayout();
            SuspendLayout();
            // 
            // cmdCancel
            // 
            cmdCancel.Location = new Point(527, 377);
            cmdCancel.Name = "cmdCancel";
            cmdCancel.Size = new Size(123, 28);
            cmdCancel.TabIndex = 6;
            cmdCancel.Text = "Cancel";
            cmdCancel.UseVisualStyleBackColor = true;
            // 
            // fraSaved
            // 
            fraSaved.BackColor = SystemColors.Control;
            fraSaved.Controls.Add(lvxTrackList);
            fraSaved.Controls.Add(lblSelCount);
            fraSaved.ForeColor = SystemColors.ControlText;
            fraSaved.Location = new Point(184, 17);
            fraSaved.Name = "fraSaved";
            fraSaved.RightToLeft = RightToLeft.No;
            fraSaved.Size = new Size(466, 357);
            fraSaved.TabIndex = 8;
            fraSaved.TabStop = false;
            fraSaved.Text = "Track List";
            // 
            // lvxTrackList
            // 
            lvxTrackList.AllowDrop = true;
            lvxTrackList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvxTrackList.BackColor = SystemColors.Window;
            lvxTrackList.Columns.AddRange(new ColumnHeader[] { _lvwTrackList_Name, _lvwTrackList_TD, _lvwTrackList_FD, _lvwTrackList_TH, _lvwTrackList_Bar, _lvwTrackList_HiT, _lvwTrackList_SPlus, _lvwTrackList_PR, _lvwTrackList_SigV, _lvwTrackList_SigRank, _lvwTrackList_SigDiff });
            lvxTrackList.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxTrackList.ForeColor = SystemColors.WindowText;
            lvxTrackList.FullRowSelect = true;
            lvxTrackList.GridLines = true;
            lvxTrackList.HideSelection = false;
            lvxTrackList.LabelEdit = true;
            lvxTrackList.LabelWrap = false;
            lvxTrackList.Location = new Point(6, 19);
            lvxTrackList.Name = "lvxTrackList";
            lvxTrackList.Size = new Size(454, 332);
            lvxTrackList.TabIndex = 4;
            lvxTrackList.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxTrackList.UseCompatibleStateImageBehavior = false;
            lvxTrackList.View = View.Details;
            // 
            // _lvwTrackList_Name
            // 
            _lvwTrackList_Name.Text = "Name";
            _lvwTrackList_Name.Width = 68;
            // 
            // _lvwTrackList_TD
            // 
            _lvwTrackList_TD.DisplayIndex = 5;
            _lvwTrackList_TD.Text = "TD";
            _lvwTrackList_TD.Width = 33;
            // 
            // _lvwTrackList_FD
            // 
            _lvwTrackList_FD.DisplayIndex = 6;
            _lvwTrackList_FD.Text = "FD";
            _lvwTrackList_FD.Width = 34;
            // 
            // _lvwTrackList_TH
            // 
            _lvwTrackList_TH.DisplayIndex = 1;
            _lvwTrackList_TH.Text = "TH";
            _lvwTrackList_TH.TextAlign = HorizontalAlignment.Right;
            _lvwTrackList_TH.Width = 28;
            // 
            // _lvwTrackList_Bar
            // 
            _lvwTrackList_Bar.DisplayIndex = 2;
            _lvwTrackList_Bar.Text = "Bar";
            _lvwTrackList_Bar.TextAlign = HorizontalAlignment.Right;
            _lvwTrackList_Bar.Width = 28;
            // 
            // _lvwTrackList_HiT
            // 
            _lvwTrackList_HiT.DisplayIndex = 3;
            _lvwTrackList_HiT.Text = "HiT";
            _lvwTrackList_HiT.TextAlign = HorizontalAlignment.Right;
            _lvwTrackList_HiT.Width = 29;
            // 
            // _lvwTrackList_SPlus
            // 
            _lvwTrackList_SPlus.DisplayIndex = 4;
            _lvwTrackList_SPlus.Text = "S+";
            _lvwTrackList_SPlus.TextAlign = HorizontalAlignment.Right;
            _lvwTrackList_SPlus.Width = 33;
            // 
            // _lvwTrackList_PR
            // 
            _lvwTrackList_PR.DisplayIndex = 8;
            _lvwTrackList_PR.Text = "PR";
            _lvwTrackList_PR.Width = 31;
            // 
            // _lvwTrackList_SigV
            // 
            _lvwTrackList_SigV.DisplayIndex = 7;
            _lvwTrackList_SigV.Text = "SigV";
            _lvwTrackList_SigV.Width = 40;
            // 
            // _lvwTrackList_SigRank
            // 
            _lvwTrackList_SigRank.Text = "Sig";
            _lvwTrackList_SigRank.TextAlign = HorizontalAlignment.Right;
            _lvwTrackList_SigRank.Width = 27;
            // 
            // _lvwTrackList_SigDiff
            // 
            _lvwTrackList_SigDiff.Text = "Dif";
            _lvwTrackList_SigDiff.Width = 34;
            // 
            // lblSelCount
            // 
            lblSelCount.AutoSize = true;
            lblSelCount.Location = new Point(74, 0);
            lblSelCount.Name = "lblSelCount";
            lblSelCount.Size = new Size(56, 13);
            lblSelCount.TabIndex = 19;
            lblSelCount.Text = "0 selected";
            // 
            // tvwTrackLists
            // 
            tvwTrackLists.AllowDrop = true;
            tvwTrackLists.CheckBoxes = true;
            tvwTrackLists.Location = new Point(12, 21);
            tvwTrackLists.Name = "tvwTrackLists";
            tvwTrackLists.Size = new Size(166, 353);
            tvwTrackLists.TabIndex = 20;
            // 
            // cmdUpdae
            // 
            cmdUpdae.Location = new Point(298, 380);
            cmdUpdae.Name = "cmdUpdae";
            cmdUpdae.Size = new Size(113, 26);
            cmdUpdae.TabIndex = 22;
            cmdUpdae.Text = "Update QT Portfolio";
            cmdUpdae.UseVisualStyleBackColor = true;
            // 
            // cboQTPorts
            // 
            cboQTPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQTPorts.FormattingEnabled = true;
            cboQTPorts.Location = new Point(417, 383);
            cboQTPorts.Name = "cboQTPorts";
            cboQTPorts.Size = new Size(82, 21);
            cboQTPorts.TabIndex = 21;
            // 
            // FPort
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 416);
            Controls.Add(cmdUpdae);
            Controls.Add(cboQTPorts);
            Controls.Add(tvwTrackLists);
            Controls.Add(fraSaved);
            Controls.Add(cmdCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FPort";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QT Portfolio";
            fraSaved.ResumeLayout(false);
            fraSaved.PerformLayout();
            FormClosing += new FormClosingEventHandler(FPort_FormClosing);
            Load += new EventHandler(FPort_Load);
            ResumeLayout(false);
        }

        internal Button cmdCancel;
        internal GroupBox fraSaved;
        internal UI.ListViewEx lvxTrackList;
        internal ColumnHeader _lvwTrackList_Name;
        internal ColumnHeader _lvwTrackList_TH;
        internal ColumnHeader _lvwTrackList_Bar;
        internal ColumnHeader _lvwTrackList_HiT;
        internal ColumnHeader _lvwTrackList_SigRank;
        internal ColumnHeader _lvwTrackList_SPlus;
        internal ColumnHeader _lvwTrackList_TD;
        internal ColumnHeader _lvwTrackList_FD;
        internal ColumnHeader _lvwTrackList_PR;
        internal ColumnHeader _lvwTrackList_SigDiff;
        internal ColumnHeader _lvwTrackList_SigV;
        internal Label lblSelCount;
        internal TreeView tvwTrackLists;
        internal Button cmdUpdae;
        internal ComboBox cboQTPorts;
    }
}
