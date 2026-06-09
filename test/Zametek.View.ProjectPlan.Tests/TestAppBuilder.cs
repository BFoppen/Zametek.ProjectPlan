using Avalonia;
using Avalonia.Headless;

[assembly: AvaloniaTestApplication(typeof(Zametek.View.ProjectPlan.Tests.TestAppBuilder))]

namespace Zametek.View.ProjectPlan.Tests
{
    public class TestAppBuilder
    {
        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<TestApp>()
                .UseHeadless(new AvaloniaHeadlessPlatformOptions());
    }
}
