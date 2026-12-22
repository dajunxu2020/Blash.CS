using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Xml;
using WPSNET.Common;

namespace Blash
{
    public class SecurityCache
    {
        private static readonly Dictionary<string, Security> m_Securities = new();
        private static XmlDocument m_SyncListXml;
        private static string      m_SyncListPath;

        public static void LoadSyncList(string syncListPath)
        {
            if (!File.Exists(syncListPath)) return;
            m_SyncListPath = syncListPath;
            m_SyncListXml  = new XmlDocument();
            m_SyncListXml.Load(syncListPath);
        }

        public static Security Security(string symbol)
        {
            if (m_Securities.TryGetValue(symbol, out var sec)) return sec;
            sec = new Security(symbol);
            if (m_SyncListXml != null)
            {
                var node = m_SyncListXml.SelectSingleNode($"/AutoSync/List/{symbol}");
                if (node != null)
                {
                    DateTime.TryParse(node.SelectSingleNode("Daily")?.InnerText, out var lastDaily);
                    DateTime.TryParse(node.SelectSingleNode("Intra")?.InnerText,  out var lastIntra);
                    sec.SetSyncDate(lastDaily, lastIntra);
                }
            }
            m_Securities[symbol] = sec;
            return sec;
        }

        public static void UpdateSyncDate(string symbol, DateTime dailyDate, DateTime intraDate)
        {
            if (m_SyncListXml == null || m_SyncListPath == null) return;

            var listNode = m_SyncListXml.SelectSingleNode("/AutoSync/List")
                        ?? _ensureNode(m_SyncListXml, "/AutoSync/List");

            var node = listNode.SelectSingleNode(symbol)
                    ?? _appendChild(listNode, symbol);

            _setChildText(node, "Daily", dailyDate.ISO8601());
            _setChildText(node, "Intra", intraDate.ISO8601());
            m_SyncListXml.Save(m_SyncListPath);
        }

        public static void Refresh(string symbol, DataRow dr = null)
        {
            if (m_Securities.TryGetValue(symbol, out var sec))
                sec.Refresh(dr);
        }

        public static void Delete(string symbol)   => m_Securities.Remove(symbol);
        public static void Clear()                 => m_Securities.Clear();
        public static bool Contains(string symbol) => m_Securities.ContainsKey(symbol);

        public static void ClearCacheQuotes()
        {
            foreach (var sec in m_Securities.Values)
                sec.ClearCacheQuotes();
        }

        #region XML Helpers

        private static XmlNode _ensureNode(XmlDocument doc, string xpath)
        {
            // Build /AutoSync/List creating missing nodes along the way
            XmlNode current = doc;
            foreach (var part in xpath.TrimStart('/').Split('/'))
            {
                var child = current.SelectSingleNode(part) ?? _appendChild(current, part);
                current = child;
            }
            return current;
        }

        private static XmlNode _appendChild(XmlNode parent, string name)
        {
            var doc  = parent.OwnerDocument ?? (XmlDocument)parent;
            var node = doc.CreateElement(name);
            parent.AppendChild(node);
            return node;
        }

        private static void _setChildText(XmlNode parent, string name, string value)
        {
            var doc  = parent.OwnerDocument;
            var node = parent.SelectSingleNode(name) ?? _appendChild(parent, name);
            node.InnerText = value;
        }

        #endregion
    }
}
