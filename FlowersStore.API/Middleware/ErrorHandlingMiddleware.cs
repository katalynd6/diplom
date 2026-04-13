using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json;
using FlowersStore.API.Models;

namespace FlowersStore.API.Handlers
{
    public class ErrorHandlingHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                // Логирование ошибки
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");

                return HandleException(request, ex);
            }
        }

        private HttpResponseMessage HandleException(HttpRequestMessage request, Exception exception)
        {
            var response = ApiResponse<object>.Error(exception.Message, 500);

            var json = JsonConvert.SerializeObject(response, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            return request.CreateResponse(HttpStatusCode.InternalServerError, response);
        }
    }
}