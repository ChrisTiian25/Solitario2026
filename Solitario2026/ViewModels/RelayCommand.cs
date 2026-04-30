using System;
using System.Windows.Input;

namespace Solitario2026.ViewModels
{
    // A command that relays its functionality to delegates
    public class RelayCommand : ICommand
    {
        private readonly Action execute;
        private readonly Func<bool>? canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Returns true if the command can execute
        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        // Executes the command
        public void Execute(object? parameter)
        {
            execute();
        }
    }

    // A generic command that relays its functionality to delegates
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> execute;
        private readonly Func<bool>? canExecute;

        public RelayCommand(Action<T> execute, Func<bool>? canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Returns true if the command can execute
        public bool CanExecute(object? parameter)
        {
            return canExecute == null || canExecute();
        }

        // Executes the command
        public void Execute(object? parameter)
        {
            execute((T)parameter!);
        }
    }
}