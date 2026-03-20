using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;

namespace PrismMauiWindowsBackRepro;

public sealed class TransitionDetailViewModel : BindableBase, INavigationAware, IDestructible
{
	private readonly INavigationService _navigationService;
	private bool _isTakingOfflineOrders;

	public TransitionDetailViewModel(INavigationService navigationService)
	{
		_navigationService = navigationService;
		GoBackCommand = new DelegateCommand(GoBackAsync);
		IsTakingOfflineOrders = false;
		DiagnosticsJournal.Add($"TransitionDetailViewModel constructed ({navigationService.GetType().FullName})");

		PrimaryItems =
		[
			"Item A",
			"Item B",
			"Item C",
			"Item D"
		];

		SecondaryItems =
		[
			"Record 01",
			"Record 02",
			"Record 03",
			"Record 04",
			"Record 05"
		];
	}

	public DelegateCommand GoBackCommand { get; }

	public string OfflineBannerText => "Alert banner";

	public bool IsTakingOfflineOrders
	{
		get => _isTakingOfflineOrders;
		private set => SetProperty(ref _isTakingOfflineOrders, value);
	}

	public ObservableCollection<string> PrimaryItems { get; }

	public ObservableCollection<string> SecondaryItems { get; }

	private async void GoBackAsync()
	{
		IsTakingOfflineOrders = true;
		DiagnosticsJournal.Add("TransitionDetailViewModel IsTakingOfflineOrders = True");
		DiagnosticsJournal.Add("TransitionDetailViewModel GoBackAsync");
		await _navigationService.GoBackAsync();
	}

	public void OnNavigatedFrom(INavigationParameters parameters)
	{
		DiagnosticsJournal.Add("TransitionDetailViewModel OnNavigatedFrom");
	}

	public void OnNavigatedTo(INavigationParameters parameters)
	{
		DiagnosticsJournal.Add($"TransitionDetailViewModel OnNavigatedTo ({DescribeParameters(parameters)})");
	}

	public void Destroy()
	{
		DiagnosticsJournal.Add("TransitionDetailViewModel Destroy");
	}

	private static string DescribeParameters(INavigationParameters parameters)
	{
		return string.Join(", ", parameters.Select(p => $"{p.Key}={p.Value}"));
	}
}
