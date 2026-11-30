namespace HybridDiagnostics.Sample.Web;

public interface IWebMessageReceiver
{
    Task ReceiveMessageAsync(string message);
}
