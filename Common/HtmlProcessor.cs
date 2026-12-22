using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace Blash
{
    public class HtmlProcessor
    {
        private string m_HtmlText;

        public const RegexOptions RegEx_Opts = RegexOptions.IgnoreCase | RegexOptions.Multiline;

        public const string HTML_HTTP        = @"[-/.\\w*:?=&%]+";
        public const string HTML_CompanyName = "";
        public const string HTML_SymbolName  = @"[\-A-Z]*\.?[A-Z]*";
        public const string HTML_SimpleTag   = @"<\?\w+>";

        public const string QUOTED_TEXT1  = "'([^']+)'";
        public const string QUOTED_TEXT2  = "\"([^\"]+)\"";
        public const string TAG           = @"\s*<[^<>]*>";
        public const string TAG_CONTENT   = @"\s*<([^<>]*)>";
        public const string ELEMENT       = @"\s*<[^<>]*>([^>]*)\s*<[^<>]*>";

        public string HtmlText
        {
            get => m_HtmlText;
            set => m_HtmlText = value;
        }

        public HtmlProcessor() { }

        public HtmlProcessor(string html)
        {
            m_HtmlText = html;
        }

        public void CleanMetaData()
        {
            RemoveComments();
            RemoveTaggedText("title");
            RemoveTag("html");
            RemoveTag("head");
            RemoveTaggedText("script");
            RemoveTaggedText("noscript");
            RemoveTaggedText("meta");
        }

        public void CleanAllLinks()
        {
            RemoveTag("a");
            RemoveTag("img");
        }

        public void CleanFormatings()
        {
            RemoveTags("style", "font", "em", "li", "ul", "b", "center", "small", "spacer", "strong", "i", "sup");
        }

        public void CleanTableAttributes()
        {
            RemoveTagAttributes("table");
            RemoveTagAttributes("th");
            RemoveTagAttributes("tr");
            RemoveTagAttributes("td");
        }

        public void CleanForms()
        {
            RemoveTaggedText("input");
            RemoveTaggedText("form");
        }

        public bool ExtractData(string headPattern, bool headInclusive, string tailPattern, bool tailInclusive, uint occurrence = 0U)
        {
            Match m;

            if (occurrence == 0U)
            {
                m = Regex.Match(m_HtmlText, headPattern);
                if (!m.Success) return false;
            }
            else
            {
                var mc = Regex.Matches(m_HtmlText, headPattern);
                if (mc.Count == 0 || occurrence > mc.Count - 1) return false;
                m = mc[(int)occurrence];
            }

            int headIndex = headInclusive ? m.Index : m.Index + m.Value.Length;

            m = Regex.Match(m_HtmlText.Substring(headIndex), tailPattern);
            if (!m.Success) return false;

            int tailIndex = tailInclusive ? m.Index + m.Value.Length : m.Index;
            m_HtmlText = m_HtmlText.Substring(headIndex, tailIndex);
            return true;
        }

        public bool ExtractData(string patternBeg, string patternEnd)
        {
            Match m = Regex.Match(m_HtmlText, patternBeg);
            if (!m.Success) return false;

            int indexBeg = m.Index;

            m = new Regex(patternEnd, RegexOptions.IgnoreCase).Match(m_HtmlText, m.Index + m.Length);
            if (!m.Success) return false;

            m_HtmlText = m_HtmlText.Substring(indexBeg, m.Index + m.Value.Length - indexBeg);
            return true;
        }

        public XmlDocument GetTags(string tagName)
        {
            string pattern = $"<{tagName}[^<]*</{tagName}>";
            var mc = Regex.Matches(m_HtmlText, pattern);
            if (mc.Count == 0) return null;

            string groupName = $"{tagName}s";
            var sb = new StringBuilder();
            foreach (Match m in mc)
                sb.Append(m.Value);

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml($"<{groupName}>{sb}</{groupName}>");
            return xmlDoc;
        }

        public static int GetColumnIndex(string[][] table, string colKey)
        {
            string[] header = table[0];
            for (int i = 0; i < header.Length; i++)
            {
                if (string.Equals(header[i], colKey, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        public string[][] ExtractTable()
        {
            const string HeadPattern = "<th>([^<]*)</th>";
            const string RowPattern  = "<tr>(<td>([^<]*)</td>)*</tr>";

            var headerMatches = Regex.Matches(m_HtmlText, HeadPattern);
            bool hasHeader = headerMatches.Count > 0;

            var rowMatches = Regex.Matches(m_HtmlText, RowPattern);
            if (rowMatches.Count == 0) return null;

            int totalRows  = rowMatches.Count + (hasHeader ? 1 : 0);
            var table      = new string[totalRows][];
            int rowIndex   = 0;

            if (hasHeader)
            {
                var header = new string[headerMatches.Count];
                for (int i = 0; i < headerMatches.Count; i++)
                    header[i] = headerMatches[i].Groups[1].Value;
                table[rowIndex++] = header;
            }

            foreach (Match m in rowMatches)
            {
                var captures = m.Groups[2].Captures;
                if (captures.Count == 0) continue;

                var row = new string[captures.Count];
                for (int i = 0; i < captures.Count; i++)
                    row[i] = captures[i].Value;
                table[rowIndex++] = row;
            }

            return table;
        }

        public void RemoveNamedAttributes(string attributeName)
        {
            m_HtmlText = Regex.Replace(m_HtmlText,
                $"(<.*?) {attributeName}=\".*?\"(.*?>)", "$1$2");
        }

        public void RemoveTagsWithAttribute(string tagName, string attributeName)
        {
            string pattern = $@"<{tagName}\s+{attributeName}=([^>]+)>([^<]+)</{tagName}>";
            m_HtmlText = Regex.Replace(m_HtmlText, pattern, "$2", RegEx_Opts);
        }

        public void RemoveTagAttributes(string tagName)
        {
            m_HtmlText = Regex.Replace(m_HtmlText,
                $"<{tagName}[^>]*>", $"<{tagName}>", RegEx_Opts);
        }

        public static string ReplaceEntities(string text)
        {
            return text
                .Replace("&#x27;", "'")
                .Replace("&amp;",  "&")
                .Replace("&nbsp;", " ")
                .Replace("&lt;",   "<")
                .Replace("&gt;",   ">")
                .Replace("&quot;", "\"")
                .Trim();
        }

        public void ReplaceEntities()
        {
            m_HtmlText = ReplaceEntities(m_HtmlText);
        }

        public void Replace(string token, string newToken)
        {
            m_HtmlText = m_HtmlText.Replace(token, newToken);
        }

        public void RemoveCRLFs()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, @"[\n\r\f]+", "");
        }

        public void RemoveTagName(string name)
        {
            m_HtmlText = Regex.Replace(m_HtmlText, $"</?{name}>", "", RegEx_Opts);
        }

        public void RemoveTaggedText(string tagName)
        {
            string tag     = $"</?{tagName}[^<>]*>";
            string pattern = $"{tag}[^<>]*{tag}";
            m_HtmlText = Regex.Replace(m_HtmlText, pattern, "", RegEx_Opts);
        }

        public void RemoveTag(string tagName)
        {
            m_HtmlText = Regex.Replace(m_HtmlText, $"</?{tagName}[^<>]*>", "", RegEx_Opts);
        }

        public void RemoveExtraTags(string tagName)
        {
            string openPattern  = $@"<{tagName}>\s*<{tagName}>";
            string closePattern = $@"</{tagName}>\s*</{tagName}>";
            string openReplace  = $"<{tagName}>";
            string closeReplace = $"</{tagName}>";

            int textLen;
            do
            {
                textLen    = m_HtmlText.Length;
                m_HtmlText = Regex.Replace(m_HtmlText, openPattern,  openReplace,  RegexOptions.IgnoreCase);
                m_HtmlText = Regex.Replace(m_HtmlText, closePattern, closeReplace, RegexOptions.IgnoreCase);
            }
            while (textLen > m_HtmlText.Length);
        }

        public void RemoveEmptyTags(string tagName, bool whitespaceAsEmpty = true)
        {
            if (m_HtmlText is null) return;

            string pattern = whitespaceAsEmpty
                ? $@"<{tagName}>\s*</{tagName}>"
                : $"<{tagName}></{tagName}>";

            m_HtmlText = Regex.Replace(m_HtmlText, pattern, "", RegexOptions.IgnoreCase);
        }

        public void RemoveTags(params string[] tagNames)
        {
            foreach (string tag in tagNames)
                RemoveTag(tag);
        }

        public void RemoveOutterTag(string innerTagName)
        {
            string pattern = $@"<(\w+)>\s*(<{innerTagName}.*?/{innerTagName}>)\s*</\1>";
            m_HtmlText = Regex.Replace(m_HtmlText, pattern, "$2", RegexOptions.IgnoreCase);
        }

        public void RemoveProcessingTags()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, "<!--[^>]*>", "", RegEx_Opts);
        }

        public void StandizedClosingTags()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, @"<\\/([^>]*)>", "</$1>", RegEx_Opts);
        }

        public void RemoveComments()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, "<!--[^>]*>", "", RegEx_Opts);
        }

        public void CleanExtraWhitespace()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, @"\s+",   " ");
            m_HtmlText = Regex.Replace(m_HtmlText, @">\s+<", "><");
            m_HtmlText = m_HtmlText.Trim();
        }

        public void CleanWhitespace()
        {
            m_HtmlText = Regex.Replace(m_HtmlText, @"(<[^>]+>)(\s+)(</?[^>]+>)", "$1$3");
            m_HtmlText = Regex.Replace(m_HtmlText, @"(\s+)(</?[^>]+>)",           "$2");
        }

        public void RemoveTextBefore(string token)
        {
            int index = m_HtmlText.IndexOf(token);
            if (index >= 0)
                m_HtmlText = m_HtmlText.Substring(index);
        }
    }
}
