namespace Blash
{
    public class VbListItem
    {
        private string m_ItemText;
        private int m_ItemData;

        public VbListItem(string Text, int Data)
        {
            m_ItemText = Text;
            m_ItemData = Data;
        }

        public string ItemText
        {
            set
            {
                m_ItemText = value;
            }
            get
            {
                return m_ItemText;
            }
        }

        public int ItemData
        {
            set
            {
                m_ItemData = value;
            }
            get
            {
                return m_ItemData;
            }
        }
    }
}