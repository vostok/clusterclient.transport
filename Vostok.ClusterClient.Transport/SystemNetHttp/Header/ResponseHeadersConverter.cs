using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using Vostok.Clusterclient.Core.Model;

namespace Vostok.Clusterclient.Transport.SystemNetHttp.Header
{
    internal static class ResponseHeadersConverter
    {
        public static Headers Convert(HttpResponseMessage responseMessage)
        {
            Headers.Builder headers = null;

            if (responseMessage?.Headers != null)
                headers = Add(headers, responseMessage.Headers);

            if (responseMessage?.Content?.Headers != null)
                headers = Add(headers, responseMessage.Content.Headers);

            return headers?.Build() ?? Headers.Empty;
        }

        public static Headers Convert(HttpResponseHeaders responseHeaders)
        {
            return responseHeaders == null ? Headers.Empty : Add(null, responseHeaders)?.Build() ?? Headers.Empty;
        }

        private static Headers.Builder Add(Headers.Builder headers, HttpHeaders responseHeaders)
        {
            foreach (var pair in responseHeaders)
            {
                headers ??= new Headers.Builder();
                headers.Set(pair.Key, FlattenValue(pair.Value));
            }
            return headers;
        }

        private static string FlattenValue(IEnumerable<string> value)
        {
            if (value is IList<string> valuesList && valuesList.Count == 1)
                return valuesList[0];

            return string.Join(",", value);
        }
    }
}
