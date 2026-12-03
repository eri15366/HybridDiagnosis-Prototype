using HybridDiagnostics.src;
using Microsoft.Maui.Dispatching;

namespace HybridDiagnostics.Sample.Web
{
    public class WebMessageReceiver : IWebMessageReceiver
    {
        private readonly DiagnosticService diagnosticService;
        private readonly IDispatcher dispatcher;

        public Func<string, Task>? MessageHandler { private get; set; }

        public WebMessageReceiver(DiagnosticService diagnosticService, IDispatcher dispatcher)
        {
            this.diagnosticService = diagnosticService;
            this.dispatcher = dispatcher;
        }

        public Task ReceiveMessageAsync(string message)
        {
            var handler = MessageHandler ?? throw new InvalidOperationException("No message handler has been configured");
            return handler(message);

        }

        public Task RecordDiagnosticAsync(DiagnosticEvent entry)
        {
            return dispatcher.DispatchAsync(() => diagnosticService.Record(entry));
        }

        public async Task ThrowDiagnosticErrorAsync()
        {
            await Task.Delay(100);

            throw new InvalidOperationException("Deliberate .NET failure");
        }
    }
}
