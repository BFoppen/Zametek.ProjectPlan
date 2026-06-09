using ReactiveUI;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;

namespace Zametek.ViewModel.ProjectPlan
{
    public static class ReactiveCommandExtensions
    {
        public static async Task ExecuteAsync(this ICommand command, object? parameter)
        {
            if (command is ReactiveCommand<Unit, Unit> reactiveCommand)
            {
                await reactiveCommand.Execute(Unit.Default).FirstOrDefaultAsync();
            }
            else
            {
                command.Execute(parameter);
            }
        }
    }
}
