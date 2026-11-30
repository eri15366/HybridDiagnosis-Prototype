using System.Diagnostics;

namespace HybridDiagnostics
{
    // All the code in this file is included in all platforms.
    public class DiagnosticService
    {
        public void Record(string source, string message)
        {
            Debug.WriteLine($"[{DateTime.Now:HH:mm:ss:ffff}] [{source}] {message}");
        }
    }
}
