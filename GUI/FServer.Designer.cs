using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using UI;
using Winsock;

namespace Blash
{
    public partial class FServer : Form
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
            components = new System.ComponentModel.Container();
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FServer));
            cmdStart = new Button();
            cmdStart.Click += new EventHandler(cmdStart_Click);
            cmdStop = new Button();
            cmdStop.Click += new EventHandler(cmdStop_Click);
            Label1 = new Label();
            lblCount = new Label();
            Label2 = new Label();
            lblPort = new Label();
            cmdToggle = new Button();
            cmdToggle.Click += new EventHandler(cmdToggle_Click);
            wskListen = new Winsock.Winsock();
            wskListen.ConnectionRequest += wskListen_ConnectionRequest;
            wskListen.StateChanged += wskListen_StateChanged;
            wskListen.ErrorReceived += wskListen_OnErrorReceived;
            tmrStats = new System.Windows.Forms.Timer(components);
            tmrStats.Tick += new EventHandler(tmrStats_Tick);
            splitContainer = new SplitContainer();
            lvxSessions = new UI.ListViewEx();
            _sessionID = new ColumnHeader();
            _sessionHost = new ColumnHeader();
            _sessionPort = new ColumnHeader();
            _sessionStart = new ColumnHeader();
            _sessionDuration = new ColumnHeader();
            _sessionSent = new ColumnHeader();
            _sessionRecv = new ColumnHeader();
            _sessionError = new ColumnHeader();
            _sessionProgress = new ColumnHeader();
            lvxLog = new UI.ListViewEx();
            _logDateTime = new ColumnHeader();
            _logSessionId = new ColumnHeader();
            _logDescription = new ColumnHeader();
            lblData = new Label();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // cmdStart
            // 
            cmdStart.Location = new Point(6, 12);
            cmdStart.Name = "cmdStart";
            cmdStart.Size = new Size(75, 23);
            cmdStart.TabIndex = 0;
            cmdStart.Text = "Start";
            cmdStart.UseVisualStyleBackColor = true;
            // 
            // cmdStop
            // 
            cmdStop.Location = new Point(97, 12);
            cmdStop.Name = "cmdStop";
            cmdStop.Size = new Size(75, 23);
            cmdStop.TabIndex = 1;
            cmdStop.Text = "Stop";
            cmdStop.UseVisualStyleBackColor = true;
            // 
            // Label1
            // 
            Label1.AutoSize = true;
            Label1.Location = new Point(305, 17);
            Label1.Name = "Label1";
            Label1.Size = new Size(69, 13);
            Label1.TabIndex = 2;
            Label1.Text = "Connections:";
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(380, 17);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(13, 13);
            lblCount.TabIndex = 3;
            lblCount.Text = "0";
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Location = new Point(188, 17);
            Label2.Name = "Label2";
            Label2.Size = new Size(74, 13);
            Label2.TabIndex = 5;
            Label2.Text = "Listening Port:";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(259, 17);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(31, 13);
            lblPort.TabIndex = 6;
            lblPort.Text = "7766";
            // 
            // cmdToggle
            // 
            cmdToggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmdToggle.Location = new Point(607, 7);
            cmdToggle.Name = "cmdToggle";
            cmdToggle.Size = new Size(75, 23);
            cmdToggle.TabIndex = 7;
            cmdToggle.Text = "Show Blash";
            cmdToggle.UseVisualStyleBackColor = true;
            // 
            // wskListen
            // 
            wskListen.BufferSize = 1024;
            wskListen.Compression = Winsock.WinsockCompression.Modes.Never;
            wskListen.LegacySupport = false;
            wskListen.LocalPort = 8080;
            wskListen.MaxPendingConnections = 1;
            wskListen.Protocol = Winsock.WinsockProtocols.Tcp;
            wskListen.RemoteHost = "localhost";
            wskListen.RemotePort = 8080;
            // 
            // tmrStats
            // 
            tmrStats.Enabled = true;
            tmrStats.Interval = 1000;
            // 
            // splitContainer
            // 
            splitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            splitContainer.Location = new Point(7, 41);
            splitContainer.Name = "splitContainer";
            splitContainer.Orientation = Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(lvxSessions);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(lvxLog);
            splitContainer.Size = new Size(675, 272);
            splitContainer.SplitterDistance = 82;
            splitContainer.TabIndex = 9;
            // 
            // lvxSessions
            // 
            lvxSessions.Columns.AddRange(new ColumnHeader[] { _sessionID, _sessionHost, _sessionPort, _sessionStart, _sessionDuration, _sessionSent, _sessionRecv, _sessionError, _sessionProgress });
            lvxSessions.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxSessions.Dock = DockStyle.Fill;
            lvxSessions.HideSelection = false;
            lvxSessions.Location = new Point(0, 0);
            lvxSessions.Name = "lvxSessions";
            lvxSessions.Size = new Size(675, 82);
            lvxSessions.TabIndex = 9;
            lvxSessions.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxSessions.UseCompatibleStateImageBehavior = false;
            lvxSessions.View = View.Details;
            // 
            // _sessionID
            // 
            _sessionID.Text = "Session";
            _sessionID.Width = 53;
            // 
            // _sessionHost
            // 
            _sessionHost.Text = "Host";
            _sessionHost.Width = 100;
            // 
            // _sessionPort
            // 
            _sessionPort.Text = "Port";
            _sessionPort.Width = 40;
            // 
            // _sessionStart
            // 
            _sessionStart.Text = "Start";
            _sessionStart.TextAlign = HorizontalAlignment.Center;
            _sessionStart.Width = 90;
            // 
            // _sessionDuration
            // 
            _sessionDuration.Text = "Duration";
            _sessionDuration.TextAlign = HorizontalAlignment.Center;
            // 
            // _sessionSent
            // 
            _sessionSent.Text = "Sent";
            _sessionSent.TextAlign = HorizontalAlignment.Right;
            _sessionSent.Width = 40;
            // 
            // _sessionRecv
            // 
            _sessionRecv.Text = "Recv";
            _sessionRecv.TextAlign = HorizontalAlignment.Right;
            _sessionRecv.Width = 40;
            // 
            // _sessionError
            // 
            _sessionError.Text = "Error";
            _sessionError.TextAlign = HorizontalAlignment.Center;
            _sessionError.Width = 40;
            // 
            // _sessionProgress
            // 
            _sessionProgress.Text = "Progress";
            _sessionProgress.Width = 172;
            // 
            // lvxLog
            // 
            lvxLog.Columns.AddRange(new ColumnHeader[] { _logDateTime, _logSessionId, _logDescription });
            lvxLog.DefaultSortType = UI.ListViewExSortType.Automatic;
            lvxLog.Dock = DockStyle.Fill;
            lvxLog.FullRowSelect = true;
            lvxLog.Location = new Point(0, 0);
            lvxLog.Name = "lvxLog";
            lvxLog.ShowItemToolTips = true;
            lvxLog.Size = new Size(675, 186);
            lvxLog.TabIndex = 5;
            lvxLog.TooltipStyle = UI.ListViewExTooltipStyle.None;
            lvxLog.UseCompatibleStateImageBehavior = false;
            lvxLog.View = View.Details;
            // 
            // _logDateTime
            // 
            _logDateTime.Text = "Date/Time";
            _logDateTime.Width = 103;
            // 
            // _logSessionId
            // 
            _logSessionId.Text = "Session";
            _logSessionId.TextAlign = HorizontalAlignment.Center;
            _logSessionId.Width = 55;
            // 
            // _logDescription
            // 
            _logDescription.Text = "Description";
            _logDescription.Width = 475;
            // 
            // lblData
            // 
            lblData.AutoSize = true;
            lblData.Location = new Point(417, 17);
            lblData.Name = "lblData";
            lblData.Size = new Size(48, 13);
            lblData.TabIndex = 10;
            lblData.Text = "DB Date";
            // 
            // FServer
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 321);
            Controls.Add(lblData);
            Controls.Add(splitContainer);
            Controls.Add(cmdToggle);
            Controls.Add(lblPort);
            Controls.Add(Label2);
            Controls.Add(lblCount);
            Controls.Add(Label1);
            Controls.Add(cmdStop);
            Controls.Add(cmdStart);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FServer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BLASH Server";
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            splitContainer.ResumeLayout(false);
            FormClosing += new FormClosingEventHandler(FServer_FormClosing);
            Load += new EventHandler(FServer_Load);
            ResumeLayout(false);
            PerformLayout();

        }
        internal Winsock.Winsock wskListen;
        internal Button cmdStart;
        internal Button cmdStop;
        internal Label Label1;
        internal Label lblCount;
        internal Label Label2;
        internal Label lblPort;
        internal Button cmdToggle;
        internal System.Windows.Forms.Timer tmrStats;
        internal SplitContainer splitContainer;
        internal UI.ListViewEx lvxSessions;
        internal ColumnHeader _sessionID;
        internal ColumnHeader _sessionHost;
        internal ColumnHeader _sessionPort;
        internal ColumnHeader _sessionStart;
        internal ColumnHeader _sessionDuration;
        internal ColumnHeader _sessionSent;
        internal ColumnHeader _sessionRecv;
        internal ColumnHeader _sessionError;
        internal ColumnHeader _sessionProgress;
        internal UI.ListViewEx lvxLog;
        internal ColumnHeader _logDateTime;
        internal ColumnHeader _logSessionId;
        internal ColumnHeader _logDescription;
        internal Label lblData;
    }
}