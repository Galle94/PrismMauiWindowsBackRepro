namespace PrismMauiWindowsBackRepro;

public class DiagnosticContentPage : ContentPage
{
	public DiagnosticContentPage()
	{
		Loaded += (_, _) =>
		{
			DiagnosticsJournal.Add($"{PageTag} Loaded");
			var behaviors = Behaviors.Select(b => b.GetType().FullName).ToArray();
			DiagnosticsJournal.Add($"{PageTag} Behaviors: {(behaviors.Length == 0 ? "<none>" : string.Join(", ", behaviors))}");
		};
		Unloaded += (_, _) => DiagnosticsJournal.Add($"{PageTag} Unloaded");
		HandlerChanging += (_, _) => DiagnosticsJournal.Add($"{PageTag} HandlerChanging");
		HandlerChanged += (_, _) => DiagnosticsJournal.Add($"{PageTag} HandlerChanged");
	}

	protected string PageTag => GetType().Name;

	protected override void OnAppearing()
	{
		base.OnAppearing();
		DiagnosticsJournal.Add($"{PageTag} Appearing");
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		DiagnosticsJournal.Add($"{PageTag} Disappearing");
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		DiagnosticsJournal.Add($"{PageTag} BindingContextChanged -> {BindingContext?.GetType().Name ?? "<null>"}");
	}
}
