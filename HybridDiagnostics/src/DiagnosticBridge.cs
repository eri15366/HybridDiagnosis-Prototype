using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization.Metadata;

namespace HybridDiagnostics.src
{
    public class DiagnosticBridge
    {
        // Modify to change how long a call can go for max - Will warn upon timeout
        private const int SlowCallThresholdSeconds = 3;

        private readonly DiagnosticService diagnosticService;

        public DiagnosticBridge(DiagnosticService diagnosticService)
        {
            this.diagnosticService = diagnosticService;
        }

        public Task InvokeJavaScriptTrackedAsync(string functionName, object?[] parameters, JsonTypeInfo[] parameterTypes, HybridWebView hybridWebView)
        {
            return TrackAsync(functionName, () => hybridWebView.InvokeJavaScriptAsync(functionName, parameters, parameterTypes));
        }

        public async Task<T> AwaitWithSlowCallWarningAsync<T>(Task<T> pendingCall, string operation, Guid callId, System.Diagnostics.Stopwatch timer)
        {
            var warningCancellation = new CancellationTokenSource();
            var warningDelay = Task.Delay(TimeSpan.FromSeconds(SlowCallThresholdSeconds), warningCancellation.Token);

            await Task.WhenAny(pendingCall, warningDelay);
            warningCancellation.Cancel();

            if (!pendingCall.IsCompleted)
            {
                diagnosticService.Record(new DiagnosticEvent
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Source = ".NET -> js",
                    Operation = operation,
                    CallId = callId,
                    DiagnosticPhase = Phase.Slow,
                    DiagnosticSeverity = Severity.Warning,
                    Message = $"Call is still pending after {SlowCallThresholdSeconds} seconds.",
                    ElapsedTime = timer.Elapsed
                });
            }

            return await pendingCall;
        }

        // Overloaded operator for actions that do not return any result
        public Task TrackAsync(string operation, Func<Task> action)
        {
            return TrackAsync<bool>(operation, async () =>
            {
                await action();
                return true;
            });
        }

        public async Task<T> TrackAsync<T>(string operation, Func<Task<T>> action)
        {
            var callId = Guid.NewGuid();

            var timer = System.Diagnostics.Stopwatch.StartNew();

            diagnosticService.Record(new DiagnosticEvent
            {
                Timestamp = DateTimeOffset.UtcNow,
                Source = ".NET -> js",
                Operation = operation,
                CallId = callId,
                DiagnosticPhase = Phase.Started,
                DiagnosticSeverity = Severity.Debug,
                Message = $"Start from .NET"

            });
            try
            {
                var result = await AwaitWithSlowCallWarningAsync(action(), operation, callId, timer);

                timer.Stop();

                diagnosticService.Record(new DiagnosticEvent
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Source = ".NET -> js",
                    Operation = operation,
                    CallId = callId,
                    DiagnosticPhase = Phase.Completed,
                    DiagnosticSeverity = Severity.Debug,
                    Message = $"Completed from .NET",
                    ElapsedTime = timer.Elapsed
                });

                return result;
            }
            catch (Exception ex)
            {
                timer.Stop();

                diagnosticService.Record(new DiagnosticEvent
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Source = ".NET -> js",
                    Operation = operation,
                    CallId = callId,
                    DiagnosticPhase = Phase.Failed,
                    DiagnosticSeverity = Severity.Error,
                    Message = ex.ToString(),
                    ElapsedTime = timer.Elapsed
                });

                throw;
            }

        }

    }
}
