using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Moq;
using Shouldly;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Xunit;
using Zametek.Contract.ProjectPlan;
using Zametek.Common.ProjectPlan;

namespace Zametek.View.ProjectPlan.Tests.GraphManagement
{
    /// <summary>
    /// UI binding and visibility tests for DependencyGraphManagerView network-error banner.
    ///
    /// CONTRACT DEFINED FOR frontend-agent (XAML implementation):
    ///   - A Panel/Border with Name="networkErrorBanner" must be placed above the ScrollViewer.
    ///     Its IsVisible property must bind to IsNetworkError (Mode=OneWay).
    ///   - A TextBlock with Name="networkErrorText" inside the banner must bind to NetworkErrorMessage.
    ///   - A Button with Name="retryButton" inside the banner must bind Command to RetryCommand.
    ///   - ScrollViewer named "viewer" must remain in the tree regardless of banner state.
    ///   - Slider named "zoomer" must remain in the tree regardless of banner state.
    ///   - Banner overlays the diagram (Grid/Panel with ZIndex or DockPanel.Dock=Top) —
    ///     ScrollViewer is NOT removed from the tree when banner shows.
    /// </summary>
    public class DependencyGraphManagerViewTests
    {
        #region Factories

        private static FakeViewModel AViewModel(
            bool isNetworkError = false,
            string? networkErrorMessage = null,
            ICommand? retryCommand = null,
            ICommand? saveCommand = null,
            BaseTheme baseTheme = BaseTheme.Light) =>
            new FakeViewModel
            {
                IsNetworkError = isNetworkError,
                NetworkErrorMessage = networkErrorMessage,
                RetryCommand = retryCommand ?? new RelayCommand(() => { }),
                SaveDependencyGraphImageFileCommand = saveCommand ?? new RelayCommand(() => { }),
                BaseTheme = baseTheme,
            };

        private static Window ShowViewInWindow(IDependencyGraphManagerViewModel viewModel)
        {
            var view = new DependencyGraphManagerView { DataContext = viewModel };
            var window = new Window { Width = 800, Height = 600, Content = view };
            window.Show();
            Dispatcher.UIThread.RunJobs();
            return window;
        }

        #endregion

