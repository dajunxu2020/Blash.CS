using System.Diagnostics;
using System.Xml;


namespace WPSNET.Common
{

    public interface XMLSerializable
    {
        void SaveXML(XmlFile xf, XmlNode parentNode);
    }

    public class XmlFile
    {
        protected XmlDocument _XmlDoc;
        // Public Const Slash As Char = "/"c

        public XmlFile()
        {
            _XmlDoc = new XmlDocument();

        }

        public XmlFile(string rootName)
        {
            _XmlDoc = new XmlDocument();
            this.CreateDocument(rootName);
        }

        public XmlNode RootElement
        {
            get
            {
                XmlNode? root = _XmlDoc.DocumentElement;
                if (root == null)
                {
                    throw new NullReferenceException("Can't find root element!");
                }
                return root;
            }
        }

        public virtual XmlNode CreateDocument(string RootName)
        {
            XmlNode node = _XmlDoc.CreateXmlDeclaration("1.0", "UTF-8", "yes");
            _XmlDoc.AppendChild(node);
            node = CreateNode(null, RootName);
            return node;
        }

        public void SaveBoolean(XmlNode parentNode, string nodeName, bool value)
        {
            SetNodeText(parentNode, nodeName, FormatBool(value));
        }

        public XmlNode SetNodeText(XmlNode parentNode, string nodeName, string NodeText)
        {

            //bool CreateNode = true;

            if (nodeName.IndexOf('/') > 0)
            {
                // SelectSingleNode doesn't support directly
                nodeName = GetNodePath((XmlElement)parentNode) + "/" + nodeName;
            }

            XmlNode? node = parentNode.SelectSingleNode(nodeName);
            if (node is null)
            {
                node = this.CreateNode(parentNode, nodeName);
            }
            //if (node != null)
            node.InnerText = NodeText;
            return node;
        }

        public XmlNode? SetNodeText(string nodePath, string text)
        {

            XmlNode? node = _XmlDoc.SelectSingleNode(nodePath);
            if (node == null)
            {
                throw new NullReferenceException($"Can't find the node {nodePath}");
            }
            node.InnerText = text;
            return node;
        }

        // allow create additional node of same name
        public XmlNode AppendNode(XmlNode parentNode, string nodeName, string NodeText)
        {
            XmlNode node = CreateNode(parentNode, nodeName);
            node.InnerText = NodeText;
            return node;
        }

        public XmlNode CreateNode(XmlNode? parentNode, string elemName)
        {
            XmlNode node = _XmlDoc.CreateElement(elemName);
            if (parentNode is null)
            {
                _XmlDoc.AppendChild(node);
            }
            else
            {
                parentNode.AppendChild(node);
            }
            return node;
        }

        //public XmlNode CreateNode(XmlNode parentNode, string elemPath)
        //{
        //    XmlNode node;
        //    string elemName;
        //    int pos = elemPath.IndexOf("/");
        //    if (pos < 0)
        //    {
        //        return CreateNode(elemPath, parentNode);
        //    }
        //    else if (pos == 0)
        //    {
        //        return CreateNode(_XmlDoc, elemPath.Substring(1));
        //    }
        //    else
        //    {
        //        elemName = elemPath.Substring(0, pos);
        //        node = parentNode.SelectSingleNode(elemName);
        //        if (node is null)
        //        {
        //            node = CreateNode(elemName, parentNode);
        //        }
        //        return CreateNode(node, elemPath.Substring(pos + 1));
        //    }
        //}

        //public XmlNode GetNode(XmlNode parentNode, string elemName, bool createNew = false)
        //{
        //    var node = parentNode.SelectSingleNode(elemName);
        //    if (createNew && node is null)
        //    {
        //        node = CreateNode(parentNode, elemName);
        //    }
        //    return node;
        //}

        public void SetNodeAttribute(XmlNode node, string attributeName, string attributeValue, bool ignoreNull = true)
        {

            if (ignoreNull && string.IsNullOrEmpty(attributeValue))
            {
                return;
            }

            XmlAttribute? attribute = node.Attributes?[attributeName];

            if (attribute is null)
            {
                //attribute = _XmlDoc.CreateAttribute(attributeName);
                //node.Attributes.Append(attribute);
                (node as XmlElement)?.SetAttribute(attributeName, attributeValue);
            }
            else
            {
                //attribute.InnerText = attributeValue;
                attribute.Value = attributeValue;
            }


            //node.Attributes.Append(attribute);

        }

