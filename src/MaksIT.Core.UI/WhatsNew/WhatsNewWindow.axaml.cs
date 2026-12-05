using Avalonia.Controls;
using Avalonia.Interactivity;
using MaksIT.Core.Desktop;


namespace MaksIT.Core.UI.WhatsNew;

public partial class WhatsNewWindow : Window {
  public WhatsNewWindow() {
    InitializeComponent();
  }

  /// <summary>
  /// Opens What's New non-modally and returns immediately (does not wait for Close).
  /// </summary>
  public static Task ShowIfNeededAsync(
    Window owner,
    string markdown,
    string currentVersion,
    string? seenVersion,
    bool settingsExisted,
    Action<string> remember) {
    ArgumentNullException.ThrowIfNull(owner);
    ArgumentNullException.ThrowIfNull(remember);

    if (string.IsNullOrWhiteSpace(currentVersion))
      return Task.CompletedTask;

    if (!settingsExisted) {
      remember(currentVersion);

      return Task.CompletedTask;
    }

    var notes = ReleaseNotes.AddedSince(markdown, seenVersion, currentVersion);

    if (notes.Count == 0)
      return Task.CompletedTask;

    var model = new WhatsNewViewModel(notes);
    var window = new WhatsNewWindow {
      DataContext = model,
      Icon = owner.Icon,
      WindowStartupLocation = WindowStartupLocation.CenterOwner
    };
    window.Closed += (_, _) => {
      if (model.DoNotShowAgain)
        remember(currentVersion);
    };
    window.Show(owner);

    return Task.CompletedTask;
  }

  /// <summary>
  /// Opens What's New non-modally. The returned task completes when the window closes.
  /// </summary>
  public static Task<bool> ShowAsync(Window owner, IReadOnlyList<ReleaseNote> notes) {
    ArgumentNullException.ThrowIfNull(owner);
    var model = new WhatsNewViewModel(notes);
    var window = new WhatsNewWindow {
      DataContext = model,
      Icon = owner.Icon,
      WindowStartupLocation = WindowStartupLocation.CenterOwner
    };
    var done = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    window.Closed += (_, _) => done.TrySetResult(model.DoNotShowAgain);
    window.Show(owner);

    return done.Task;
  }

  private void OnCloseClick(object? sender, RoutedEventArgs e) =>
    Close();
}
