namespace HybridDiagnostics.src;

public partial class DiagnosticView : ContentView
{

    private DiagnosticService? diagnosticService;

    public DiagnosticView()
	{
		InitializeComponent();
        InitialisePickers();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

    }

    private void InitialisePickers()
    {
        severityPicker.ItemsSource = new object[]
        {
            "All", Severity.Debug, Severity.Warning, Severity.Error
        };

        phasePicker.ItemsSource = new object[]
        {
            "All", Phase.Started, Phase.Completed, Phase.Failed, Phase.Slow
        };

        severityPicker.SelectedIndex = 0;
        phasePicker.SelectedIndex = 0;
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

    private void OnFilterChanged(object? sender, EventArgs e)
    {
        RefreshEvents();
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
       
        var selectedSeverity = severityPicker.SelectedItem;
        var selectedPhase = phasePicker.SelectedItem;


        eventList.ItemsSource = diagnosticService?.Events.Where(entry => (selectedSeverity is not Severity severity ||
            entry.DiagnosticSeverity == severity) && (selectedPhase is not Phase phase || entry.DiagnosticPhase == phase)).ToArray();
	}
}