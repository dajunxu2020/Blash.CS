using System.Text.RegularExpressions;

namespace WPSNET.Common
{
    public static class StringExtentions
    {

        public enum PaddingType
        {
            Left = 1,
            Right = 2,
            Both = 3,
        }

        public static string Quote1(this string s)
        {
            return $"'{s}'";
        }

        public static string Quote2(this string s)
        {
            return $"\"{s}\"";
        }

        public static char LastChar(this string s)
        {
            if (string.IsNullOrEmpty(s))
                return '\0';
            else
                return s[s.Length - 1];
        }

        public static char FirstChar(this string s)
        {
            if (string.IsNullOrEmpty(s))
                return '\0';
            else
                return s[0];
        }

        public static string TrimUnixText(this string s)
        {
            s = s.Trim();
            if (s.Length == 0)
            {
                return string.Empty;
            }


            if (s.LastChar() == '\n')
            {
                if (s.Length == 1)
                {
                    return string.Empty;
                }
                else
                {
                    // ISSUE: Potential Substring problem; VB6 Original: Mid(Msg, StrLen - 1)
                    if (s[s.Length - 2] == '\r')
                    {
                        return s.Substring(0, s.Length - 2);
                    }
                    else
                    {
                        return s.Substring(0, s.Length - 1);
                    }
                }
            }
            else
            {
                return s;
            }
        }

        public static string PadSpace(this string Word, PaddingType Padding)
        {

            Word = Word.Trim();
            if (string.IsNullOrEmpty(Word))
            {
                return string.Empty;
            }
            string s = Word;

            switch (Padding)
            {
                case PaddingType.Left:
                    s = " " + Word;
                    break;

                case PaddingType.Right:
                    s = Word + " ";
                    break;

                case PaddingType.Both:
                    s = " " + Word + " ";
                    break;
            }
            return Word;
        }

        public static string RemoveQuotes(this string s)
        {
            if (s.Length > 1 && (s[0] == '"' && s[s.Length - 1] == '"' || s[0] == '\'' && s[s.Length - 1] == '\''))
            {
                return s.Substring(1, s.Length - 2);
            }
            else return s;
        }

        public static string GetNthItem(this string s, int index)
        {
            string[] items = s.Split(' ', '\t');
            items = items.Where(x=> !string.IsNullOrEmpty(x)).ToArray();
            if (items.Length == 0 || index <= 0 || index > items.Length)
            {
                throw new ArgumentOutOfRangeException($"Invalid index = {index}");
            }
            return items[index - 1];
        }

        public static int? FileRevNo(this string s)
        {
            string f = Path.GetFileNameWithoutExtension(s);
            f = f.Substring(f.Length - 2);
            try
            {
                int revNo = int.Parse(f);
                return revNo;
            }
            catch { return null; }
        }

        public static int ToInt(this string s, int defaultValue)
        {
            int result;
            if (int.TryParse(s, out result))
            {
                return result;
            }
            return defaultValue;
        }

        public static string Right(this string s, int length)
        {
            if (String.IsNullOrEmpty(s)) return string.Empty;

            return s.Length <= length ? s : s.Substring(s.Length - length);
        }

        public static string Left(this string s, int length)
        {
            if (String.IsNullOrEmpty(s)) return string.Empty;

            return s.Length <= length ? s : s.Substring(0, length);
        }

        public static string RemoveLineBreaks(this string s )
        {
            s = s.Replace("\r\n", " ");
            s = s.Replace("\r", " ");
            s = s.Replace("\n", " ");
            s = s.Replace("  ", " ");
            s = s.Trim();
            return s;
        }

        //remove non printable chars
        public static string CleanData(this string Text)
        {
            const string pattern = @"[^ -~]+";
            Regex reg_exp = new Regex(pattern);
            string NewText = reg_exp.Replace(Text, "");
            return NewText.Trim();
        }

        public static string SQLValue(this string text)
        {
            return string.IsNullOrEmpty(text) ? "NULL" : $"'{text}'";
        }

        public static string RemoveSpaceChar(this string s)
        {
            return s.Replace(" ", "");
        }

        private static readonly Regex _wsRegex = new Regex(@"\s+", RegexOptions.Compiled);
        public static string RemoveExtraWS(this string s)
        {
            return _wsRegex.Replace(s.Trim(), " ");
        }


    }
}
