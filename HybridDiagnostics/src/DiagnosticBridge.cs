using Java.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace HybridDiagnostics.src
{
    public class DiagnosticBridge
    {
        private readonly DiagnosticService diagnosticService;

        public DiagnosticBridge(DiagnosticService diagnosticService)
        {
            this.diagnosticService = diagnosticService;
        }


        public async Task TrackAsync(string source, string operation, Func<Task> action)
        {
            var callId = Guid.NewGuid();

            var timer = System.Diagnostics.Stopwatch.StartNew();

            diagnosticService.Record(new DiagnosticEvent
            {
                Timestamp = DateTimeOffset.UtcNow,
                Source = source,
                Operation = operation,
                CallId = callId,
                DiagnosticPhase = Phase.Started,
                DiagnosticSeverity = Severity.Debug,
                Message = $"Start from {source}"

            });
            try
            {
                await action();

                timer.Stop();

                diagnosticService.Record(new DiagnosticEvent
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Source = source,
                    Operation = operation,
                    CallId = callId,
                    DiagnosticPhase = Phase.Completed,
                    DiagnosticSeverity = Severity.Debug,
                    Message = $"Completed from {source}",
                    ElapsedTime = timer.Elapsed
                });
            }
            catch (Exception ex)
            {
                timer.Stop();

                diagnosticService.Record(new DiagnosticEvent
                {
                    Timestamp = DateTimeOffset.UtcNow,
                    Source = source,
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