        private void _renameNode(XmlNode Node, string OldName, string NewName)
        {
            if (Node.Name == OldName)
            {
                var newNode = _XmlDoc.CreateElement(NewName);
                XmlElement? oldRoot = (XmlElement?)Node.ParentNode?.ReplaceChild(newNode, Node);
                if (oldRoot != null)
                    while (oldRoot.HasChildNodes)
                        if (oldRoot.FirstChild != null)
                            newNode.AppendChild(oldRoot.FirstChild);

                Node = newNode;
            }

            if (Node.HasChildNodes)
            {
                foreach (XmlNode childNode in Node.ChildNodes)
                    _renameNode(childNode, OldName, NewName);
            }
        }

        // can be done in xml translate
        public void RenameNode(string OldName, string NewName)
        {
            _renameNode(_XmlDoc, OldName, NewName);
        }

        public int RemoveNodes(string query)
        {
            XmlNodeList? nodes = _XmlDoc.SelectNodes(query);
            int nRet = nodes?.Count ?? 0;
            if (nodes != null)
            {
                foreach (XmlNode node in nodes)
                {
                    if (node != null)
                    {
                        node.ParentNode?.RemoveChild(node);
                    }
                }
            }
            return nRet;
        }

        public XmlNode? GetNode(string path)
        {
            return _XmlDoc.SelectSingleNode(path);
        }

        public XmlNode? GetNode(XmlNode parentNode, string elemName)
        {
            return parentNode.SelectSingleNode(elemName);
        }

        public XmlNodeList? GetNodeList(string path)
        {
            return _XmlDoc.SelectNodes(path);
        }

        //public static XmlNode GetRootElement(XmlNode node)
        //{
        //    return node.OwnerDocument.DocumentElement;
        //}

        public string FilePath
        {
            get
            {
                return new Uri(_XmlDoc.BaseURI).LocalPath;
            }
        }

        public string XML
        {
            get
            {
                if (_XmlDoc is null)
                {
                    return string.Empty;
                }
                else
                {
                    return _XmlDoc.OuterXml;
                }
            }
        }

        public virtual void Load(string path, bool requireNamespaces = true)
        {

            if (requireNamespaces)
            {
                try
                {
                    _XmlDoc.Load(path);
                }
                catch (Exception e)
                {
                    throw new Exception(e.Message);
                }
            }
            else
            {
                StreamReader sr;
                // Dim settings As XmlReaderSettings = New XmlReaderSettings

                // settings.IgnoreWhitespace = True
                // settings.IgnoreProcessingInstructions = True
                // settings.IgnoreComments = True

                sr = new StreamReader(path);

                XmlTextReader reader;
                reader = new XmlTextReader(sr);

                reader.Namespaces = false;
                reader.XmlResolver = null;
                // reader.ProhibitDtd = True

                _XmlDoc.Load(reader);

                reader.Close();
            }
        }

        public void LoadXML(string xml)
        {
            _XmlDoc.LoadXml(xml);
        }

        public virtual void Save(string path)
        {
            XmlWriter writer;
            var settings = new XmlWriterSettings();

            settings.Indent = true;
            settings.IndentChars = "\t";
            settings.NewLineOnAttributes = false;
            settings.CloseOutput = true;
            writer = XmlWriter.Create(path, settings);

            _XmlDoc.Save(writer);
            writer.Close();

        }

        public XmlDocument XmlDoc
        {
            get
            {
                return _XmlDoc;
            }
        }

    

        public static string GetNodeXML(XmlNode? node, string nodePath)
        {
            if (node == null)
                return string.Empty;

            XmlNode? childNode = node.SelectSingleNode(nodePath);
            if (childNode == null)
                return string.Empty;
            return childNode.OuterXml;
        }

        public static XmlNode? GetNamedNode(XmlNode node, string name)
        {
            Debug.Assert(!string.IsNullOrEmpty(name));
            if (node is null)
            {
                return null;
            }
            if (node.Name != name)
            {
                return node.SelectSingleNode(name);
            }
            return node;
        }

