using System;
using System.Windows.Input;


namespace ITAM.ViewModels.Commands
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        // Thuộc tính mới để gán hành động từ bên ngoài
        public Action<object> ExecuteAction { get; set; }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object parameter)
        {
            _execute(parameter);
            // Kích hoạt hành động được gán từ bên ngoài (nếu có)
            ExecuteAction?.Invoke(parameter);
        }

        // Quá tải cho trường hợp không có tham số
        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = p => execute();
            _canExecute = p => canExecute?.Invoke() ?? true;
        }

        public void RaiseCanExecuteChanged()
        {
            // Trong WPF, sử dụng CommandManager để yêu cầu kiểm tra lại trạng thái
            CommandManager.InvalidateRequerySuggested();
        }
    }
}