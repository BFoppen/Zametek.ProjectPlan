using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Themes.Fluent;

namespace Zametek.View.ProjectPlan.Tests
{
    public class TestApp : Application
    {
        public override void Initialize()
        {
            Styles.Add(new FluentTheme());
        }
    }
}