        #region Banner visibility — IsNetworkError=false → banner hidden

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void Banner_ShouldNotBeVisible_WhenIsNetworkErrorIsFalse()
        {
            // Given: ViewModel reports no network error
            var viewModel = AViewModel(isNetworkError: false);
            var window = ShowViewInWindow(viewModel);

            // When: the view is displayed
            var banner = window.FindDescendant<Panel>("networkErrorBanner");

            // Then: banner panel is either absent or not visible
            (banner is null || !banner.IsVisible).ShouldBeTrue();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void Banner_ShouldBeVisible_WhenIsNetworkErrorIsTrue()
        {
            // Given: ViewModel reports an active network error
            var viewModel = AViewModel(
                isNetworkError: true,
                networkErrorMessage: "Cannot reach plantuml.com");
            var window = ShowViewInWindow(viewModel);

            // When: the view is displayed
            var banner = window.FindDescendant<Panel>("networkErrorBanner");

            // Then: banner panel exists and is visible
            banner.ShouldNotBeNull();
            banner!.IsVisible.ShouldBeTrue();

            window.Close();
        }

        #endregion

        #region Banner text — NetworkErrorMessage binding

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void BannerText_ShouldDisplayNetworkErrorMessage_WhenBannerIsVisible()
        {
            // Given: ViewModel has a specific network error message
            const string errorMessage = "Connection refused: plantuml.com:443";
            var viewModel = AViewModel(
                isNetworkError: true,
                networkErrorMessage: errorMessage);
            var window = ShowViewInWindow(viewModel);

            // When: the banner text block is located
            var textBlock = window.FindDescendant<TextBlock>("networkErrorText");

            // Then: it displays the error message from the ViewModel
            textBlock.ShouldNotBeNull();
            textBlock!.Text.ShouldBe(errorMessage);

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void BannerText_ShouldUpdateWhenNetworkErrorMessageChanges()
        {
            // Given: ViewModel starts with one error message
            const string initialMessage = "Network unreachable";
            const string updatedMessage = "Request timed out after 30 s";

            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: initialMessage);
            var window = ShowViewInWindow(viewModel);

            var textBlock = window.FindDescendant<TextBlock>("networkErrorText");
            textBlock.ShouldNotBeNull();
            textBlock!.Text.ShouldBe(initialMessage);

            // When: the error message changes on the ViewModel
            viewModel.NetworkErrorMessage = updatedMessage;
            Dispatcher.UIThread.RunJobs();

            // Then: banner text reflects the new message
            textBlock.Text.ShouldBe(updatedMessage);

            window.Close();
        }

        #endregion

        #region RetryCommand — button click invokes command

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void RetryButton_Click_ShouldExecuteRetryCommand()
        {
            // Given: ViewModel with a trackable RetryCommand
            bool commandExecuted = false;
            ICommand retryCommand = new RelayCommand(() => commandExecuted = true);
            var viewModel = AViewModel(
                isNetworkError: true,
                networkErrorMessage: "Network error",
                retryCommand: retryCommand);
            var window = ShowViewInWindow(viewModel);

            var retryButton = window.FindDescendant<Button>("retryButton");
            retryButton.ShouldNotBeNull();

            // When: the retry button is clicked
            retryButton!.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            Dispatcher.UIThread.RunJobs();

            // Then: RetryCommand was executed
            commandExecuted.ShouldBeTrue();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void RetryButton_ShouldBeInBanner_AndEnabled_WhenIsNetworkErrorIsTrue()
        {
            // Given: network error is active
            var viewModel = AViewModel(
                isNetworkError: true,
                networkErrorMessage: "Timeout");
            var window = ShowViewInWindow(viewModel);

            // When: retry button is located
            var retryButton = window.FindDescendant<Button>("retryButton");

            // Then: button exists and is enabled
            retryButton.ShouldNotBeNull();
            retryButton!.IsEnabled.ShouldBeTrue();

            window.Close();
        }

        #endregion

        #region Banner transition — IsNetworkError changes true→false

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void Banner_ShouldDisappear_WhenIsNetworkErrorChangesFromTrueToFalse()
        {
            // Given: ViewModel initially has a network error
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Error");
            var window = ShowViewInWindow(viewModel);

            var banner = window.FindDescendant<Panel>("networkErrorBanner");
            banner.ShouldNotBeNull();
            banner!.IsVisible.ShouldBeTrue();

            // When: IsNetworkError transitions to false
            viewModel.IsNetworkError = false;
            Dispatcher.UIThread.RunJobs();

            // Then: banner is no longer visible
            banner.IsVisible.ShouldBeFalse();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void Banner_ShouldAppearAndDisappearInRapidSuccession_WithoutCrashing()
        {
            // Given: ViewModel that will toggle IsNetworkError rapidly
            var viewModel = AViewModel(isNetworkError: false);
            var window = ShowViewInWindow(viewModel);

            // When: toggling IsNetworkError true→false five times in rapid succession
            for (int i = 0; i < 5; i++)
            {
                viewModel.IsNetworkError = !viewModel.IsNetworkError;
                viewModel.NetworkErrorMessage = viewModel.IsNetworkError ? $"Error #{i}" : null;
                Dispatcher.UIThread.RunJobs();
            }

            // Then: view is still functional, banner state matches final IsNetworkError value
            var banner = window.FindDescendant<Panel>("networkErrorBanner");
            if (banner is not null)
            {
                banner.IsVisible.ShouldBe(viewModel.IsNetworkError);
            }
            // Reaching this line without exception confirms stability

            window.Close();
        }

        #endregion

        #region SVG diagram remains visible when banner is shown

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ScrollViewer_ShouldRemainInVisualTree_WhenBannerIsVisible()
        {
            // Given: active network error (banner shown)
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Network down");
            var window = ShowViewInWindow(viewModel);

            // When: searching for the scroll viewer behind the banner
            var scrollViewer = window.FindDescendant<ScrollViewer>("viewer");

            // Then: ScrollViewer still exists in the visual tree (diagram not cleared)
            scrollViewer.ShouldNotBeNull();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ScrollViewer_ShouldRemainInVisualTree_WhenBannerIsNotVisible()
        {
            // Given: no network error (banner hidden)
            var viewModel = AViewModel(isNetworkError: false);
            var window = ShowViewInWindow(viewModel);

            // When: searching for the scroll viewer
            var scrollViewer = window.FindDescendant<ScrollViewer>("viewer");

            // Then: ScrollViewer is present (normal operation)
            scrollViewer.ShouldNotBeNull();

            window.Close();
        }

        #endregion

        #region Zoom slider remains functional when banner is shown

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ZoomSlider_ShouldRemainInVisualTree_WhenBannerIsVisible()
        {
            // Given: active network error
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Unreachable");
            var window = ShowViewInWindow(viewModel);

            // When: searching for the zoom slider
            var slider = window.FindDescendant<Slider>("zoomer");

            // Then: slider is present and enabled (not blocked by banner)
            slider.ShouldNotBeNull();
            slider!.IsEnabled.ShouldBeTrue();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ZoomSlider_ShouldAcceptValueChange_WhenBannerIsVisible()
        {
            // Given: banner is active
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Error");
            var window = ShowViewInWindow(viewModel);

            var slider = window.FindDescendant<Slider>("zoomer");
            slider.ShouldNotBeNull();
            const double newZoom = 2.0;

            // When: zoom value is changed (simulating slider interaction)
            slider!.Value = newZoom;
            Dispatcher.UIThread.RunJobs();

            // Then: slider accepted the new value (banner does not intercept slider state)
            slider.Value.ShouldBe(newZoom);

            window.Close();
        }

        #endregion

        #region Context menu remains functional when banner is shown

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ContextMenu_ShouldBeAttachedToScrollViewer_WhenBannerIsVisible()
        {
            // Given: network error is active
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Down");
            var window = ShowViewInWindow(viewModel);

            // When: the ScrollViewer's context menu is inspected
            var scrollViewer = window.FindDescendant<ScrollViewer>("viewer");
            scrollViewer.ShouldNotBeNull();

            // Then: context menu is still attached (not removed when banner shows)
            scrollViewer!.ContextMenu.ShouldNotBeNull();

            window.Close();
        }

        #endregion

        #region Edge case — long error message wraps in banner

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void BannerText_ShouldDisplayVeryLongErrorMessage_WithoutTruncation()
        {
            // Given: an extremely long network error message
            const string longMessage =
                "Unable to establish connection to the remote PlantUML rendering server at https://www.plantuml.com/plantuml/svg/ " +
                "after 3 retries. The server returned no response within the 30-second timeout window. " +
                "Please check your internet connection, corporate proxy settings, or try again later. " +
                "Error code: ECONNREFUSED (connection actively refused by the target machine on port 443).";

            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: longMessage);
            var window = ShowViewInWindow(viewModel);

            // When: the banner text block renders the long message
            var textBlock = window.FindDescendant<TextBlock>("networkErrorText");
            textBlock.ShouldNotBeNull();

            // Then: full message is present in the bound text (wrapping does not truncate the binding)
            textBlock!.Text.ShouldBe(longMessage);

            window.Close();
        }

        #endregion

        #region Edge case — keyboard navigation not blocked by banner

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void ZoomSlider_ShouldBeKeyboardFocusable_WhenBannerIsVisible()
        {
            // Given: banner is shown
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Network issue");
            var window = ShowViewInWindow(viewModel);

            var slider = window.FindDescendant<Slider>("zoomer");
            slider.ShouldNotBeNull();

            // When: focus is requested on the zoom slider
            bool focused = slider!.Focus();
            Dispatcher.UIThread.RunJobs();

            // Then: slider can receive keyboard focus (banner is not a focus trap)
            focused.ShouldBeTrue();

            window.Close();
        }

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void RetryButton_ShouldBeKeyboardFocusable_WhenBannerIsVisible()
        {
            // Given: banner is shown
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: "Error");
            var window = ShowViewInWindow(viewModel);

            var retryButton = window.FindDescendant<Button>("retryButton");
            retryButton.ShouldNotBeNull();

            // When: focus is requested on the retry button
            bool focused = retryButton!.Focus();
            Dispatcher.UIThread.RunJobs();

            // Then: retry button accepts keyboard focus (accessible via Tab)
            focused.ShouldBeTrue();

            window.Close();
        }

        #endregion

        #region Edge case — null NetworkErrorMessage does not crash banner

        [AvaloniaFact]
        [Trait("Category", "UI")]
        public void Banner_ShouldHandleNullNetworkErrorMessage_WhenIsNetworkErrorIsTrue()
        {
            // Given: IsNetworkError=true but NetworkErrorMessage is null
            var viewModel = AViewModel(isNetworkError: true, networkErrorMessage: null);
            var window = ShowViewInWindow(viewModel);

            // When: the banner text block is found
            var textBlock = window.FindDescendant<TextBlock>("networkErrorText");

            // Then: no exception; text is null or empty (safe null-binding contract)
            if (textBlock is not null)
            {
                (textBlock.Text is null || textBlock.Text.Length == 0).ShouldBeTrue();
            }

            window.Close();
        }

        #endregion
    }

    /// <summary>
    /// Concrete fake ViewModel used as a real test object instead of a mock.
    /// Implements INotifyPropertyChanged so Avalonia bindings update on property changes.
    /// </summary>
    internal sealed class FakeViewModel : IDependencyGraphManagerViewModel
    {
        private bool _isNetworkError;
        private string? _networkErrorMessage;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsNetworkError
        {
            get => _isNetworkError;
            set
            {
                _isNetworkError = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNetworkError)));
            }
        }

