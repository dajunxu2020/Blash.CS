using System.Text.RegularExpressions;
using System.Xml;

namespace Blash
{
    public enum NodeType
    {
        Container = 0,
        String = 1,    // this is default if not mentioned
        Integer = 2,
        Float = 3,
        Date = 4,
        Dictionary = 5
    }

    // XmlMap is a tree-like data structure that has two types of node, 
    // simple node and container node - a node has only one property "Name",
    // and can have multiple attributes, - now only support attribute "Type"
    // a simple node can only contain one value, and the name of this simple node 
    // must be unique in its container
    // a container node may contain multiple simple or other container nodes
    // and there is no restriction on multiple container nodes of same
    // name in its container

    public class XmlMap
    {
        private XmlDocument m_XmlDoc;
        private XmlNode m_RootNode;

        public XmlMap(string Name) => _createRootNode(Name, false);

        public XmlMap(string Name, bool encodeName) => _createRootNode(Name, encodeName);

        private XmlMap(XmlNode Node)
        {
            m_XmlDoc = Node.OwnerDocument;
            m_RootNode = Node;
        }

        public string Name
        {
            get => m_RootNode.Name;
            set { if (m_XmlDoc.SelectSingleNode(value) is null) _createRootNode(value, false); }
        }

        internal string XML => m_RootNode.OuterXml;

        public int Count => m_RootNode.ChildNodes.Count;

        public XmlNode XMLRoot() => m_RootNode;

        public override string ToString() => null;

        private void _createRootNode(string Name, bool NameEncoded)
        {
            m_XmlDoc = new XmlDocument();
            if (NameEncoded)
            {
                m_RootNode = m_XmlDoc.CreateElement(_encodeName(Name));
                _createEncodeAttribute(m_RootNode, Name);
            }
            else
            {
                m_RootNode = m_XmlDoc.CreateElement(Name);
            }
            _createTypeAttribute(m_RootNode, NodeType.Container);
            m_XmlDoc.AppendChild(m_RootNode);
        }

        public XmlMap[] GetNodes(string Key, bool UseEncoding = false)
        {
            if (UseEncoding) Key = _encodeName(Key);

            var nodelist = m_RootNode.SelectNodes(Key);
            if (nodelist.Count == 0) return null;

            var vars = new XmlMap[nodelist.Count];
            int i = 0;
            foreach (XmlNode node in nodelist)
                vars[i++] = new XmlMap(node);
            return vars;
        }

        public object GetValue(string Key, object DefaultVal = null)
        {
            var node = m_RootNode.SelectSingleNode(_encodeName(Key))
                    ?? m_RootNode.SelectSingleNode(Key);

            if (node is null)
            {
                if (DefaultVal is null) throw new Exception($"MapTree: Can't find the requested key {Key}");
                return DefaultVal;
            }

            return _resolveNodeValue(node);
        }

        public bool HasKey(string Key)
        {
            return m_RootNode.SelectSingleNode(Key) is not null
                || m_RootNode.SelectSingleNode(_encodeName(Key)) is not null;
        }

        public XmlMap GetItem(string path)
        {
            var node = m_RootNode.SelectSingleNode(path);
            return node is null ? null : new XmlMap(node);
        }

        public object FindValue(string Key, int Index = 0)
        {
            string pattern = $"*{Key}*";
            int matchCount = 0;

            foreach (XmlNode node in m_RootNode.SelectNodes("/*/*"))
            {
                var nameAttr = node.Attributes["Name"];
                string matchTarget = nameAttr?.InnerText ?? node.Name;

                if (Regex.IsMatch(matchTarget, $".*{Regex.Escape(Key)}.*"))
                {
                    if (Index == matchCount) return _resolveNodeValue(node);
                    matchCount++;
                }
            }
            return null;
        }

        public void AddNodes(XmlMap[] Items)
        {
            if (Items is null) return;
            foreach (var item in Items)
                AddNode(item);
        }

        public void AddNode(XmlMap Item) =>
            m_RootNode.InnerXml += Item.XML;

        public void AddNode(string Key, object Val, bool KeyEncoded = false)
        {
            XmlNode node;
            if (KeyEncoded)
            {
                node = m_XmlDoc.CreateElement(_encodeName(Key));
                _createEncodeAttribute(node, Key);
            }
            else
            {
                node = m_XmlDoc.CreateElement(Key);
            }

            if (Val is XmlMap xmlMap)
            {
                _createTypeAttribute(node, NodeType.Container);
                node.InnerXml = xmlMap.XML;
            }
            else
            {
                node.InnerText = Val?.ToString() ?? "";
            }

            m_RootNode.AppendChild(node);
        }

        public void RemoveNode(string Key, bool KeyEncoded = false)
        {
            if (KeyEncoded) Key = _encodeName(Key);
            var node = m_RootNode.SelectSingleNode(Key);
            if (node is not null) m_RootNode.RemoveChild(node);
        }

        public void Load(string XmlText)
        {
            m_XmlDoc = new XmlDocument();
            m_XmlDoc.LoadXml(XmlText);
        }

        public void Save(string FileName) => m_XmlDoc.Save(FileName);

        public void Dump() => Console.WriteLine(m_XmlDoc.OuterXml);

        private object _resolveNodeValue(XmlNode node)
        {
            var typeAttr = node.Attributes["type"];
            if (typeAttr is null) return node.InnerText;

            var nodeType = (NodeType)int.Parse(typeAttr.InnerText);
            return nodeType == NodeType.Container ? new XmlMap(node) : node.InnerText;
        }

        private string _encodeName(string NodeName)
        {
            var sb = new System.Text.StringBuilder("H");
            foreach (char c in NodeName.ToLower())
                sb.Append(((int)c).ToString("00"));
            return sb.ToString();
        }

        private void _createEncodeAttribute(XmlNode node, string Name)
        {
            var attr = m_XmlDoc.CreateAttribute("Name");
            attr.InnerText = Name;
            node.Attributes.Append(attr);
        }

        private void _createTypeAttribute(XmlNode node, NodeType type)
        {
            var attr = m_XmlDoc.CreateAttribute("type");
            attr.InnerText = ((int)type).ToString();
            node.Attributes.Append(attr);
        }
    }
}
