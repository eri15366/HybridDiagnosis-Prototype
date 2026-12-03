namespace HybridDiagnostics.src;

public partial class DiagnosticView : ContentView
{

    private DiagnosticService? diagnosticService;


    public DiagnosticView()
	{
		InitializeComponent();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

    }

    public void SetService(DiagnosticService service)
    {
        if (diagnosticService is not null)
        {
            diagnosticService.EventsChanged -= OnEventsChanged;
        }

        diagnosticService = service;

        if (IsLoaded)
        {
            diagnosticService.EventsChanged += OnEventsChanged;
        }

        RefreshEvents();
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        if (diagnosticService is not null)
        {
            diagnosticService.EventsChanged += OnEventsChanged;
        }

        RefreshEvents();
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        if (diagnosticService is not null)
        {
            diagnosticService.EventsChanged -= OnEventsChanged;
        }
    }


	private async void OnEventsChanged(object? sender, EventArgs e)
	{
		await Dispatcher.DispatchAsync(RefreshEvents);
	}

    private void OnClearClicked(object? sender, EventArgs e) {
        diagnosticService?.Clear();
    }

	
	private void RefreshEvents()
	{
		eventList.ItemsSource = diagnosticService?.Events.ToArray();
	}
}