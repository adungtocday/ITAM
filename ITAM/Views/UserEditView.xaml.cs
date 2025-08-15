using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ITAM.ViewModels;

namespace ITAM.Views
{
    /// <summary>
    /// Interaction logic for UserEditView.xaml
    /// </summary>
    public partial class UserEditView : Window
    {
        public UserEditView()
        {
            InitializeComponent();
            this.DataContextChanged += UserEditView_DataContextChanged;
        }

        // Phương thức này sẽ được gọi khi DataContext thay đổi
        private void UserEditView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is UserEditViewModel viewModel)
            {
                // Thêm sự kiện cho nút Save để lấy mật khẩu trước khi lưu
                viewModel.SaveCommand.CanExecuteChanged += (s, ev) =>
                {
                    if (viewModel.SaveCommand.CanExecute(null))
                    {
                        // Gán mật khẩu từ PasswordBox vào ViewModel
                        viewModel.Password = passwordBox.Password;
                    }
                };
            }
        }

        // Hoặc một cách tiếp cận khác:
        // Gán mật khẩu trực tiếp trong sự kiện Click của nút Save
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is UserEditViewModel viewModel)
            {
                viewModel.Password = passwordBox.Password;
                if (viewModel.SaveCommand.CanExecute(null))
                {
                    viewModel.SaveCommand.Execute(null);
                }
            }
        }
    }
}
