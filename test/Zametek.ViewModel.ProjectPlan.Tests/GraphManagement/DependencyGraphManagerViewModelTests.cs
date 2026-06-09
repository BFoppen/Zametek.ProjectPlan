using Moq;
using PlantUml.Net;
using Shouldly;
using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Zametek.Common.ProjectPlan;
using Zametek.Contract.ProjectPlan;

namespace Zametek.ViewModel.ProjectPlan.Tests.GraphManagement
{
    /// <summary>
    /// Unit tests for DependencyGraphManagerViewModel network error handling
    /// in BuildDependencyGraphDiagramDataAsync.
    ///
    /// CONTRACT DEFINED FOR backend-agent:
    ///   - IDependencyGraphManagerViewModel gains: IsNetworkError, NetworkErrorMessage, RetryCommand
    ///   - DependencyGraphManagerViewModel constructor accepts IPlantUmlRenderer (injectable)
    ///   - HttpRequestException / TaskCanceledException → IsNetworkError=true, no dialog
    ///   - Generic Exception → ShowErrorAsync called, IsNetworkError=false
    ///   - RetryCommand re-invokes BuildDependencyGraphDiagramDataAsync
    ///   - Data-change subscriptions (ArrowGraph/BaseTheme) re-trigger when IsNetworkError=true
    /// </summary>
    public class DependencyGraphManagerViewModelTests : IDisposable
    {
        #region Fields

        private readonly Mock<ICoreViewModel> _coreViewModelMock;
        private readonly Mock<ISettingService> _settingServiceMock;
        private readonly Mock<IDialogService> _dialogServiceMock;
        private readonly Mock<IPlantUmlRenderer> _rendererMock;

        #endregion

        #region Ctor

