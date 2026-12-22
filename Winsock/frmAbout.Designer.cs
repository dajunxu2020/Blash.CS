using System;
using System.Diagnostics;

namespace Winsock
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class frmAbout : System.Windows.Forms.Form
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAbout));
            cmdClose = new System.Windows.Forms.Button();
            cmdClose.Click += new EventHandler(cmdClose_Click);
            txtAbout = new System.Windows.Forms.TextBox();
            pctLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            SuspendLayout();
            // 
            // cmdClose
            // 
            cmdClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            cmdClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            cmdClose.Location = new System.Drawing.Point(371, 397);
            cmdClose.Name = "cmdClose";
            cmdClose.Size = new System.Drawing.Size(75, 23);
            cmdClose.TabIndex = 3;
            cmdClose.Text = "Close";
            cmdClose.UseVisualStyleBackColor = true;
            // 
            // txtAbout
            // 
            txtAbout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            txtAbout.BackColor = System.Drawing.SystemColors.Control;
            txtAbout.BorderStyle = System.Windows.Forms.BorderStyle.None;
            txtAbout.Location = new System.Drawing.Point(12, 138);
            txtAbout.Multiline = true;
            txtAbout.Name = "txtAbout";
            txtAbout.ReadOnly = true;
            txtAbout.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtAbout.Size = new System.Drawing.Size(434, 253);
            txtAbout.TabIndex = 4;
            txtAbout.Text = resources.GetString("txtAbout.Text");
            // 
            // pctLogo
            // 
            pctLogo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            pctLogo.Image = null;
            pctLogo.Location = new System.Drawing.Point(169, 12);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new System.Drawing.Size(121, 120);
            pctLogo.TabIndex = 5;
            pctLogo.TabStop = false;
            // 
            // frmAbout
            // 
            AcceptButton = cmdClose;
            AutoScaleDimensions = new System.Drawing.SizeF(6.0f, 13.0f);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            CancelButton = cmdClose;
            ClientSize = new System.Drawing.Size(458, 432);
            Controls.Add(pctLogo);
            Controls.Add(txtAbout);
            Controls.Add(cmdClose);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmAbout";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "About Winsock 2007";
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }
        internal System.Windows.Forms.Button cmdClose;
        internal System.Windows.Forms.TextBox txtAbout;
        internal System.Windows.Forms.PictureBox pctLogo;
    }
}