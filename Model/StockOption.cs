using System;
using System.Text.RegularExpressions;

namespace Blash
{
    public class StockOption
    {
        public string Symbol   { get; set; }
        public float  Strike   { get; set; }
        public float  Last     { get; set; }
        public float  Change   { get; set; }
        public float  Bid      { get; set; }
        public float  Ask      { get; set; }
        public float  Volume   { get; set; }
        public int    OpenInt  { get; set; }
        public string ErrMsg   { get; set; }

        // Groups: [1]=ticker  [2]=yyMMdd  [3]=C|P  [4]=strike-encoded
        private static readonly Regex _symbolRegex =
            new Regex(@"([A-Z]+)([\d]+)([CP])([\d]+)", RegexOptions.Compiled);

        private Match _parseSymbol() => _symbolRegex.Match(Symbol ?? string.Empty);

        private static bool _symbolMatch(Match m) => m.Success && m.Groups.Count == 5;

        public bool IsCall => _symbolMatch(_parseSymbol()) && _parseSymbol().Groups[3].Value == "C";
        public bool IsPut  => _symbolMatch(_parseSymbol()) && _parseSymbol().Groups[3].Value == "P";

        public DateTime ExpirationDate
        {
            get
            {
                var m = _parseSymbol();
                if (_symbolMatch(m) &&
                    DateTime.TryParseExact(m.Groups[2].Value, "yyMMdd", null,
                        System.Globalization.DateTimeStyles.AllowWhiteSpaces, out var date))
                    return date;
                return default;
            }
        }

        private float _parseFloat(string s)
        {
            if (float.TryParse(s, out float result)) return result;
            ErrMsg += $"Cannot parse '{s}' as float. ";
            return 0f;
        }

        public bool Parse(CaptureCollection caps)
        {
            if (caps.Count < 8) return false;

            try
            {
                Symbol = caps[1].Value.Trim();
                Strike = float.Parse(caps[0].Value.Trim());
            }
            catch { return false; }

            Last    = _parseFloat(caps[2].Value.Trim());
            Change  = _parseFloat(caps[3].Value.Trim());
            Bid     = _parseFloat(caps[4].Value.Trim());
            Ask     = _parseFloat(caps[5].Value.Trim());
            Volume  = _parseFloat(caps[6].Value.Trim());
            OpenInt = (int)Math.Round(_parseFloat(caps[7].Value.Trim()));

            return true;
        }
    }
}
