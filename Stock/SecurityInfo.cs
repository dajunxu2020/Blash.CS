
namespace Stock
{
    public class SecurityInfo
    {
        private string m_Symbol;

        // cache these values
        private string m_Name;
        private string m_SectorName;
        private string m_IndustryName;
        private bool m_HasIntraday;

        public void Initialize(string Symbol = null, string Name = null, string Industry = null, string Sector = null)
        {
            m_Symbol = Symbol;
            m_Name = Name;
            m_IndustryName = Industry;
            m_SectorName = Sector;
        }

        public string Symbol
        {
            get
            {
                return m_Symbol;
            }
        }

        public string Name
        {
            get
            {
                return m_Name;
            }
        }

        public string SectorName
        {
            get
            {
                return m_SectorName;
            }
        }

        public string IndustryName
        {
            get
            {
                return m_IndustryName;
            }
        }


    }
}