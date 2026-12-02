using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Scripts.Common.Log;
using VContainer;

namespace Scripts.Common.Core.RestApi
{
    public class RestApiServiceImpl : IRestApiService
    {
        [Inject] RestApiModel _model;
        [Inject] ILogService _log;

        public async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken,
            int timeoutMs)
        {
            var operation = _log.BeginOperation("HTTP", "RestApiServiceImpl.SendAsync", "Send",
                attributes: RequestAttributes(request));
            try
            {
                var response = await SendCoreAsync(request, cancellationToken, timeoutMs);
                CompleteResponse(operation, response);
                return response;
            }
            catch (Exception exception)
            {
                CompleteFailure(operation, exception);
                throw;
            }
        }

        public async Task<string> GetAsync(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            var operation = _log.BeginOperation("HTTP", "RestApiServiceImpl.GetAsync", "Get",
                attributes: RequestAttributes(request));
            try
            {
                using var response = await SendCoreAsync(request, CancellationToken.None,
                    _model.APIConfig.TimeoutMS);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    operation.Complete("Failed", LogLevelType.ERROR,
                        attributes: new Dictionary<string, object>
                        {
                            ["StatusCode"] = (int)response.StatusCode,
                            ["Reason"] = response.ReasonPhrase
                        });
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync();
                CompleteResponse(operation, response);
                return content;
            }
            catch (Exception exception)
            {
                CompleteFailure(operation, exception);
                return null;
            }
        }

        async Task<HttpResponseMessage> SendCoreAsync(HttpRequestMessage request,
            CancellationToken cancellationToken, int timeoutMs)
        {
            using var linkedCancellationTokenSource =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            if (timeoutMs > 0)
                linkedCancellationTokenSource.CancelAfter(timeoutMs);

            try
            {
                return await _model.Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                    linkedCancellationTokenSource.Token);
            }
            catch (OperationCanceledException exception) when (!cancellationToken.IsCancellationRequested)
            {
                throw new TimeoutException($"Request timed out after {timeoutMs}ms.", exception);
            }
        }

        static Dictionary<string, object> RequestAttributes(HttpRequestMessage request)
        {
            return new Dictionary<string, object>
            {
                ["Method"] = request.Method.Method,
                ["Uri"] = request.RequestUri?.ToString()
            };
        }

        static void CompleteResponse(LogOperationContext operation, HttpResponseMessage response)
        {
            operation.Complete(response.IsSuccessStatusCode ? "Succeeded" : "Failed",
                response.IsSuccessStatusCode ? LogLevelType.INFO : LogLevelType.ERROR,
                attributes: new Dictionary<string, object>
                {
                    ["StatusCode"] = (int)response.StatusCode,
                    ["Reason"] = response.ReasonPhrase
                });
        }

        static void CompleteFailure(LogOperationContext operation, Exception exception)
        {
            if (exception is TimeoutException)
                operation.Complete("TimedOut", LogLevelType.WARN, exception);
            else if (exception is OperationCanceledException)
                operation.Complete("Cancelled", LogLevelType.INFO);
            else
                operation.Complete("Failed", LogLevelType.ERROR, exception);
        }
    }
}
