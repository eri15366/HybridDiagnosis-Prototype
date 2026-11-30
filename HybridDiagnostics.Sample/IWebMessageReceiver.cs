namespace HybridDiagnostics.Sample;

public interface IWebMessageReceiver
{
    Task ReceiveMessageAsync(string message);
}
