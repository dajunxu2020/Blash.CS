using System.IO;
using Newtonsoft.Json;
using WPSNET.Common;

namespace Blash
{
    [Serializable]
    public struct NoteItem
    {
        public string Title;
        public string Text;
    }

    public class JournalNotes
    {
        private Dictionary<string, SortedList<DateTime, NoteItem>> m_JournalTable = new();

        public void SaveNote(string symbol, DateTime noteDate, string noteTitle, string noteText)
        {
            var item = new NoteItem
            {
                Title = noteTitle.Length > 0 ? noteTitle : noteText.Left(64),
                Text  = noteText
            };

            if (!m_JournalTable.TryGetValue(symbol, out var noteList))
            {
                noteList = new SortedList<DateTime, NoteItem>();
                m_JournalTable[symbol] = noteList;
            }

            noteList[noteDate] = item;
        }

        public SortedList<DateTime, NoteItem>? GetNoteList(string symbol) =>
            m_JournalTable.TryGetValue(symbol, out var list) ? list : null;

        public NoteItem GetNote(string symbol, DateTime noteDate)
        {
            if (m_JournalTable.TryGetValue(symbol, out var noteList) &&
                noteList.TryGetValue(noteDate, out var item))
                return item;
            return default;
        }

        public void Save(string notePath)
        {
            string json = JsonConvert.SerializeObject(m_JournalTable, Formatting.Indented);
            File.WriteAllText(notePath, json);
        }

        public void Load(string notePath)
        {
            string json = File.ReadAllText(notePath);
            m_JournalTable = JsonConvert.DeserializeObject<Dictionary<string, SortedList<DateTime, NoteItem>>>(json)
                             ?? new Dictionary<string, SortedList<DateTime, NoteItem>>();
        }
    }
}
