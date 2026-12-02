using System.Diagnostics;
using Microsoft.Extensions.Logging;
namespace HybridDiagnostics.src
{
    // All the code in this file is included in all platforms.
    public class DiagnosticService
    {
        //public int CurrentCallId = 0;

        private readonly List<DiagnosticEvent> events = new(); // Readonly field - cannot be replaced - Actual storage

        public IReadOnlyList<DiagnosticEvent> Events => events.AsReadOnly(); // Exposed property accessed by default getter

        public void Record(DiagnosticEvent entry)
        {
            events.Add(entry);

            if (events.Count > 500)
            {
                events.RemoveAt(0);
            }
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
        }
    }
}
