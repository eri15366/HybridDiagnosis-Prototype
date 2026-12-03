using System.Diagnostics;
using Microsoft.Extensions.Logging;
namespace HybridDiagnostics.src
{
    // All the code in this file is included in all platforms.
    public class DiagnosticService
    {
        private int logNumber = 0;
        private readonly ILogger<DiagnosticService> logger;

        private readonly List<DiagnosticEvent> events = new(); // Readonly field - cannot be replaced - Actual storage

        public IReadOnlyList<DiagnosticEvent> Events => events.AsReadOnly(); // Exposed property accessed by default getter

        // Notification declaration for DiagnosticEvents changing
        public event EventHandler? EventsChanged;


        public DiagnosticService(ILogger<DiagnosticService> logger)
        {
            this.logger = logger;
        }


        public void Record(DiagnosticEvent entry)
        {
            entry.LogNumber = ++logNumber;
            events.Add(entry);

            if (events.Count > 500)
            {
                events.RemoveAt(0);
            }

            var level = entry.DiagnosticSeverity switch
            {
                Severity.Debug => LogLevel.Debug,
                Severity.Warning => LogLevel.Warning,
                Severity.Error => LogLevel.Error,
                _ => throw new ArgumentOutOfRangeException(nameof(entry.DiagnosticSeverity))
            };

            logger.Log(
                level,
                "{Phase} {Operation} | CallId={CallId} | Duration={Duration} | {Details}",
                entry.DiagnosticPhase,
                entry.Operation,
                entry.CallId,
                entry.ElapsedTime,
                entry.Message);

            // Call notification
            EventsChanged?.Invoke(this, EventArgs.Empty);
        }

        

        //public DiagnosticEvent GetEvent()
        //{
        //    return new DiagnosticEvent {
        //        Timestamp = DateTimeOffset.UtcNow,
        //        CallId = CurrentCallId.ToString(),
        //        DiagnosticPhase = Phase.Started,
        //        DiagnosticSeverity = Severity.Debug
        //    };
        //}

        public void Clear()
        {
            events.Clear();
            EventsChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
