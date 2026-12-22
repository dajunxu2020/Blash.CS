using System.Xml;

namespace Blash
{
    public enum AddMode
    {
        Append = 0,
        FirstChild = 1,
        InsertAfter = 2,
        InsertBefore = 3
    }

    public class XmlFile
    {
        protected XmlDocument m_Doc;

        public XmlFile() => m_Doc = new XmlDocument();

        public XmlFile(string RootName) => Create(RootName);

        public XmlDocument XmlDoc => m_Doc;

        public string XML => m_Doc?.OuterXml ?? "";

        public void LoadXML(string xml)
        {
            m_Doc = new XmlDocument();
            m_Doc.LoadXml(xml);
        }

        public XmlDocument Create(string RootName)
        {
            m_Doc = new XmlDocument();
            m_Doc.LoadXml($"<{RootName}></{RootName}>");
            return m_Doc;
        }

        public XmlNode AddNode(string NodePath, string NodeName, string NodeText = null, AddMode Mode = AddMode.Append)
        {
            var node = m_Doc.SelectSingleNode(NodePath);
            var elem = m_Doc.CreateElement(NodeName);
            if (!string.IsNullOrEmpty(NodeText)) elem.InnerText = NodeText;

            return Mode switch
            {
                AddMode.Append       => node.AppendChild(elem),
                AddMode.FirstChild   => node.InsertBefore(elem, node.FirstChild),
                AddMode.InsertAfter  => node.ParentNode.InsertAfter(elem, node),
                AddMode.InsertBefore => node.ParentNode.InsertBefore(elem, node),
                _                    => null
            };
        }

        public XmlNode AddNode(XmlNode parentNode, string NodeName, string NodeText)
        {
            var elem = m_Doc.CreateElement(NodeName);
            elem.InnerText = NodeText;
            return parentNode.AppendChild(elem);
        }

        public XmlNode SetNodeText(XmlNode node, string NodeName, string NodeText)
        {
            var elem = node.SelectSingleNode(NodeName);
            if (elem is null) return AddNode(node, NodeName, NodeText);
            elem.InnerText = NodeText;
            return elem;
        }

        public XmlAttribute AddAttribute(XmlNode node, string attributeName, string attributeValue)
        {
            var attribute = node.Attributes[attributeName] ?? m_Doc.CreateAttribute(attributeName);
            attribute.InnerText = attributeValue;
            node.Attributes.Append(attribute);
            return attribute;
        }

        public void _renameNode(XmlNode Node, string OldName, string NewName)
        {
            if (Node.Name == OldName)
            {
                var newNode = m_Doc.CreateElement(NewName);
                var oldRoot = (XmlElement)Node.ParentNode.ReplaceChild(newNode, Node);
                while (oldRoot.HasChildNodes)
                    newNode.AppendChild(oldRoot.FirstChild);
                Node = newNode;
            }
            if (Node.HasChildNodes)
            {
                foreach (XmlNode child in Node.ChildNodes)
                    _renameNode(child, OldName, NewName);
            }
        }

        public void RenameNode(string OldName, string NewName) => _renameNode(m_Doc, OldName, NewName);

        public void Save(string FilePath)
        {
            var settings = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "\t",
                OmitXmlDeclaration = true,
                NewLineOnAttributes = false
            };
            using var writer = XmlWriter.Create(FilePath, settings);
            m_Doc.Save(writer);
        }

        public void Load(string FilePath)
        {
            var settings = new XmlReaderSettings { IgnoreWhitespace = true };
            using var reader = XmlReader.Create(FilePath, settings);
            if (reader.Read())
                m_Doc.LoadXml(reader.ReadOuterXml());
        }
    }
}
