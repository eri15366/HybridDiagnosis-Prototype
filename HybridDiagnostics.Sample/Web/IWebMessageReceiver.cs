using HybridDiagnostics.src;
namespace HybridDiagnostics.Sample.Web;

public interface IWebMessageReceiver
{
    Task ThrowTestNETErrorAsync();

    Task ReceiveMessageAsync(string message);

    Task RecordDiagnosticAsync(DiagnosticEvent entry);
}
