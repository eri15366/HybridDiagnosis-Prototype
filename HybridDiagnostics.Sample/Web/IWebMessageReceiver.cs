using HybridDiagnostics.src;
namespace HybridDiagnostics.Sample.Web;

public interface IWebMessageReceiver
{
    Task ThrowDiagnosticErrorAsync();

    Task ReceiveMessageAsync(string message);

    Task RecordDiagnosticAsync(DiagnosticEvent entry);
}
