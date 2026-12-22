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
    public partial class FTransaction : Form
    {

        // Form overrides dispose to clean up the component list.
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
            txtSymbol = new TextBox();
            Label1 = new Label();
            grpAccount = new GroupBox();
            optAccountAmTrade = new RadioButton();
            optAccountAmTrade.CheckedChanged += new EventHandler(optAccount_CheckedChanged);
            optAccountIB = new RadioButton();
            optAccountIB.CheckedChanged += new EventHandler(optAccount_CheckedChanged);
            grpActions = new GroupBox();
            dtpTransaction = new DateTimePicker();
            optActionSell = new RadioButton();
            _cmdPaste = new Button();
            _cmdPaste.Click += new EventHandler(cmdPaste_Click);
            _cmdCalc = new Button();
            _cmdCalc.Click += new EventHandler(cmdCalc_Click);
            _cmdSaveTrans = new Button();
            _cmdSaveTrans.Click += new EventHandler(cmdSaveTrade_Click);
            optActionBuy = new RadioButton();
            _cmdDelTrans = new Button();
            _cmdDelTrans.Click += new EventHandler(cmdDelTrans_Click);
            _Label18 = new Label();
            nudShares = new NumericUpDown();
            nudShares.ValueChanged += new EventHandler(nudShares_ValueChanged);
            _Label15 = new Label();
            _txtPrice = new TextBox();
            _txtFees = new TextBox();
            _Label19 = new Label();
            _txtNotes = new TextBox();
            _txtDividend = new TextBox();
            _Label3 = new Label();
            _txtPositionID = new TextBox();
            _cmdClose = new Button();
            _cmdClose.Click += new EventHandler(cmdClose_Click);
            GroupBox1 = new GroupBox();
            _cmdSaveDividend = new Button();
            _cmdSaveDividend.Click += new EventHandler(cmdSaveDividend_Click);
            Label2 = new Label();
            _cmdSaveNote = new Button();
            Label4 = new Label();
            txtRefID = new TextBox();
            grpAccount.SuspendLayout();
            grpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudShares).BeginInit();
            GroupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // txtSymbol
            // 
            txtSymbol.Location = new Point(94, 109);
            txtSymbol.Name = "txtSymbol";
            txtSymbol.Size = new Size(61, 20);
            txtSymbol.TabIndex = 0;
            txtSymbol.TextAlign = HorizontalAlignment.Center;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(42, 112);
            Label1.Name = "Label1";
            Label1.Size = new Size(44, 13);
            Label1.TabIndex = 1;
            Label1.Text = "Symbol:";
            Label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // grpAccount
            // 
            grpAccount.Controls.Add(optAccountAmTrade);
            grpAccount.Controls.Add(optAccountIB);
            grpAccount.Location = new Point(18, 12);
            grpAccount.Name = "grpAccount";
            grpAccount.Size = new Size(186, 44);
            grpAccount.TabIndex = 2;
            grpAccount.TabStop = false;
            grpAccount.Text = "Accounts";
            // 
            // optAccountAmTrade
            // 
            optAccountAmTrade.AutoSize = true;
            optAccountAmTrade.Checked = true;
            optAccountAmTrade.Location = new Point(94, 20);
            optAccountAmTrade.Name = "optAccountAmTrade";
            optAccountAmTrade.Size = new Size(79, 17);
            optAccountAmTrade.TabIndex = 1;
            optAccountAmTrade.TabStop = true;
            optAccountAmTrade.Text = "AmeriTrade";
            optAccountAmTrade.UseVisualStyleBackColor = true;
            // 
            // optAccountIB
            // 
            optAccountIB.AutoSize = true;
            optAccountIB.Location = new Point(43, 20);
            optAccountIB.Name = "optAccountIB";
            optAccountIB.Size = new Size(35, 17);
            optAccountIB.TabIndex = 0;
            optAccountIB.Text = "IB";
            optAccountIB.UseVisualStyleBackColor = true;
            // 
            // grpActions
            // 
            grpActions.Controls.Add(Label4);
            grpActions.Controls.Add(txtRefID);
            grpActions.Controls.Add(dtpTransaction);
            grpActions.Controls.Add(optActionSell);
            grpActions.Controls.Add(_cmdPaste);
            grpActions.Controls.Add(_cmdCalc);
            grpActions.Controls.Add(_cmdSaveTrans);
            grpActions.Controls.Add(optActionBuy);
            grpActions.Controls.Add(_cmdDelTrans);
            grpActions.Controls.Add(Label1);
            grpActions.Controls.Add(_Label18);
            grpActions.Controls.Add(txtSymbol);
            grpActions.Controls.Add(nudShares);
            grpActions.Controls.Add(_Label15);
            grpActions.Controls.Add(_txtPrice);
            grpActions.Controls.Add(_txtFees);
            grpActions.Controls.Add(_Label19);
            grpActions.Location = new Point(210, 12);
            grpActions.Name = "grpActions";
            grpActions.Size = new Size(202, 269);
            grpActions.TabIndex = 3;
            grpActions.TabStop = false;
            grpActions.Text = "Transaction";
            // 
            // dtpTransaction
            // 
            dtpTransaction.CustomFormat = "MM/dd/yyyy HH:mm:ss";
            dtpTransaction.Format = DateTimePickerFormat.Custom;
            dtpTransaction.Location = new Point(39, 30);
            dtpTransaction.Name = "dtpTransaction";
            dtpTransaction.Size = new Size(134, 20);
            dtpTransaction.TabIndex = 40;
            // 
            // optActionSell
            // 
            optActionSell.AutoSize = true;
            optActionSell.Location = new Point(101, 56);
            optActionSell.Name = "optActionSell";
            optActionSell.Size = new Size(42, 17);
            optActionSell.TabIndex = 1;
            optActionSell.Text = "Sell";
            optActionSell.UseVisualStyleBackColor = true;
            // 
            // cmdPaste
            // 
            _cmdPaste.BackColor = SystemColors.Control;
            _cmdPaste.Cursor = Cursors.Default;
            _cmdPaste.ForeColor = SystemColors.ControlText;
            _cmdPaste.Location = new Point(94, 0);
            _cmdPaste.Name = "_cmdPaste";
            _cmdPaste.RightToLeft = RightToLeft.No;
            _cmdPaste.Size = new Size(92, 21);
            _cmdPaste.TabIndex = 27;
            _cmdPaste.Text = "Paste AmTD";
            _cmdPaste.UseVisualStyleBackColor = false;
            // 
            // cmdCalc
            // 
            _cmdCalc.BackColor = SystemColors.Control;
            _cmdCalc.Cursor = Cursors.Default;
            _cmdCalc.ForeColor = SystemColors.ControlText;
            _cmdCalc.Location = new Point(142, 190);
            _cmdCalc.Name = "_cmdCalc";
            _cmdCalc.RightToLeft = RightToLeft.No;
            _cmdCalc.Size = new Size(36, 23);
            _cmdCalc.TabIndex = 39;
            _cmdCalc.Text = "Calc";
            _cmdCalc.UseVisualStyleBackColor = false;
            // 
            // cmdSaveTrans
            // 
            _cmdSaveTrans.BackColor = SystemColors.Control;
            _cmdSaveTrans.Cursor = Cursors.Default;
            _cmdSaveTrans.ForeColor = SystemColors.ControlText;
            _cmdSaveTrans.Location = new Point(109, 229);
            _cmdSaveTrans.Name = "_cmdSaveTrans";
            _cmdSaveTrans.RightToLeft = RightToLeft.No;
            _cmdSaveTrans.Size = new Size(57, 23);
            _cmdSaveTrans.TabIndex = 32;
            _cmdSaveTrans.Text = "Add";
            _cmdSaveTrans.UseVisualStyleBackColor = false;
            // 
            // optActionBuy
            // 
            optActionBuy.AutoSize = true;
            optActionBuy.Checked = true;
            optActionBuy.Location = new Point(43, 56);
            optActionBuy.Name = "optActionBuy";
            optActionBuy.Size = new Size(43, 17);
            optActionBuy.TabIndex = 0;
            optActionBuy.TabStop = true;
            optActionBuy.Text = "Buy";
            optActionBuy.UseVisualStyleBackColor = true;
            // 
            // cmdDelTrans
            // 
            _cmdDelTrans.BackColor = SystemColors.Control;
            _cmdDelTrans.Cursor = Cursors.Default;
            _cmdDelTrans.ForeColor = SystemColors.ControlText;
            _cmdDelTrans.Location = new Point(46, 229);
            _cmdDelTrans.Name = "_cmdDelTrans";
            _cmdDelTrans.RightToLeft = RightToLeft.No;
            _cmdDelTrans.Size = new Size(57, 23);
            _cmdDelTrans.TabIndex = 30;
            _cmdDelTrans.Text = "Delete";
            _cmdDelTrans.UseVisualStyleBackColor = false;
            // 
            // Label18
            // 
            _Label18.AutoSize = true;
            _Label18.BackColor = SystemColors.Control;
            _Label18.Cursor = Cursors.Default;
            _Label18.ForeColor = SystemColors.ControlText;
            _Label18.Location = new Point(43, 166);
            _Label18.Name = "_Label18";
            _Label18.RightToLeft = RightToLeft.No;
            _Label18.Size = new Size(43, 13);
            _Label18.TabIndex = 33;
            _Label18.Text = "Shares:";
            _Label18.TextAlign = ContentAlignment.MiddleRight;
            // 
            // nudShares
            // 
            nudShares.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudShares.Location = new Point(94, 164);
            nudShares.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudShares.Name = "nudShares";
            nudShares.Size = new Size(61, 20);
            nudShares.TabIndex = 4;
            nudShares.TextAlign = HorizontalAlignment.Center;
            nudShares.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // Label15
            // 
            _Label15.AutoSize = true;
            _Label15.BackColor = SystemColors.Control;
            _Label15.Cursor = Cursors.Default;
            _Label15.ForeColor = SystemColors.ControlText;
            _Label15.Location = new Point(52, 138);
            _Label15.Name = "_Label15";
            _Label15.RightToLeft = RightToLeft.No;
            _Label15.Size = new Size(34, 13);
            _Label15.TabIndex = 26;
            _Label15.Text = "Price:";
            _Label15.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPrice
            // 
            _txtPrice.AcceptsReturn = true;
            _txtPrice.BackColor = SystemColors.Window;
            _txtPrice.Cursor = Cursors.IBeam;
            _txtPrice.ForeColor = SystemColors.WindowText;
            _txtPrice.Location = new Point(94, 135);
            _txtPrice.MaxLength = 0;
            _txtPrice.Name = "_txtPrice";
            _txtPrice.RightToLeft = RightToLeft.No;
            _txtPrice.Size = new Size(61, 20);
            _txtPrice.TabIndex = 25;
            _txtPrice.TextAlign = HorizontalAlignment.Center;
            // 
            // txtFees
            // 
            _txtFees.AcceptsReturn = true;
            _txtFees.BackColor = SystemColors.Window;
            _txtFees.Cursor = Cursors.IBeam;
            _txtFees.ForeColor = SystemColors.WindowText;
            _txtFees.Location = new Point(94, 192);
            _txtFees.MaxLength = 0;
            _txtFees.Name = "_txtFees";
            _txtFees.RightToLeft = RightToLeft.No;
            _txtFees.Size = new Size(42, 20);
            _txtFees.TabIndex = 28;
            _txtFees.Text = "9.99";
            _txtFees.TextAlign = HorizontalAlignment.Right;
            // 
            // Label19
            // 
            _Label19.AutoSize = true;
            _Label19.BackColor = SystemColors.Control;
            _Label19.Cursor = Cursors.Default;
            _Label19.ForeColor = SystemColors.ControlText;
            _Label19.Location = new Point(52, 195);
            _Label19.Name = "_Label19";
            _Label19.RightToLeft = RightToLeft.No;
            _Label19.Size = new Size(33, 13);
            _Label19.TabIndex = 29;
            _Label19.Text = "Fees:";
            _Label19.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNotes
            // 
            _txtNotes.AcceptsReturn = true;
            _txtNotes.BackColor = SystemColors.Window;
            _txtNotes.Cursor = Cursors.IBeam;
            _txtNotes.ForeColor = SystemColors.WindowText;
            _txtNotes.Location = new Point(18, 79);
            _txtNotes.MaxLength = 127;
            _txtNotes.Multiline = true;
            _txtNotes.Name = "_txtNotes";
            _txtNotes.RightToLeft = RightToLeft.No;
            _txtNotes.ScrollBars = ScrollBars.Vertical;
            _txtNotes.Size = new Size(186, 72);
            _txtNotes.TabIndex = 31;
            // 
            // txtDividend
            // 
            _txtDividend.AcceptsReturn = true;
            _txtDividend.BackColor = SystemColors.ButtonFace;
            _txtDividend.Cursor = Cursors.IBeam;
            _txtDividend.ForeColor = SystemColors.WindowText;
            _txtDividend.Location = new Point(64, 28);
            _txtDividend.MaxLength = 0;
            _txtDividend.Name = "_txtDividend";
            _txtDividend.RightToLeft = RightToLeft.No;
            _txtDividend.Size = new Size(41, 20);
            _txtDividend.TabIndex = 36;
            // 
            // Label3
            // 
            _Label3.AutoSize = true;
            _Label3.BackColor = SystemColors.Control;
            _Label3.Cursor = Cursors.Default;
            _Label3.ForeColor = SystemColors.ControlText;
            _Label3.Location = new Point(6, 31);
            _Label3.Name = "_Label3";
            _Label3.RightToLeft = RightToLeft.No;
            _Label3.Size = new Size(52, 13);
            _Label3.TabIndex = 35;
            _Label3.Text = "Dividend:";
            _Label3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPositionID
            // 
            _txtPositionID.AcceptsReturn = true;
            _txtPositionID.BackColor = SystemColors.Window;
            _txtPositionID.Cursor = Cursors.IBeam;
            _txtPositionID.ForeColor = SystemColors.GrayText;
            _txtPositionID.Location = new Point(64, 0);
            _txtPositionID.MaxLength = 0;
            _txtPositionID.Name = "_txtPositionID";
            _txtPositionID.ReadOnly = true;
            _txtPositionID.RightToLeft = RightToLeft.No;
            _txtPositionID.Size = new Size(41, 20);
            _txtPositionID.TabIndex = 37;
            _txtPositionID.Text = "0000";
            _txtPositionID.TextAlign = HorizontalAlignment.Center;
            // 
            // cmdClose
            // 
            _cmdClose.BackColor = SystemColors.Control;
            _cmdClose.Cursor = Cursors.Default;
            _cmdClose.ForeColor = SystemColors.ControlText;
            _cmdClose.Location = new Point(331, 287);
            _cmdClose.Name = "_cmdClose";
            _cmdClose.RightToLeft = RightToLeft.No;
            _cmdClose.Size = new Size(81, 25);
            _cmdClose.TabIndex = 38;
            _cmdClose.Text = "Close";
            _cmdClose.UseVisualStyleBackColor = false;
            // 
            // GroupBox1
            // 
            GroupBox1.Controls.Add(_cmdSaveDividend);
            GroupBox1.Controls.Add(_Label3);
            GroupBox1.Controls.Add(_txtDividend);
            GroupBox1.Controls.Add(_txtPositionID);
            GroupBox1.Location = new Point(18, 195);
            GroupBox1.Name = "GroupBox1";
            GroupBox1.Size = new Size(186, 54);
            GroupBox1.TabIndex = 40;
            GroupBox1.TabStop = false;
            GroupBox1.Text = "Position:";
            // 
            // cmdSaveDividend
            // 
            _cmdSaveDividend.BackColor = SystemColors.Control;
            _cmdSaveDividend.Cursor = Cursors.Default;
            _cmdSaveDividend.ForeColor = SystemColors.ControlText;
            _cmdSaveDividend.Location = new Point(117, 25);
            _cmdSaveDividend.Name = "_cmdSaveDividend";
            _cmdSaveDividend.RightToLeft = RightToLeft.No;
            _cmdSaveDividend.Size = new Size(56, 23);
            _cmdSaveDividend.TabIndex = 39;
            _cmdSaveDividend.Text = "Update";
            _cmdSaveDividend.UseVisualStyleBackColor = false;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(15, 63);
            Label2.Name = "Label2";
            Label2.Size = new Size(111, 13);
            Label2.TabIndex = 41;
            Label2.Text = "Note: (max 127 chars)";
            Label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cmdSaveNote
            // 
            _cmdSaveNote.BackColor = SystemColors.Control;
            _cmdSaveNote.Cursor = Cursors.Default;
            _cmdSaveNote.ForeColor = SystemColors.ControlText;
            _cmdSaveNote.Location = new Point(135, 157);
            _cmdSaveNote.Name = "_cmdSaveNote";
            _cmdSaveNote.RightToLeft = RightToLeft.No;
            _cmdSaveNote.Size = new Size(56, 23);
            _cmdSaveNote.TabIndex = 42;
            _cmdSaveNote.Text = "Save";
            _cmdSaveNote.UseVisualStyleBackColor = false;
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Location = new Point(48, 85);
            Label4.Name = "Label4";
            Label4.Size = new Size(38, 13);
            Label4.TabIndex = 42;
            Label4.Text = "RefID:";
            Label4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtRefID
            // 
            txtRefID.Location = new Point(95, 82);
            txtRefID.Name = "txtRefID";
            txtRefID.Size = new Size(61, 20);
            txtRefID.TabIndex = 41;
            txtRefID.TextAlign = HorizontalAlignment.Center;
            // 
            // FTransaction
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 324);
            Controls.Add(_cmdSaveNote);
            Controls.Add(Label2);
            Controls.Add(GroupBox1);
            Controls.Add(_cmdClose);
            Controls.Add(grpActions);
            Controls.Add(grpAccount);
            Controls.Add(_txtNotes);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FTransaction";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Transaction Editor";
            grpAccount.ResumeLayout(false);
            grpAccount.PerformLayout();
            grpActions.ResumeLayout(false);
            grpActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudShares).EndInit();
            GroupBox1.ResumeLayout(false);
            GroupBox1.PerformLayout();
            Load += new EventHandler(FTransaction_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal TextBox txtSymbol;
        internal Label Label1;
        internal GroupBox grpAccount;
        internal RadioButton optAccountAmTrade;
        internal RadioButton optAccountIB;
        internal GroupBox grpActions;
        internal RadioButton optActionSell;
        internal RadioButton optActionBuy;
        internal NumericUpDown nudShares;
        private TextBox _txtPrice;

        public virtual TextBox txtPrice
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _txtPrice;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _txtPrice = value;
            }
        }
        private Label _Label15;

        public virtual Label Label15
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _Label15;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _Label15 = value;
            }
        }
        private TextBox _txtFees;

        public virtual TextBox txtFees
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _txtFees;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _txtFees = value;
            }
        }
        private Button _cmdPaste;

        public virtual Button cmdPaste
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdPaste;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdPaste != null)
                {
                    _cmdPaste.Click -= cmdPaste_Click;
                }

                _cmdPaste = value;
                if (_cmdPaste != null)
                {
                    _cmdPaste.Click += cmdPaste_Click;
                }
            }
        }
        private Label _Label19;

        public virtual Label Label19
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _Label19;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _Label19 = value;
            }
        }
        private Button _cmdSaveTrans;

        public virtual Button cmdSaveTrans
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdSaveTrans;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdSaveTrans != null)
                {
                    _cmdSaveTrans.Click -= cmdSaveTrade_Click;
                }

                _cmdSaveTrans = value;
                if (_cmdSaveTrans != null)
                {
                    _cmdSaveTrans.Click += cmdSaveTrade_Click;
                }
            }
        }
        private TextBox _txtNotes;

        public virtual TextBox txtNotes
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _txtNotes;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _txtNotes = value;
            }
        }
        private Button _cmdDelTrans;

        public virtual Button cmdDelTrans
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdDelTrans;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdDelTrans != null)
                {
                    _cmdDelTrans.Click -= cmdDelTrans_Click;
                }

                _cmdDelTrans = value;
                if (_cmdDelTrans != null)
                {
                    _cmdDelTrans.Click += cmdDelTrans_Click;
                }
            }
        }
        private Label _Label18;

        public virtual Label Label18
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _Label18;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _Label18 = value;
            }
        }
        private TextBox _txtDividend;

        public virtual TextBox txtDividend
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _txtDividend;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _txtDividend = value;
            }
        }
        private Label _Label3;

        public virtual Label Label3
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _Label3;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _Label3 = value;
            }
        }
        private TextBox _txtPositionID;

        public virtual TextBox txtPositionID
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _txtPositionID;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _txtPositionID = value;
            }
        }
        private Button _cmdClose;

        public virtual Button cmdClose
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdClose;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdClose != null)
                {
                    _cmdClose.Click -= cmdClose_Click;
                }

                _cmdClose = value;
                if (_cmdClose != null)
                {
                    _cmdClose.Click += cmdClose_Click;
                }
            }
        }
        private Button _cmdCalc;

        public virtual Button cmdCalc
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdCalc;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdCalc != null)
                {
                    _cmdCalc.Click -= cmdCalc_Click;
                }

                _cmdCalc = value;
                if (_cmdCalc != null)
                {
                    _cmdCalc.Click += cmdCalc_Click;
                }
            }
        }
        internal GroupBox GroupBox1;
        private Button _cmdSaveDividend;

        public virtual Button cmdSaveDividend
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdSaveDividend;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                if (_cmdSaveDividend != null)
                {
                    _cmdSaveDividend.Click -= cmdSaveDividend_Click;
                }

                _cmdSaveDividend = value;
                if (_cmdSaveDividend != null)
                {
                    _cmdSaveDividend.Click += cmdSaveDividend_Click;
                }
            }
        }
        internal DateTimePicker dtpTransaction;
        internal Label Label2;
        private Button _cmdSaveNote;

        public virtual Button cmdSaveNote
        {
            [MethodImpl(MethodImplOptions.Synchronized)]
            get
            {
                return _cmdSaveNote;
            }

            [MethodImpl(MethodImplOptions.Synchronized)]
            set
            {
                _cmdSaveNote = value;
            }
        }
        internal Label Label4;
        internal TextBox txtRefID;
    }
}