// File: UserManagementView.xaml.cs
using ITAM.Core.Interfaces;
using ITAM.Core.Models;
using ITAM.ViewModels;
using ITAM.ViewModels.Commands;
using ITAM.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace ITAM.Views
{
    public partial class UserManagementView : UserControl
    {
        public UserManagementView()
        {
            InitializeComponent();
            this.Loaded += UserManagementView_Loaded;
        }

        private void UserManagementView_Loaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is UserManagementViewModel viewModel)
            {
                // Gán hành động cho AddUserCommand
                if (viewModel.AddUserCommand is RelayCommand addUserCommand)
                {
                    addUserCommand.ExecuteAction = (parameter) => OpenUserEditWindow(null);
                }

                // Gán hành động cho EditUserCommand
                if (viewModel.EditUserCommand is RelayCommand editUserCommand)
                {
                    editUserCommand.ExecuteAction = (parameter) => OpenUserEditWindow(viewModel.SelectedUser);
                }
            }
        }

        private void OpenUserEditWindow(User user)
        {
            var userEditView = App.ServiceProvider.GetRequiredService<UserEditView>();

            // Tạo một UserEditViewModel mới
            var userEditViewModel = user == null
                ? new UserEditViewModel(App.ServiceProvider.GetRequiredService<IUserService>())
                : new UserEditViewModel(App.ServiceProvider.GetRequiredService<IUserService>(), user);

            userEditView.DataContext = userEditViewModel;
            userEditView.ShowDialog();

            // Sau khi cửa sổ đóng, cập nhật lại danh sách người dùng
            if (this.DataContext is UserManagementViewModel userManagementViewModel)
            {
                userManagementViewModel.LoadUsersCommand.Execute(null);
            }
        }
    }
}