        public DependencyGraphManagerViewModelTests()
        {
            _coreViewModelMock = new Mock<ICoreViewModel>();
            _settingServiceMock = new Mock<ISettingService>();
            _dialogServiceMock = new Mock<IDialogService>();
            _rendererMock = new Mock<IPlantUmlRenderer>();

            // Default: BuildProjectScenario returns a minimal valid scenario
            _coreViewModelMock
                .Setup(c => c.BuildProjectScenario())
                .Returns(AnEmptyProjectScenario());

            _dialogServiceMock
                .Setup(d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
                .Returns(Task.CompletedTask);
        }

        public void Dispose()
        {
            // Nothing to dispose; ViewModel disposal tested separately
        }

        #endregion

        #region Factories

        private static ProjectScenarioModel AnEmptyProjectScenario() =>
            new ProjectScenarioModel
            {
                DependentActivities = [],
                WorkStreamSettings = new WorkStreamSettingsModel { WorkStreams = [] },
            };

        private static byte[] ASvgPayload() =>
            Encoding.UTF8.GetBytes("<svg xmlns='http://www.w3.org/2000/svg'><g></g></svg>");

        private DependencyGraphManagerViewModel CreateSut() =>
            new DependencyGraphManagerViewModel(
                _coreViewModelMock.Object,
                _settingServiceMock.Object,
                _dialogServiceMock.Object,
                _rendererMock.Object);

        #endregion

        #region HttpRequestException → IsNetworkError

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldSetIsNetworkError_WhenRenderAsyncThrowsHttpRequestException()
        {
            // Given: renderer throws HttpRequestException (network unreachable)
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Network unreachable"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: network error flag is set and message captured
            sut.IsNetworkError.ShouldBeTrue();
            sut.NetworkErrorMessage.ShouldNotBeNullOrWhiteSpace();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotCallShowErrorAsync_WhenRenderAsyncThrowsHttpRequestException()
        {
            // Given: renderer throws HttpRequestException
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Connection refused"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: modal dialog is NOT shown for network errors (banner UI handles it)
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Never);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldSetNetworkErrorMessage_WhenRenderAsyncThrowsHttpRequestException()
        {
            // Given: renderer throws HttpRequestException with a specific message
            string exceptionMessage = "Connection refused: plantuml.com:443";
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException(exceptionMessage));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: NetworkErrorMessage contains the failure detail
            sut.NetworkErrorMessage.ShouldContain(exceptionMessage);
        }

        #endregion

        #region TaskCanceledException (timeout) → IsNetworkError

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldSetIsNetworkError_WhenRenderAsyncThrowsTaskCanceledException()
        {
            // Given: renderer times out (TaskCanceledException)
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TaskCanceledException("Request timed out"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: treated as a network error
            sut.IsNetworkError.ShouldBeTrue();
            sut.NetworkErrorMessage.ShouldNotBeNullOrWhiteSpace();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotCallShowErrorAsync_WhenRenderAsyncThrowsTaskCanceledException()
        {
            // Given: renderer times out
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new TaskCanceledException("Timeout"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: dialog service not called
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Never);
        }

        #endregion

        #region Generic Exception → ShowErrorAsync, IsNetworkError=false

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldCallShowErrorAsync_WhenRenderAsyncThrowsGenericException()
        {
            // Given: renderer throws a non-network exception (e.g. PlantUML parse error)
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("PlantUML syntax error"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: modal dialog IS shown
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Once);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotSetIsNetworkError_WhenRenderAsyncThrowsGenericException()
        {
            // Given: renderer throws a non-network exception
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Unexpected failure"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: IsNetworkError stays false (non-network errors use modal dialog, not banner)
            sut.IsNetworkError.ShouldBeFalse();
        }

        #endregion

        #region RetryCommand — success path

        [Fact]
        [Trait("Category", "Unit")]
        public async Task RetryCommand_ShouldClearIsNetworkError_WhenRenderAsyncSucceedsAfterNetworkError()
        {
            // Given: first call fails with network error, then renderer recovers
            bool firstCall = true;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (firstCall)
                    {
                        firstCall = false;
                        throw new HttpRequestException("Temporary outage");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync(); // causes IsNetworkError=true
            sut.IsNetworkError.ShouldBeTrue();

            // When: RetryCommand is executed
            await sut.RetryCommand.ExecuteAsync(null);

            // Then: network error banner is cleared
            sut.IsNetworkError.ShouldBeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task RetryCommand_ShouldSetDependencyGraphData_WhenRenderAsyncSucceedsAfterNetworkError()
        {
            // Given: first call fails, second succeeds with SVG content
            bool firstCall = true;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    if (firstCall)
                    {
                        firstCall = false;
                        throw new HttpRequestException("Temporary outage");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();

            // When: retry executes successfully
            await sut.RetryCommand.ExecuteAsync(null);

            // Then: diagram data is populated (not empty)
            sut.DependencyGraphData.ShouldNotBeNullOrWhiteSpace();
        }

        #endregion

        #region RetryCommand — network still failing

        [Fact]
        [Trait("Category", "Unit")]
        public async Task RetryCommand_ShouldKeepIsNetworkErrorTrue_WhenRenderAsyncStillFailsWithNetworkError()
        {
            // Given: renderer persistently fails with HttpRequestException
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Still unreachable"));

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();
            sut.IsNetworkError.ShouldBeTrue();

            // When: RetryCommand is executed
            await sut.RetryCommand.ExecuteAsync(null);

            // Then: IsNetworkError remains true (not cleared by failed retry)
            sut.IsNetworkError.ShouldBeTrue();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task RetryCommand_ShouldNotCallShowErrorAsync_WhenRetryAlsoFailsWithNetworkError()
        {
            // Given: renderer persistently fails with network error
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Persistent failure"));

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();

            // When: retry is executed
            await sut.RetryCommand.ExecuteAsync(null);

            // Then: no modal dialog is shown on network errors at any retry
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Never);
        }

        #endregion

        #region Edge case — multiple consecutive network errors

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldKeepIsNetworkErrorTrue_AfterMultipleConsecutiveNetworkErrors()
        {
            // Given: renderer always throws HttpRequestException
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Persistent network failure"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: BuildDependencyGraphDiagramDataAsync called three times consecutively
            await sut.BuildDependencyGraphDiagramDataAsync();
            await sut.BuildDependencyGraphDiagramDataAsync();
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: banner stays active, no dialogs shown
            sut.IsNetworkError.ShouldBeTrue();
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Never);
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task RetryCommand_ShouldBeExecutable_AfterMultipleConsecutiveNetworkErrors()
        {
            // Given: multiple network failures have occurred
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new HttpRequestException("Still failing"));

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();
            await sut.BuildDependencyGraphDiagramDataAsync();

            // When: RetryCommand is checked for executability
            bool canExecute = sut.RetryCommand.CanExecute(null);

            // Then: retry button remains active so user can keep retrying
            canExecute.ShouldBeTrue();
        }

        #endregion

        #region Edge case — network error followed by success (banner disappears)

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldClearIsNetworkError_WhenSuccessfulRenderFollowsNetworkError()
        {
            // Given: first build fails with network error; second succeeds
            int callCount = 0;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    callCount++;
                    if (callCount == 1)
                    {
                        throw new HttpRequestException("Transient failure");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync(); // fails → IsNetworkError=true
            sut.IsNetworkError.ShouldBeTrue();

            // When: a subsequent direct build succeeds (e.g. triggered by data change after connectivity restored)
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: network error banner disappears
            sut.IsNetworkError.ShouldBeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldClearNetworkErrorMessage_WhenSuccessfulRenderFollowsNetworkError()
        {
            // Given: first build fails, second succeeds
            int callCount = 0;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    callCount++;
                    if (callCount == 1)
                    {
                        throw new HttpRequestException("Transient failure");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();
            sut.NetworkErrorMessage.ShouldNotBeNullOrWhiteSpace();

            // When: build succeeds
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: error message is cleared
            sut.NetworkErrorMessage.ShouldBeNullOrWhiteSpace();
        }

        #endregion

        #region Edge case — non-network error does NOT set IsNetworkError

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotSetIsNetworkError_WhenArgumentExceptionThrown()
        {
            // Given: renderer throws ArgumentException (not a network issue)
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ArgumentException("Bad argument"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: IsNetworkError is false — modal handles this error class
            sut.IsNetworkError.ShouldBeFalse();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldCallShowErrorAsync_WhenUnauthorizedAccessExceptionThrown()
        {
            // Given: renderer throws UnauthorizedAccessException
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new UnauthorizedAccessException("403 Forbidden"));

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: modal error dialog IS shown (not a network availability problem)
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Once);
        }

        #endregion

        #region Reactive subscription — data change triggers retry when IsNetworkError=true

        [Fact]
        [Trait("Category", "Unit")]
        public async Task ArrowGraphChange_ShouldTriggerBuildDiagramData_WhenIsNetworkErrorIsTrue()
        {
            // Given: first render fails with network error, leaving IsNetworkError=true
            int renderCallCount = 0;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    renderCallCount++;
                    if (renderCallCount == 1)
                    {
                        throw new HttpRequestException("Initial failure");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();
            sut.IsNetworkError.ShouldBeTrue();

            // When: ArrowGraph changes on the CoreViewModel (simulating data update)
            // The reactive subscription must re-trigger BuildDependencyGraphDiagramDataAsync
            // (backend-agent implements this via WhenAnyValue subscription filtering on IsNetworkError)
            _coreViewModelMock.Raise(c => c.PropertyChanged += null,
                new System.ComponentModel.PropertyChangedEventArgs(nameof(ICoreViewModel.ArrowGraph)));

            // Allow reactive pipeline to propagate
            await Task.Delay(200);

            // Then: renderer was called a second time (retry triggered by data change)
            _rendererMock.Verify(
                r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()),
                Times.AtLeast(2));
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BaseThemeChange_ShouldTriggerBuildDiagramData_WhenIsNetworkErrorIsTrue()
        {
            // Given: first render fails with network error
            int renderCallCount = 0;
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(() =>
                {
                    renderCallCount++;
                    if (renderCallCount == 1)
                    {
                        throw new HttpRequestException("Network down");
                    }
                    return ASvgPayload();
                });

            DependencyGraphManagerViewModel sut = CreateSut();
            await sut.BuildDependencyGraphDiagramDataAsync();
            sut.IsNetworkError.ShouldBeTrue();

            // When: BaseTheme changes (simulating theme switch while network was down)
            _coreViewModelMock.Raise(c => c.PropertyChanged += null,
                new System.ComponentModel.PropertyChangedEventArgs(nameof(ICoreViewModel.BaseTheme)));

            await Task.Delay(200);

            // Then: retry was triggered by theme change
            _rendererMock.Verify(
                r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()),
                Times.AtLeast(2));
        }

        #endregion

        #region Happy path — successful render

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotSetIsNetworkError_WhenRenderAsyncSucceeds()
        {
            // Given: renderer returns valid SVG bytes
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ASvgPayload());

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: no error state set
            sut.IsNetworkError.ShouldBeFalse();
            sut.NetworkErrorMessage.ShouldBeNullOrWhiteSpace();
        }

        [Fact]
        [Trait("Category", "Unit")]
        public async Task BuildDependencyGraphDiagramDataAsync_ShouldNotCallShowErrorAsync_WhenRenderAsyncSucceeds()
        {
            // Given: renderer succeeds
            _rendererMock
                .Setup(r => r.RenderAsync(It.IsAny<string>(), It.IsAny<OutputFormat>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(ASvgPayload());

            DependencyGraphManagerViewModel sut = CreateSut();

            // When: diagram data is built
            await sut.BuildDependencyGraphDiagramDataAsync();

            // Then: no dialog shown on success
            _dialogServiceMock.Verify(
                d => d.ShowErrorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()),
                Times.Never);
        }

        #endregion
    }
}
