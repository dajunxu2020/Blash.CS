using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

namespace Blash
{
    public partial class FJournal : Form
    {
        private JournalNotes m_JournalData;
        private string m_Symbol;

        public FJournal()
        {
            InitializeComponent();
            m_JournalData = new JournalNotes();
        }

        private string _getJournalPath() => @"D:\Data\Blash\journal.xml";

        private void _setupJournals(string symbol)
        {
            lvwData.Items.Clear();

            string path = _getJournalPath();
            string text;

            if (!File.Exists(path))
            {
                text = DateTime.Now.Date.ToString("MM/dd/yy");
                lvwData.Items.Add(text, text, "");
                return;
            }

            m_JournalData.Load(path);
            var noteList = m_JournalData.GetNoteList(symbol);
            if (noteList is null) return;

            if (!noteList.ContainsKey(DateTime.Now.Date))
            {
                text = DateTime.Now.Date.ToString("MM/dd/yy");
                lvwData.Items.Add(text, text, "");
            }

            foreach (DateTime d in noteList.Keys)
            {
                text = d.ToString("MM/dd/yy");
                var note = (NoteItem)noteList[d];
                var item = d == DateTime.Now.Date
                    ? lvwData.Items.Insert(0, text, text, "")
                    : lvwData.Items.Insert(1, text, text, "");
                MTools.AddSubItem(item, 1, note.Title);
            }

            lvwData.Items[0].Selected = true;
            _setItem(DateTime.Now.Date);
        }

        private void _setItem(DateTime d)
        {
            var note = m_JournalData.GetNote(m_Symbol, d);
            txtTitle.Text = note.Title;
            rtbNote.Text  = note.Text;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Symbol
        {
            get => m_Symbol;
            set { m_Symbol = value; _setupJournals(value); }
        }

        private void FJournal_Load(object sender, EventArgs e) { }

        private void cmdSave_Click(object sender, EventArgs e)
        {
            var item = lvwData.SelectedItems[0];
            var d = DateTime.Parse(item.Text);
            m_JournalData.SaveNote(Symbol, d, txtTitle.Text, rtbNote.Text);
            m_JournalData.Save(_getJournalPath());
        }

        private void cmdClose_Click(object sender, EventArgs e) => Close();

        private void cmdBold_Click(object sender, EventArgs e) { }

        private void lvwData_ItemLeftClick(ListViewItem item, ListViewItem.ListViewSubItem subItem)
        {
            _setItem(DateTime.Parse(item.Text));
        }
    }
}
