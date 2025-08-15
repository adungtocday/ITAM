// File: App.xaml.cs
using ITAM.DataAccess;
using ITAM.Core.Interfaces;
using ITAM.Services;
using ITAM.ViewModels;
using ITAM.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Windows;

namespace ITAM
{
    public partial class App : Application
    {
        private readonly ServiceProvider _serviceProvider;

        // Thuộc tính tĩnh ServiceProvider để truy cập từ các lớp khác
        public static IServiceProvider ServiceProvider => ((App)Application.Current)._serviceProvider;

        //public static IServiceProvider ServiceProvider { get; private set; }
        public App()
        {
            IServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Lấy chuỗi kết nối từ App.config hoặc appsettings.json
            string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            // Configure DbContext
            services.AddDbContext<ITAMDbContext>(options =>
                options.UseSqlServer(connectionString));

            // Register Repositories
            services.AddTransient<IUserRepository, UserRepository>();

            // Register Services
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IAuthService, AuthService>();

            // Register ViewModels
            services.AddTransient<UserManagementViewModel>();
            services.AddTransient<UserEditViewModel>();

            // Register Views
            services.AddSingleton<MainWindow>();
            services.AddTransient<UserManagementView>();
            services.AddTransient<UserEditView>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            //var services = new ServiceCollection();

            //// Register your services
            //services.AddSingleton<MainWindow>();
            //// services.AddTransient<IMyService, MyService>();

            //ServiceProvider = services.BuildServiceProvider();

            //var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            //mainWindow.Show();

            //base.OnStartup(e);
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}