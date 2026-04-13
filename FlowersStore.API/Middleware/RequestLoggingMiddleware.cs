using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace FlowersStore.API.Handlers
{
    public class RequestLoggingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            // Логируем запрос
            LogRequest(request);

            // Выполняем запрос
            var response = await base.SendAsync(request, cancellationToken);

            stopwatch.Stop();

            // Логируем ответ
            LogResponse(request, response, stopwatch.ElapsedMilliseconds);

            return response;
        }

        private void LogRequest(HttpRequestMessage request)
        {
            var method = request.Method.Method;
            var path = request.RequestUri?.PathAndQuery ?? string.Empty;
            var clientIp = GetClientIp(request);

            Debug.WriteLine($"=== ЗАПРОС ===");
            Debug.WriteLine($"Метод: {method}");
            Debug.WriteLine($"Путь: {path}");
            Debug.WriteLine($"IP: {clientIp}");
            Debug.WriteLine($"Время: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

            // Логируем заголовки
            if (request.Headers != null)
            {
                Debug.WriteLine("Заголовки:");
                foreach (var header in request.Headers)
                {
                    Debug.WriteLine($"  {header.Key}: {string.Join(", ", header.Value)}");
                }
            }

            Debug.WriteLine("==============");
        }

        private void LogResponse(HttpRequestMessage request, HttpResponseMessage response, long elapsedMs)
        {
            var method = request.Method.Method;
            var path = request.RequestUri?.PathAndQuery ?? string.Empty;
            var statusCode = (int)response.StatusCode;

            Debug.WriteLine($"=== ОТВЕТ ===");
            Debug.WriteLine($"Метод: {method}");
            Debug.WriteLine($"Путь: {path}");
            Debug.WriteLine($"Статус: {statusCode} - {response.StatusCode}");
            Debug.WriteLine($"Время выполнения: {elapsedMs} ms");
            Debug.WriteLine($"Время: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            Debug.WriteLine("==============");
        }

        private string GetClientIp(HttpRequestMessage request)
        {
            if (request.Properties.ContainsKey("MS_HttpContext"))
            {
                var ctx = request.Properties["MS_HttpContext"] as System.Web.HttpContextBase;
                if (ctx != null)
                {
                    return ctx.Request.UserHostAddress;
                }
            }

            return "Unknown";
        }
    }
}