        public string? NetworkErrorMessage
        {
            get => _networkErrorMessage;
            set
            {
                _networkErrorMessage = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NetworkErrorMessage)));
            }
        }

        public ICommand RetryCommand { get; init; } = new RelayCommand(() => { });
        public ICommand SaveDependencyGraphImageFileCommand { get; init; } = new RelayCommand(() => { });
        public BaseTheme BaseTheme { get; init; } = BaseTheme.Light;
        public bool IsBusy { get; } = false;
        public bool HasStaleOutputs { get; } = false;
        public bool HasCompilationErrors { get; } = false;
        public string DependencyGraphData { get; } = string.Empty;

        public void KillSubscriptions() { }
        public void Dispose() { }
        public Task SaveDependencyGraphImageFileAsync(string? filename) => Task.CompletedTask;
        public void BuildDependencyGraphDiagramData() { }
        public void BuildDependencyGraphDiagramImage() { }
    }

    /// <summary>
    /// Minimal ICommand implementation for test doubles.
    /// </summary>
    internal sealed class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged { add { } remove { } }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();
    }

    /// <summary>
    /// Visual tree traversal helpers — breadth-first search for named controls.
    /// </summary>
    internal static class ControlExtensions
    {
        public static T? FindDescendant<T>(this Control root, string name)
            where T : Control
        {
            var queue = new Queue<Control>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                Control current = queue.Dequeue();

                if (current is T typed && current.Name == name)
                {
                    return typed;
                }

                foreach (Control child in current.GetVisualChildren().OfType<Control>())
                {
                    queue.Enqueue(child);
                }
            }

            return null;
        }

        public static T? FindDescendant<T>(this Window window, string name)
            where T : Control
        {
            if (window.Content is Control content)
            {
                return content.FindDescendant<T>(name);
            }

            return null;
        }
    }
}
