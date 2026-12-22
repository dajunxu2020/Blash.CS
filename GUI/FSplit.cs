using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Stock;
using UI;
using WPSNET.Common;

namespace Blash
{
    internal partial class FSplit
    {
        private string m_Symbol;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Stock
        {
            get => m_Symbol;
            set
            {
                m_Symbol = value;
                Text = $"Split: {value}";
                _setupSplits();
            }
        }

        private void _setupSplits()
        {
            lvwSplits.Items.Clear();
            var dt = MasterDB.GetDataTable($"SELECT * FROM tblSplits WHERE stock={m_Symbol.Quote1()} ORDER BY dateint;");
            foreach (DataRow dr in dt.Rows)
                _addItem(dr.Value<DateTime>("date", DateTime.MinValue), (short)dr.GetInt("newint"), (short)dr.GetInt("oldint"), false);
        }

        private void _addItem(DateTime splitDate, short newInt, short oldInt, bool newItem)
        {
            var item = lvwSplits.Items.Add($"K{lvwSplits.Items.Count}", splitDate.ToString("dd-MMM-yy"), "");
            MTools.AddSubItem(item, 1, newInt.ToString());
            MTools.AddSubItem(item, 2, oldInt.ToString());
            item.BackColor = newItem ? Color.Yellow : Color.White;
            item.Checked   = newItem;
        }

        private void cmdAdd_Click(object sender, EventArgs e)
        {
            if (_findItem(dtpSplitDate.Value.Date))
            {
                MessageBox.Show("Split date already exists");
                return;
            }
            _addItem(dtpSplitDate.Value.Date, short.Parse(txtRatioNew.Text), short.Parse(txtRatioOld.Text), true);
        }

        private void cmdRetrieve_Click(object sender, EventArgs e)
        {
            using (new WPSNET.UI.WaitCursor())
            {
                var mp = (XmlMap)DataSites.GetDataProvider(DataSite.Yahoo).GetInfo("SPLITS", m_Symbol);
                if (mp is null || mp.Count == 0)
                {
                    MessageBox.Show("No split data found.");
                    return;
                }

                var minDate  = Markets.GetCalendar("USA").MinDate;
                var splitData = mp.GetNodes("item");
                foreach (var node in splitData)
                {
                    var splitDate = DateTime.Parse(node.GetValue("DATE").ToString());
                    if (!_findItem(splitDate) && splitDate >= minDate)
                        _addItem(splitDate, short.Parse(node.GetValue("NEW").ToString()), short.Parse(node.GetValue("OLD").ToString()), true);
                }
            }
        }

        private bool _findItem(DateTime itemDate)
        {
            foreach (ListViewItem item in lvwSplits.Items)
            {
                if (DateTime.TryParse(item.Text, out var d) && d == itemDate)
                    return true;
            }
            return false;
        }

        private void _addSplit(DateTime splitDate, short newInt, short oldInt)
        {
            if (oldInt == newInt)
            {
                MessageBox.Show("Split ratio can't be 1");
                return;
            }
            MasterDB.AddSplit(m_Symbol, splitDate, newInt, oldInt);
        }

        private void cmdSplit_Click(object sender, EventArgs e)
        {
            try
            {
                short count = 0;
                foreach (ListViewItem item in lvwSplits.Items)
                {
                    if (item.Checked)
                    {
                        _addSplit(DateTime.Parse(item.Text), short.Parse(item.SubItems[1].Text), short.Parse(item.SubItems[2].Text));
                        count++;
                    }
                }
                MBlash.g_Log.WriteMsg($"Added {count} splits for {m_Symbol.Quote1()}");
                MessageBox.Show($"{count} splits added");
                Close();
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cmdWeb_Click(object sender, EventArgs e)
        {
            MTools.OpenHtmInBrowser(DpYahoo.GetSplitPageURL(m_Symbol));
        }

        private void FSplit_Load(object sender, EventArgs e)
        {
            dtpSplitDate.Value = DateTime.Now.Date;
        }
    }
}