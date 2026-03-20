using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;

namespace PrismMauiWindowsBackRepro;

public sealed class MainPageViewModel : BindableBase, INavigationAware
{
	private readonly INavigationService _navigationService;

	public MainPageViewModel(INavigationService navigationService)
	{
		_navigationService = navigationService;
		OpenReproCommand = new DelegateCommand(OpenReproAsync);
		DiagnosticsJournal.Add($"MainPageViewModel constructed ({navigationService.GetType().FullName})");
	}

	public DelegateCommand OpenReproCommand { get; }

	private async void OpenReproAsync()
	{
		DiagnosticsJournal.Add("MainPageViewModel NavigateAsync -> TransitionDetailPage");
		await _navigationService.NavigateAsync(nameof(TransitionDetailPage));
	}

	public void OnNavigatedFrom(INavigationParameters parameters)
	{
		DiagnosticsJournal.Add("MainPageViewModel OnNavigatedFrom");
	}

	public void OnNavigatedTo(INavigationParameters parameters)
	{
		DiagnosticsJournal.Add($"MainPageViewModel OnNavigatedTo ({DescribeParameters(parameters)})");
	}

	private static string DescribeParameters(INavigationParameters parameters)
	{
		return string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value}"));
	}
}
