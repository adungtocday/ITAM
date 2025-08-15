using System.Text;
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
using Microsoft.Extensions.DependencyInjection;

namespace ITAM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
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