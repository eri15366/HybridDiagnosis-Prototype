using HybridDiagnostics.src;
namespace HybridDiagnostics.Sample.Web;

public interface IWebMessageReceiver
{
    Task ReceiveMessageAsync(string message);

    Task RecordDiagnosticAsync(DiagnosticEvent entry);
}
