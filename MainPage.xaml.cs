namespace PrismMauiWindowsBackRepro;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		NavigationPage.SetHasNavigationBar(this, false);
		DiagnosticsList.ItemsSource = DiagnosticsJournal.Entries;
	}

	private void OnClearDiagnosticsClicked(object? sender, EventArgs e)
	{
		DiagnosticsJournal.Clear();
	}
}