        public static string GetNodePath(XmlNode elem)
        {
            string path = elem.Name;
            XmlNode? parentNode = elem.ParentNode;
            while ((parentNode != null) && (parentNode.NodeType != XmlNodeType.Document))
            {
                path = parentNode.Name + "/" + path;
                parentNode = parentNode.ParentNode;
            }
            return "/" + path;
        }

        public static T GetNodeValue<T>(XmlNode node, string path)
        {
            var childNode = node.SelectSingleNode(path);
            if (childNode is null)
            {
                throw new FormatException($"Can't get value from node!'{path}'");
            }
            else
            {

                if (typeof(T).IsEnum)
                {
                    return (T)Enum.Parse(typeof(T), childNode.InnerText);
                }
                else
                {
                    return (T)Convert.ChangeType(childNode.InnerText, typeof(T));
                } 
            }
        }

        public static T GetNodeValue<T>(XmlNode? node, string path, T defaultValue)
        {
            if (node == null)
                return defaultValue;

            var childNode = node.SelectSingleNode(path);
            if (childNode is null)
            {
                return defaultValue;
            }
            else
            {
                if (typeof(T).IsEnum)
                {
                    return (T)Enum.Parse(typeof(T), childNode.InnerText);
                }
                else
                {
                    return (T)Convert.ChangeType(childNode.InnerText, typeof(T));
                }
            }
        }

     

        public static string GetNodeText(XmlNode node, string path)
        {
            var childNode = node.SelectSingleNode(path);
            if (childNode is null)
            {
                return string.Empty;
            }
            else
            {
                return childNode.InnerText;
            }
        }

        public static string GetNodeText(XmlNode node)
        {
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.CDATA || child.NodeType == XmlNodeType.Text)
                {
                    return child.Value ?? string.Empty;
                }
            }
            return string.Empty;
        }

        public static DateTime GetNodeDate(XmlNode node, string elemName, DateTime defVal = default)
        {
            var childNode = node.SelectSingleNode(elemName);
            if (childNode is null)
            {
                return defVal;
            }
            else
            {
                DateTime retDate;
                if (DateTime.TryParse(childNode.InnerText, out retDate))
                {
                    return retDate;
                }
                else
                {
                    return defVal;
                }
            }
        }

        public static int GetNodeInt(XmlNode node, string elemName)
        {
            var childNode = node.SelectSingleNode(elemName);
            if (childNode is null)
            {
                throw new ArgumentException($"Can't find the element {elemName}");
            }
            return Convert.ToInt32(childNode.InnerText);
        }

        public static string GetAttributeString(XmlNode node, string attribName)
        {
            XmlNode? childNode = node.Attributes?[attribName];
            if (childNode is null)
            {
                return string.Empty;
            }
            else
            {
                return childNode.InnerText;
            }
        }

        public static T GetAttributeValue<T>(XmlNode node, string attribName, T defaultValue)
        {
            XmlNode? childNode = node.Attributes?[attribName];
            if (childNode is null)
            {
                return defaultValue;
            }
            else
            {
                if (typeof(T).IsEnum)
                {
                    return (T)Enum.Parse(typeof(T), childNode.InnerText);
                }
                else
                {
                    return (T)Convert.ChangeType(childNode.InnerText, typeof(T));
                }
            }
        }

        public static string FormatDate(DateTime value)
        {
            return value.ToString("MM/dd/yyyy");
        }

        public static string FormatTime(DateTime value)
        {
            return value.ToString("MM/dd/yyyy HH:mm:ss");
        }

        public static string FormatBool(bool value)
        {
            return value ? "1" : "0";
        }

        public static string FormatNumber(float value, string? format = null)
        {
            if (string.IsNullOrEmpty(format))
            {
                return string.Format("{0}", value);
            }
            else
            {
                format = "{0:" + format + "}";
                return string.Format(format, value);
            }
        }

        public static XmlNode CreateNodeFromXML(string xmlData)
        {
            XmlDocument document = new XmlDocument();
            document.LoadXml(xmlData);
            return  document.DocumentElement;
        }

    }
}