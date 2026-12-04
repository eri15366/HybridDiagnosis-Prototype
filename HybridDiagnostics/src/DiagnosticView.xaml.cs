using CommunityToolkit.Mvvm.Input;

namespace HybridDiagnostics.src;

public partial class DiagnosticView : ContentView
{
    public bool IsShowingSingleCall => selectedCallId.HasValue;
    public bool IsShowingAllCalls => !IsShowingSingleCall;
    private DiagnosticService? diagnosticService;

    private Guid? selectedCallId;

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

    [RelayCommand]
    private void ShowCall(Guid callId) => SetSelectedCall(callId);

    [RelayCommand]
    private void ReturnToCalls() => SetSelectedCall(null);

    private void SetSelectedCall(Guid? callId)
    {
        selectedCallId = callId;

        // Notify maui elements the booleans may have changed - toggle visibility
        OnPropertyChanged(nameof(IsShowingSingleCall));
        OnPropertyChanged(nameof(IsShowingAllCalls));
        RefreshEvents();
    }

    private void RefreshEvents()
	{
        if (selectedCallId is Guid callId)
        {
            eventList.ItemsSource = diagnosticService?.Events.Where(entry => entry.CallId == callId).ToArray();

            return;
        }

        var selectedSeverity = severityPicker.SelectedItem;
        var selectedPhase = phasePicker.SelectedItem;


        eventList.ItemsSource = diagnosticService?.Events.Where(entry => (selectedSeverity is not Severity severity ||
            entry.DiagnosticSeverity == severity) && (selectedPhase is not Phase phase || entry.DiagnosticPhase == phase)).ToArray();
	}
}