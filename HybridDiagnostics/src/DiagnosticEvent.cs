using System;
using System.Collections.Generic;
using System.Text;

namespace HybridDiagnostics.src
{
    public enum Phase { Started, Completed, Failed, Slow }

    public enum Severity { Debug, Warning, Error }

    public class DiagnosticEvent
    {
        public int LogNumber { get; set; }
        public DateTimeOffset Timestamp { get; init; }

        public string Source { get; init; } = string.Empty;

        public string Operation { get; init; } = string.Empty;

        public Guid CallId { get; init; } = Guid.Empty;

        public Phase DiagnosticPhase { get; init; }

        public Severity DiagnosticSeverity { get; init; }

        public string Message { get; init; } = string.Empty;

        public TimeSpan? ElapsedTime { get; init; }


    }
}
