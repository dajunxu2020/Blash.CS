// OBSOLETE: Only used by BoeingVIP which is being retired.
// Use System.Net.Http.HttpClient directly for all new HTTP work.

using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace Blash
{
    public class RequestState
    {
        private const int BufferSize = 1024;
        public StringBuilder requestData = new StringBuilder();
        public byte[] BufferRead = new byte[BufferSize];
        public HttpWebRequest request;
        public HttpWebResponse response;
        public Stream streamResponse;
    }

    public delegate CookieCollection CookieParser(HttpWebResponse response);

    [Obsolete("Use HttpClient instead. This class is retained only for BoeingVIP compatibility.")]
    public class HttpConnection
    {
        private CookieContainer m_CookieContainer;
        private bool m_UseCookieContainer;
        private CookieParser m_ParseCookies;
        private bool m_PostMode;
        private Dictionary<string, string> m_PostData;
        private bool m_EnableCookies;
        private CookieCollection m_SendCookies;
        private CookieCollection m_RecvCookies;

        public static ManualResetEvent allDone = new ManualResetEvent(false);

        private const int DefaultTimeout = 30000;

        public string ContentType  { get; set; } = "application/x-www-form-urlencoded";
        public string UserAgent    { get; set; } = "Mozilla/4.0 (compatible; MSIE 6.0; Windows NT 5.1; SV1; .NET CLR 1.1.4322)";
        public string Referer      { get; set; }
        public bool   KeepLive     { get; set; }
        public bool   SyncMode     { get; set; }

        public CookieCollection Cookies         => m_RecvCookies;
        public CookieContainer  CookieContainer => m_CookieContainer;

        public bool EnableCookies
        {
            get => m_EnableCookies;
            set
            {
                m_EnableCookies = value;
                m_SendCookies ??= new CookieCollection();
            }
        }

        public bool PostMode
        {
            get => m_PostMode;
            set
            {
                m_PostMode = value;
                if (m_PostMode) m_PostData ??= new Dictionary<string, string>();
            }
        }

        public bool UseCookieContainer
        {
            get => m_UseCookieContainer;
            set
            {
                m_UseCookieContainer = value;
                m_CookieContainer = value ? new CookieContainer() : null;
            }
        }

        public void SetCookieParser(CookieParser parser) => m_ParseCookies = parser;

        public void AddPostData(string key, string value)
        {
            m_PostData ??= new Dictionary<string, string>();
            m_PostData[key] = value;
        }

        public void ClearPostData() => m_PostData = null;

        public void AddCookies(CookieCollection cookies) => m_SendCookies.Add(cookies);
        public void AddCookie(Cookie cookie)              => m_SendCookies.Add(cookie);
        public void AddCookie(string key, string value)   => m_SendCookies.Add(new Cookie(key, value));
        public void ClearCookies()                        => m_SendCookies = null;

        private static void _TimeoutCallback(object state, bool timedOut)
        {
            if (timedOut)
                ((HttpWebRequest)state)?.Abort();
        }

        private static void _ResponseCallback(IAsyncResult asynchronousResult)
        {
            try
            {
                var state = (RequestState)asynchronousResult.AsyncState;
                state.response = (HttpWebResponse)state.request.EndGetResponse(asynchronousResult);
                var stream = state.response.GetResponseStream();
                state.streamResponse = stream;
                stream.BeginRead(state.BufferRead, 0, state.BufferRead.Length, _ReadCallBack, state);
                return;
            }
            catch (WebException ex)  { Console.WriteLine($"\nMessage:{ex.Message}"); }
            catch (Exception ex)     { Console.WriteLine($"\nMessage:{ex.Message}"); }
            allDone.Set();
        }

        private static void _ReadCallBack(IAsyncResult asyncResult)
        {
            try
            {
                var state = (RequestState)asyncResult.AsyncState;
                var stream = state.streamResponse;
                int read = stream.EndRead(asyncResult);
                if (read > 0)
                {
                    state.requestData.Append(Encoding.ASCII.GetString(state.BufferRead, 0, read));
                    stream.BeginRead(state.BufferRead, 0, state.BufferRead.Length, _ReadCallBack, state);
                    return;
                }
                stream.Close();
            }
            catch (WebException ex) { Console.WriteLine($"\nMessage:{ex.Message}"); }
            allDone.Set();
        }

        private string _openAsyncURL(HttpWebRequest request)
        {
            try
            {
                var state = new RequestState { request = request };
                allDone.Reset();
                var result = request.BeginGetResponse(_ResponseCallback, state);
                ThreadPool.RegisterWaitForSingleObject(result.AsyncWaitHandle, _TimeoutCallback, request, DefaultTimeout, true);
                allDone.WaitOne();
                _setCookies(state.response);
                state.response.Close();
                return state.requestData.ToString();
            }
            catch (WebException) { return string.Empty; }
            catch (Exception ex) { Console.WriteLine($"Message: {ex.Message}"); return null; }
        }

        private void _setCookies(HttpWebResponse response)
        {
            if (!m_EnableCookies || response is null) return;

            if (m_ParseCookies is not null)
            {
                m_RecvCookies = m_ParseCookies(response);
                return;
            }

            m_RecvCookies = response.Cookies;
            if (m_RecvCookies is null || m_RecvCookies.Count == 0)
            {
                try
                {
                    const string pattern = @"Set-Cookie:\s*([^=]+)=([^;]+);\s*";
                    var mc = Regex.Matches(response.Headers.ToString(), pattern);
                    if (mc.Count > 0)
                    {
                        m_RecvCookies = new CookieCollection();
                        foreach (Match m in mc)
                            m_RecvCookies.Add(new Cookie(m.Groups[1].Value, m.Groups[2].Value));
                    }
                }
                catch { m_RecvCookies = null; }
            }
        }

        private string _openSyncURL(HttpWebRequest httpRequest)
        {
            HttpWebResponse response = null;
            string retStr = string.Empty;
            try
            {
                response = (HttpWebResponse)httpRequest.GetResponse();
                Stream responseStream = response.GetResponseStream();
                string compression = response.ContentEncoding.ToLower();
                if (compression.Contains("deflate"))
                    responseStream = new DeflateStream(responseStream, CompressionMode.Decompress);
                else if (compression.Contains("gzip"))
                    responseStream = new GZipStream(responseStream, CompressionMode.Decompress);

                if (m_UseCookieContainer)
                    m_CookieContainer = httpRequest.CookieContainer;

                retStr = new StreamReader(responseStream).ReadToEnd();
                if (string.IsNullOrEmpty(retStr) && response.StatusCode == HttpStatusCode.Redirect)
                {
                    var m = Regex.Match(response.Headers.ToString(), @"Location:\s*(\S+)");
                    if (m.Success) retStr = m.Groups[1].Value;
                }
                _setCookies(response);
            }
            catch (WebException ex)
            {
                response = (HttpWebResponse)ex.Response;
                if (response is not null)
                    retStr = new StreamReader(response.GetResponseStream()).ReadToEnd();
                else
                    Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            finally { response?.Close(); }

            return retStr;
        }

        public string OpenURL(string url, bool autoRedirect = true)
        {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.KeepAlive         = KeepLive;
            request.UserAgent         = UserAgent;
            request.ContentType       = ContentType;
            request.ReadWriteTimeout  = DefaultTimeout;
            request.Timeout           = DefaultTimeout;
            request.AllowAutoRedirect = autoRedirect;

            if (m_UseCookieContainer)
                request.CookieContainer = m_CookieContainer;

            if (m_EnableCookies && m_SendCookies?.Count > 0)
                request.Headers.Add(HttpRequestHeader.Cookie, _formatCookies());

            if (!string.IsNullOrEmpty(Referer))
                request.Referer = Referer;

            if (m_PostMode)
            {
                request.Method = "POST";
                byte[] postData = Encoding.ASCII.GetBytes(_formatPostData());
                request.ContentLength = postData.Length;
                try
                {
                    using var writer = request.GetRequestStream();
                    writer.Write(postData, 0, postData.Length);
                }
                catch { return null; }
            }
            else
            {
                request.Method = "GET";
            }

            m_RecvCookies = null;
            return SyncMode ? _openSyncURL(request) : _openAsyncURL(request);
        }

        private string _formatPostData()
        {
            var sb = new StringBuilder();
            foreach (var kv in m_PostData)
            {
                if (sb.Length > 0) sb.Append('&');
                sb.Append(kv.Key).Append('=').Append(kv.Value);
            }
            return sb.ToString();
        }

        private string _formatCookies()
        {
            var sb = new StringBuilder();
            foreach (Cookie c in m_SendCookies)
            {
                if (sb.Length > 0) sb.Append("; ");
                sb.Append(c.Name).Append('=').Append(c.Value);
            }
            return sb.ToString();
        }
    }
}
