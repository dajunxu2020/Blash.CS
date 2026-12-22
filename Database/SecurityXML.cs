using System.IO;
using System.Xml;
using WPSNET.Common;

namespace Blash
{
    public class SecurityXML : XmlFile
    {
        private const string RootName = "Security";

        private static string m_FilePath = "";
        private string m_Symbol;
        private bool   m_Modified = false;

        public static void SetFilePath(string filePath) => m_FilePath = filePath;
        public static string FilePath(string name)      => $"{m_FilePath}{name}.xml";

        public SecurityXML() { }

        public SecurityXML(string name) => Load(name);

        public new void Load(string name)
        {
            m_Symbol = name.ToUpper();
            string path = FilePath(name);
            if (File.Exists(path))
                base.Load(path);
            else
                m_Doc.LoadXml($"<{RootName}></{RootName}>");
        }

        public void SetValue(string key, object val, DateTime valDate = default)
        {
            if (val is null) return;
            try
            {
                string value = val.ToString();
                if (string.IsNullOrWhiteSpace(value)) return;

                string curValue = GetValue(key);
                if (curValue == value) return;

                string keyPath = $"/{RootName}/{key}";
                var node = m_Doc.SelectSingleNode(keyPath) ?? AddNode($"/{RootName}", key);

                if (valDate == default) valDate = DateTime.Now;
                string dt = $"{valDate:MM/dd/yyyy}";

                var historyNode = m_Doc.SelectSingleNode($"{keyPath}/H[@D={dt.Quote1()}]");
                if (historyNode is not null && historyNode.InnerText == value) return;

                var newNode = SetNodeText(node, "C", value);
                AddAttribute(newNode, "D", dt);

                newNode = AddNode(node, "H", value);
                AddAttribute(newNode, "D", dt);

                m_Modified = true;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public string GetValue(string key)
        {
            var node = m_Doc.SelectSingleNode($"/{RootName}/{key}/C");
            return node?.InnerText;
        }

        public new void Save()
        {
            if (m_Modified)
                base.Save(FilePath(m_Symbol));
        }
    }
}
