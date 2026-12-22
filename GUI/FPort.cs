using System.Data;
using WPSNET.Common;

namespace Blash
{
    public partial class FPort
    {

        private class NodeData
        {
            public int ID { get; }
            public string Name { get; }

            public NodeData(int id, string name)
            {
                ID = id;
                Name = name;
            }
        }

        private DataTable m_MasterTable;
        private bool m_InitList;

        private const int TRACK_HTRENDBARS = 1;
        private const int TRACK_BARS = 2;
        private const int TRACK_HLASTHIT = 3;
        private const int TRACK_SIGNALRANK = 4;
        private const int TRACK_TOTALSTRENGTH = 5;

        public FPort()
        {
            InitializeComponent();
        }

        private void _setupTrackList()
        {
            m_MasterTable = MasterDB.GetDataTable("SELECT * FROM qyStocks WHERE tracktype>0 ORDER BY stock;");
            m_MasterTable.PrimaryKey = new DataColumn[] { m_MasterTable.Columns["id"] };

            lvxTrackList.Items.Clear();

            foreach (TreeNode node in tvwTrackLists.Nodes)
            {
                if (!node.Checked) continue;
                foreach (TreeNode child in node.Nodes)
                {
                    if (!child.Checked) continue;
                    var row = m_MasterTable.Rows.Find(((NodeData)child.Tag).ID);
                    var item = lvxTrackList.Items.Add(row.GetString("stock"));
                    MTools.AddSubItem(item, TRACK_HTRENDBARS, row.GetString("currenttrend01d"));
                    MTools.AddSubItem(item, TRACK_BARS, row.GetString("currenttrend60m"));
                    MTools.AddSubItem(item, TRACK_HLASTHIT, "");
                    MTools.AddSubItem(item, TRACK_SIGNALRANK, "");
                    MTools.AddSubItem(item, TRACK_TOTALSTRENGTH, "");
                    MBlash.SetItemEarnDateColor(item, row);
                }
            }
        }

        private void _updateSelCount()
        {
            int count = 0;
            foreach (TreeNode node in tvwTrackLists.Nodes)
            {
                if (!node.Checked) continue;
                int childCount = 0;
                foreach (TreeNode child in node.Nodes)
                {
                    if (child.Checked)
                    {
                        count++;
                        childCount++;
                    }
                }
                node.Text = _getLabel(((NodeData)node.Tag).Name, childCount, node.Nodes.Count);
            }
            lblSelCount.Text = $"{count} selected";
        }

        private string _getLabel(string name, int selCount, int totalCount) =>
            $"{name} ({selCount}/{totalCount})";

        private void _setupTrackTypes()
        {
            tvwTrackLists.Nodes.Clear();
            var dt = MasterDB.GetDataTable("SELECT track_id, name, count(*) AS num FROM qyTrackStocks GROUP BY track_id, name;");
            foreach (DataRow dr in dt.Rows)
            {
                int trackId = dr.GetInt("track_id");
                string name = dr.GetString("name");
                int num = dr.GetInt("num");
                var node = tvwTrackLists.Nodes.Add(trackId.ToString(), _getLabel(name, 0, num));
                node.Tag = new NodeData(trackId, name);
            }
        }

        private void _setupIssues(TreeNode parentNode, int trackId)
        {
            m_InitList = true;
            var dt = MasterDB.GetDataTable("SELECT id, stock, tracktype FROM tblStocks WHERE tracktype=" + trackId + " ORDER BY stock;");
            foreach (DataRow dr in dt.Rows)
            {
                int id = dr.GetInt("id");
                string stock = dr.GetString("stock");
                var node = parentNode.Nodes.Add($"K{id}", stock);
                node.Tag = new NodeData(id, stock);
                node.Checked = true;
            }
            _updateSelCount();
            m_InitList = false;
        }

        private void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (lvxTrackList.Items.Count == 0)
            {
                MessageBox.Show("No symbols listed");
                return;
            }

            var names = new string[lvxTrackList.Items.Count];
            int i = 0;
            foreach (ListViewItem item in lvxTrackList.Items)
                names[i++] = item.Text;
        }

        private void cmdCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void FPort_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void FPort_Load(object sender, EventArgs e)
        {
            lvxTrackList.ContextMenuStrip = MBlash.g_BlashWin.msContextPopup;
            MBlash.SetupQTPorts(cboQTPorts);
            _setupTrackTypes();
        }

        private void tvwTrackLists_AfterCheck(object sender, TreeViewEventArgs e)
        {
            tvwTrackLists.Enabled = false;
            Cursor = Cursors.WaitCursor;
            if (e.Node.Checked)
            {
                if (e.Node.Parent is null)
                    _setupIssues(e.Node, ((NodeData)e.Node.Tag).ID);
                else
                    _updateSelCount();
            }
            else
            {
                if (e.Node.Level == 0)
                    e.Node.Nodes.Clear();
                _updateSelCount();
            }
            if (!m_InitList)
                _setupTrackList();
            Cursor = Cursors.Default;
            tvwTrackLists.Enabled = true;
        }

        private void tvwTrackLists_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (e.Item is TreeNode node && node.Level == 1)
                tvwTrackLists.DoDragDrop(node.Text, DragDropEffects.Move);
        }

        private void tvwTrackLists_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.Text))
            {
                Activate();
                tvwTrackLists.Select();
                e.Effect = (e.AllowedEffect & DragDropEffects.Move) != 0
                    ? DragDropEffects.Move
                    : (e.AllowedEffect & DragDropEffects.Copy) != 0
                        ? DragDropEffects.Copy
                        : DragDropEffects.None;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void tvwTrackLists_DragDrop(object sender, DragEventArgs e)
        {
            string issueName = e.Data.GetData(DataFormats.Text) as string;
            if (string.IsNullOrEmpty(issueName)) return;

            var node = tvwTrackLists.SelectedNode;
            if (node is null) return;

            MasterDB.UpdateSecurityTrackType(issueName, (short)((NodeData)node.Tag).ID);
        }

        private void tvwTrackLists_DragOver(object sender, DragEventArgs e)
        {
            if ((e.AllowedEffect & (DragDropEffects.Copy | DragDropEffects.Move)) == 0) return;
            var pt = tvwTrackLists.PointToClient(new Point(e.X, e.Y));
            var node = tvwTrackLists.GetNodeAt(pt);
            if (node is not null && node.Level == 0)
                tvwTrackLists.SelectedNode = node;
        }

        private void lvxTrackList_ItemRightClick(ListViewItem item, Point pointObj)
        {
            Form argWinObj = this;
            MBlash.ShowPopupMenu(argWinObj, item.Text);
        }
    }
}
