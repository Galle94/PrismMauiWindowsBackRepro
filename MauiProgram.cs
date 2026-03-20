using Microsoft.Extensions.Logging;

namespace PrismMauiWindowsBackRepro;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			})
			.UsePrism(prism => prism
				.RegisterTypes(container =>
				{
					container.RegisterForNavigation<MainPage, MainPageViewModel>();
					container.RegisterForNavigation<TransitionDetailPage, TransitionDetailViewModel>();
				})
				.CreateWindow(async (_, navigation) =>
				{
					await navigation.NavigateAsync(new Uri("/NavigationPage/MainPage", UriKind.Relative), new Prism.Navigation.NavigationParameters());
				}));

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
