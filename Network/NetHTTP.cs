using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Blash
{
    // HttpClient-based HTTP helper. Public API matches the old HttpWebRequest-based NetHTTP
    // so all existing callers (BoeingVIP) require no changes.
    public class NetHTTP
    {
        private static readonly HttpClientHandler _handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            AllowAutoRedirect      = true,
            UseCookies             = false,     // cookies managed manually via headers
        };

        private static readonly HttpClient _http = new HttpClient(_handler);

        private CookieCollection                     _sendCookies = new CookieCollection();
        private CookieCollection                     _recvCookies;
        private List<KeyValuePair<string, string>>   _postData    = new();
        private bool                                 _postMode;

        public string UserAgent   { get; set; } = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/63.0.3239.132 Safari/537.36";
        public string Accept      { get; set; } = "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8";
        public string ContentType { get; set; } = "application/x-www-form-urlencoded";
        public string Referer     { get; set; }
        public bool   KeepLive    { get; set; }
        public bool   SyncMode    { get; set; } = true;
        public bool   EnableCookies       { get; set; }
        public bool   UseCookieContainer  { get; set; } = true;
        public bool   EnableGZip          { get; set; }
        public string AjaxProvider        { get; set; }

        public CookieCollection Cookies => _recvCookies;

        public bool PostMode
        {
            get => _postMode;
            set
            {
                _postMode = value;
                if (!value) _postData.Clear();
            }
        }

        // allocSize > 0: switch to POST mode and reset the data list (VB ReDim equivalent)
        public void AddPostData(string key, string value, ushort allocSize = 0)
        {
            if (allocSize > 0)
            {
                _postMode = true;
                _postData.Clear();
            }
            _postData.Add(new KeyValuePair<string, string>(key, value));
        }

        public void AddCookie(string key, string value) => _sendCookies.Add(new Cookie(key, value));
        public void AddCookie(Cookie cookie)             => _sendCookies.Add(cookie);

        public void AddCookies(CookieCollection cookies)
        {
            foreach (Cookie c in cookies) _sendCookies.Add(c);
        }

        public void ClearCookies() => _sendCookies = new CookieCollection();

        public void UseRecvCookies()
        {
            if (_recvCookies == null) return;
            foreach (Cookie c in _recvCookies) AddCookie(c.Name, c.Value);
        }

        public void ClearData() => _postData.Clear();

        public string OpenURL(string url, bool autoRedirect = true)
        {
            try
            {
                using var request = new HttpRequestMessage(
                    _postMode ? HttpMethod.Post : HttpMethod.Get, url);

                request.Headers.TryAddWithoutValidation("User-Agent", UserAgent);
                request.Headers.TryAddWithoutValidation("Accept",     Accept);

                if (!string.IsNullOrEmpty(Referer))
                    request.Headers.TryAddWithoutValidation("Referer", Referer);

                if (!string.IsNullOrEmpty(AjaxProvider))
                    request.Headers.TryAddWithoutValidation("ajax_provider", AjaxProvider);

                if (EnableCookies && _sendCookies.Count > 0)
                    request.Headers.TryAddWithoutValidation("Cookie", _formatCookies());

                if (_postMode && _postData.Count > 0)
                    request.Content = new FormUrlEncodedContent(_postData);

                var response = _http.SendAsync(request).GetAwaiter().GetResult();
                _recvCookies = _extractCookies(response);
                return response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        private string _formatCookies()
        {
            var sb = new StringBuilder();
            foreach (Cookie c in _sendCookies)
            {
                if (sb.Length > 0) sb.Append("; ");
                sb.Append(c.Name).Append('=').Append(c.Value);
            }
            return sb.ToString();
        }

        private static CookieCollection _extractCookies(HttpResponseMessage response)
        {
            var cc = new CookieCollection();
            if (!response.Headers.TryGetValues("Set-Cookie", out var values)) return cc;
            foreach (string v in values)
            {
                string[] kv = v.Split(';')[0].Split('=', 2);
                if (kv.Length == 2)
                    cc.Add(new Cookie(kv[0].Trim(), kv[1].Trim()));
            }
            return cc;
        }
    }
}
