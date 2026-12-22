namespace Blash
{
    public class SplitTable
    {
        private Dictionary<string, SplitRatio> m_SplitRatios = new Dictionary<string, SplitRatio>();

        public SplitRatio this[string name]
        {
            get
            {
                if (m_SplitRatios.TryGetValue(name, out var sr))
                    return sr;

                sr = new SplitRatio();
                sr.Init(name);
                m_SplitRatios[name] = sr;
                return sr;
            }
        }

        public void DeleteRatio(string issueName)
        {
            m_SplitRatios.Remove(issueName);
        }
    }
}
