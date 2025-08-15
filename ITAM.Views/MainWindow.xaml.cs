using System.Windows;
using ITAM.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ITAM.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow(UserManagementViewModel userManagementViewModel)
        {
            InitializeComponent();
            // Gán DataContext cho MainWindow, ViewModel này sẽ được tự động truyền vào
            this.DataContext = userManagementViewModel;
        }
    }
}