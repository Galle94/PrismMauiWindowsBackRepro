using System.Collections.ObjectModel;

namespace PrismMauiWindowsBackRepro;

public static class DiagnosticsJournal
{
	private static readonly ObservableCollection<string> _entries = [];

	public static ReadOnlyObservableCollection<string> Entries { get; } = new(_entries);

	public static void Add(string message)
	{
		var entry = $"{DateTime.Now:HH:mm:ss.fff} {message}";
		MainThread.BeginInvokeOnMainThread(() =>
		{
			_entries.Insert(0, entry);
			if (_entries.Count > 100)
			{
				_entries.RemoveAt(_entries.Count - 1);
			}
		});
	}

	public static void Clear()
	{
		MainThread.BeginInvokeOnMainThread(_entries.Clear);
	}
}
